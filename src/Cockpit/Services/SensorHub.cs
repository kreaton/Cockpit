using System.Text.Json;
using Microsoft.JSInterop;

namespace Cockpit.Services;

public sealed class EnvInfo
{
    public bool Secure { get; set; }
    public bool HasOrientation { get; set; }
    public bool HasGeolocation { get; set; }
    public bool NeedsPermission { get; set; }
    public bool Ios { get; set; }
}

/// <summary>
/// Holds the live flight state. Real data arrives from sensors.js through the
/// [JSInvokable] callbacks; demo mode synthesises a flight so the UI can be tried
/// on a desktop browser.
/// </summary>
public sealed class SensorHub : IDisposable
{
    readonly IJSRuntime _js;
    readonly AttitudeEstimator _estimator = new();
    DotNetObjectReference<SensorHub>? _self;

    public SensorHub(IJSRuntime js) => _js = js;

    public event Action? Changed;
    void Notify() => Changed?.Invoke();

    // ---- state -------------------------------------------------------------

    public bool Started { get; private set; }
    public bool Demo { get; private set; }
    public bool Active => Started || Demo;

    /// <summary>When the sensors or the demo started (the clock's elapsed time); null when idle.</summary>
    public DateTimeOffset? ActiveSince { get; private set; }
    public string? Message { get; private set; }

    public string MotionState { get; private set; } = "idle";  // idle | granted | denied | unsupported

    public bool HasAttitude { get; private set; }
    public double Pitch { get; private set; }
    public double Roll { get; private set; }
    public double Heading { get; private set; }
    public bool HeadingCalibrated { get; private set; }

    public bool HasFix { get; private set; }
    public double? Latitude { get; private set; }
    public double? Longitude { get; private set; }
    public double? AltitudeM { get; private set; }
    public double? AccuracyM { get; private set; }
    public double? AltitudeAccuracyM { get; private set; }
    public double? SpeedMps { get; private set; }
    public double? TrackDeg { get; private set; }
    public double? VerticalSpeedMps { get; private set; }
    public DateTimeOffset? FixTime { get; private set; }

    // ---- setup ---------------------------------------------------------------

    public async Task<EnvInfo?> GetEnvAsync()
    {
        try { return await _js.InvokeAsync<EnvInfo>("cockpit.env"); }
        catch { return null; }
    }

    /// <summary>Wires a native click handler to the Start button (needed for iOS permission prompts).</summary>
    public async Task AttachStartButtonAsync(Microsoft.AspNetCore.Components.ElementReference button)
    {
        _self ??= DotNetObjectReference.Create(this);
        await _js.InvokeVoidAsync("cockpit.attachStart", button, _self);
    }

    // ---- level (mount) calibration --------------------------------------------

    const string MountKey = "cockpit.mount.v1";

    /// <summary>Whether the horizon has been levelled for the current screen rotation.</summary>
    public bool Levelled => _estimator.IsLevelled;

    /// <summary>Loads saved mount offsets from localStorage.</summary>
    public async Task LoadLevelAsync()
    {
        try
        {
            var json = await _js.InvokeAsync<string?>("localStorage.getItem", MountKey);
            if (string.IsNullOrEmpty(json)) return;
            var saved = JsonSerializer.Deserialize<Dictionary<int, MountOffset>>(json);
            if (saved is null) return;
            foreach (var (angle, m) in saved) _estimator.Mounts[angle] = m;
        }
        catch { /* no storage or bad data: start unlevelled */ }
    }

    /// <summary>Takes the device's current attitude as level, for the current screen rotation.</summary>
    public async Task LevelAsync()
    {
        if (Demo || _estimator.Level() is null) return;
        Pitch = 0; Roll = 0;
        await SaveLevelAsync();
        Notify();
    }

    public async Task ResetLevelAsync()
    {
        _estimator.ResetLevel();
        await SaveLevelAsync();
        Notify();
    }

    async Task SaveLevelAsync()
    {
        try { await _js.InvokeVoidAsync("localStorage.setItem", MountKey, JsonSerializer.Serialize(_estimator.Mounts)); }
        catch { /* storage unavailable (private mode): the offset still applies until reload */ }
    }

    // ---- callbacks from JS ---------------------------------------------------

    [JSInvokable]
    public void OnStarted()
    {
        Started = true;
        ActiveSince ??= DateTimeOffset.Now;
        Message = null;
        Notify();
    }

    [JSInvokable]
    public void OnMotionPermission(string state)
    {
        MotionState = state;
        Message = state switch
        {
            "denied" => "Motion access was denied. On iPhone: quit Safari completely, reopen this page and tap Allow (or Settings › Safari › Motion & Orientation Access).",
            "unsupported" => "This browser has no motion sensors. Try Safari on iPhone, Chrome on Android, or Demo mode.",
            _ => Message,
        };
        Notify();
    }

    [JSInvokable]
    public void OnOrientation(double alpha, double beta, double gamma, double? compass, bool absolute, int screenAngle)
    {
        if (Demo) return;
        var a = _estimator.Update(alpha, beta, gamma, compass, absolute, screenAngle);
        Pitch = a.Pitch;
        Roll = a.Roll;
        Heading = a.Heading;
        HeadingCalibrated = a.HeadingCalibrated;
        HasAttitude = true;
        MotionState = "granted";
        Notify();
    }

    // previous fix, for derived speed / track / vertical speed
    (double lat, double lon, double t)? _prev;
    readonly Queue<(double t, double alt)> _altHistory = new();

    [JSInvokable]
    public void OnPosition(double lat, double lon, double? alt, double accuracy, double? altAccuracy,
                           double? speed, double? heading, double timestampMs)
    {
        if (Demo) return;

        var t = timestampMs / 1000.0;
        double? derivedSpeed = null;
        double? derivedTrack = null;

        if (_prev is { } p)
        {
            var dt = t - p.t;
            if (dt > 0.3 && dt < 20)
            {
                var d = HaversineMeters(p.lat, p.lon, lat, lon);
                derivedSpeed = d / dt;
                if (d > 3) derivedTrack = BearingDeg(p.lat, p.lon, lat, lon);
            }
        }
        _prev = (lat, lon, t);

        Latitude = lat;
        Longitude = lon;
        AccuracyM = accuracy;
        AltitudeAccuracyM = altAccuracy;
        AltitudeM = alt;
        SpeedMps = speed ?? derivedSpeed ?? SpeedMps;
        if (heading is double h && !double.IsNaN(h) && (SpeedMps ?? 0) > 0.8) TrackDeg = h;
        else if (derivedTrack is double dtk) TrackDeg = dtk;

        if (alt is double a)
        {
            _altHistory.Enqueue((t, a));
            while (_altHistory.Count > 1 && t - _altHistory.Peek().t > 8) _altHistory.Dequeue();
            var first = _altHistory.Peek();
            var span = t - first.t;
            if (span >= 2)
            {
                var vs = (a - first.alt) / span;
                VerticalSpeedMps = VerticalSpeedMps is double old ? old + 0.5 * (vs - old) : vs;
            }
        }

        HasFix = true;
        FixTime = DateTimeOffset.FromUnixTimeMilliseconds((long)timestampMs);
        Notify();
    }

    [JSInvokable]
    public void OnGeoError(int code, string message)
    {
        HasFix = false;
        Message = code == 1
            ? "Location access was denied. Enable it in Settings › Privacy › Location Services › Safari Websites."
            : $"GPS: {message}";
        Notify();
    }

    // ---- demo mode ---------------------------------------------------------------

    Timer? _demoTimer;
    DateTime _demoStart;
    double _demoLat = 55.6180, _demoLon = 12.6560; // Copenhagen Airport

    public void StartDemo()
    {
        if (Demo) return;
        Demo = true;
        _demoStart = DateTime.UtcNow;
        ActiveSince ??= DateTimeOffset.Now;
        _demoLat = 55.6180; _demoLon = 12.6560;
        _altHistory.Clear();
        HasAttitude = true;
        HasFix = true;
        HeadingCalibrated = true;
        AccuracyM = 5; AltitudeAccuracyM = 8;
        _demoTimer = new Timer(_ => DemoTick(), null, 0, 50);
        Notify();
    }

    public void StopDemo()
    {
        Demo = false;
        _demoTimer?.Dispose();
        _demoTimer = null;
        if (!Started) { ActiveSince = null; HasAttitude = false; HasFix = false; Latitude = Longitude = AltitudeM = SpeedMps = TrackDeg = VerticalSpeedMps = null; }
        Notify();
    }

    void DemoTick()
    {
        var t = (DateTime.UtcNow - _demoStart).TotalSeconds;
        Pitch = 8 * Math.Sin(t / 3.0);
        Roll = 28 * Math.Sin(t / 5.0);
        Heading = Fmt.Norm360(t * 7);
        TrackDeg = Heading;
        SpeedMps = 70 + 20 * Math.Sin(t / 11.0);
        AltitudeM = 1500 + 400 * Math.Sin(t / 9.0);
        VerticalSpeedMps = 400.0 / 9.0 * Math.Cos(t / 9.0);

        const double dt = 0.05;
        var d = SpeedMps.Value * dt;
        _demoLat += d * Math.Cos(Heading * Math.PI / 180) / 111_320.0;
        _demoLon += d * Math.Sin(Heading * Math.PI / 180) / (111_320.0 * Math.Cos(_demoLat * Math.PI / 180));
        Latitude = _demoLat; Longitude = _demoLon;
        FixTime = DateTimeOffset.UtcNow;
        Notify();
    }

    // ---- geo helpers ---------------------------------------------------------------

    static double HaversineMeters(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6_371_000;
        double r(double x) => x * Math.PI / 180;
        var dLat = r(lat2 - lat1);
        var dLon = r(lon2 - lon1);
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(r(lat1)) * Math.Cos(r(lat2)) * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        return 2 * R * Math.Asin(Math.Min(1, Math.Sqrt(a)));
    }

    static double BearingDeg(double lat1, double lon1, double lat2, double lon2)
    {
        double r(double x) => x * Math.PI / 180;
        var y = Math.Sin(r(lon2 - lon1)) * Math.Cos(r(lat2));
        var x = Math.Cos(r(lat1)) * Math.Sin(r(lat2)) - Math.Sin(r(lat1)) * Math.Cos(r(lat2)) * Math.Cos(r(lon2 - lon1));
        return Fmt.Norm360(Math.Atan2(y, x) * 180 / Math.PI);
    }

    public void Dispose()
    {
        _demoTimer?.Dispose();
        _self?.Dispose();
    }
}
