namespace Cockpit.Services;

public readonly record struct Attitude(double Pitch, double Roll, double Heading, bool HeadingCalibrated);

/// <summary>How the device is tilted in its mount when the aircraft is level (degrees).</summary>
public readonly record struct MountOffset(double Pitch, double Roll);

/// <summary>
/// Converts W3C DeviceOrientation angles (alpha/beta/gamma) into aircraft-style
/// pitch, roll and heading, for a phone held like an instrument panel
/// (upright, back camera pointing "forward") or lying flat.
///
///  * pitch  : elevation of the back camera axis above the horizon (nose up = +)
///  * roll   : rotation of the screen about that axis (right wing down = +)
///  * heading: magnetic azimuth the back camera points at (or the screen's top edge when flat)
///
/// Working from the full rotation matrix instead of beta/gamma directly avoids the
/// gimbal-lock jumps those angles suffer from when the phone is upright (beta ≈ 90°).
/// </summary>
public sealed class AttitudeEstimator
{
    const double Deg = Math.PI / 180.0;

    // iOS reports alpha relative to an arbitrary start direction. We learn the offset to
    // magnetic north from webkitCompassHeading whenever the phone is (nearly) flat.
    double _northOffset = double.NaN;

    bool _init;
    double _pitch, _roll, _heading;

    /// <summary>Smoothing factor per sample (0..1, higher = snappier).</summary>
    public double Smoothing { get; set; } = 0.35;

    /// <summary>
    /// Mount offsets per screen rotation (0/90/180/270), so a tablet leaning back in a holder
    /// can show a level horizon. The forward axis is tilted back by the mount pitch (a true
    /// rotation, so heading stays right too), then the mount roll is subtracted.
    /// </summary>
    public Dictionary<int, MountOffset> Mounts { get; } = new();

    // Last raw (uncorrected) axes, for Level().
    double _fZ = double.NaN, _upZ, _rtZ;
    int _screenAngle;

    /// <summary>Takes the current attitude as level for the current screen rotation.</summary>
    public MountOffset? Level()
    {
        if (double.IsNaN(_fZ)) return null;
        var p0 = Math.Asin(Math.Clamp(_fZ, -1, 1));
        var upZ = _upZ * Math.Cos(p0) + _fZ * Math.Sin(p0);
        var r0 = Math.Atan2(-_rtZ, upZ) / Deg;
        var m = new MountOffset(p0 / Deg, r0);
        Mounts[_screenAngle] = m;
        _init = false; // jump straight to the new attitude instead of easing into it
        return m;
    }

    /// <summary>Clears the mount offset for every screen rotation.</summary>
    public void ResetLevel()
    {
        Mounts.Clear();
        _init = false;
    }

    /// <summary>Whether a mount offset applies to the current screen rotation.</summary>
    public bool IsLevelled => Mounts.ContainsKey(_screenAngle);

    public Attitude Update(double alphaDeg, double betaDeg, double gammaDeg,
                           double? compassHeading, bool absolute, int screenAngleDeg)
    {
        var calibrated = absolute;

        // --- learn north offset on iOS (relative alpha + webkitCompassHeading) ---
        if (!absolute && compassHeading is double ch)
        {
            if (Math.Abs(betaDeg) < 25 && Math.Abs(gammaDeg) < 25)
            {
                var off = Fmt.Norm360(360 - ch - alphaDeg);
                _northOffset = double.IsNaN(_northOffset)
                    ? off
                    : Fmt.Norm360(_northOffset + 0.1 * Fmt.AngleDiff(_northOffset, off));
            }
        }
        if (!absolute && !double.IsNaN(_northOffset)) calibrated = true;

        var alpha = Fmt.Norm360(alphaDeg + (absolute || double.IsNaN(_northOffset) ? 0 : _northOffset)) * Deg;
        var beta = betaDeg * Deg;
        var gamma = gammaDeg * Deg;

        double ca = Math.Cos(alpha), sa = Math.Sin(alpha);
        double cb = Math.Cos(beta), sb = Math.Sin(beta);
        double cg = Math.Cos(gamma), sg = Math.Sin(gamma);

        // Device axes expressed in the Earth frame (X east, Y north, Z up) = columns of Rz(a)·Rx(b)·Ry(g)
        double xX = ca * cg - sa * sb * sg, xY = sa * cg + ca * sb * sg, xZ = -cb * sg; // device right
        double yX = -sa * cb, yY = ca * cb, yZ = sb;                                     // device top
        double zX = ca * sg + sa * sb * cg, zY = sa * sg - ca * sb * cg, zZ = cb * cg;   // out of screen

        // Account for the screen being rotated (landscape).
        var s = screenAngleDeg * Deg;
        double cs = Math.Cos(s), ss = Math.Sin(s);
        double upX = cs * yX + ss * xX, upY = cs * yY + ss * xY, upZ = cs * yZ + ss * xZ;      // screen up
        double rtX = cs * xX - ss * yX, rtY = cs * xY - ss * yY, rtZ = cs * xZ - ss * yZ;      // screen right

        // Forward = back camera direction = -z
        double fX = -zX, fY = -zY, fZ = -zZ;

        _fZ = fZ; _upZ = upZ; _rtZ = rtZ;
        _screenAngle = ((screenAngleDeg % 360) + 360) % 360;

        // Mount correction: rotate forward and up about the screen-right axis by the mount pitch.
        var mount = Mounts.TryGetValue(_screenAngle, out var mo) ? mo : default;
        if (mount.Pitch != 0)
        {
            double c = Math.Cos(mount.Pitch * Deg), sn = Math.Sin(mount.Pitch * Deg);
            double nfX = fX * c - upX * sn, nfY = fY * c - upY * sn, nfZ = fZ * c - upZ * sn;
            double nuX = upX * c + fX * sn, nuY = upY * c + fY * sn, nuZ = upZ * c + fZ * sn;
            (fX, fY, fZ, upX, upY, upZ) = (nfX, nfY, nfZ, nuX, nuY, nuZ);
        }

        var pitch = Math.Asin(Math.Clamp(fZ, -1, 1)) / Deg;

        // Roll about the forward axis; undefined when looking straight up/down.
        var rollY = upZ;
        var rollX = -rtZ;
        var rollMag = Math.Sqrt(rollX * rollX + rollY * rollY);
        var roll = rollMag > 0.05 ? Fmt.Norm360(Math.Atan2(rollX, rollY) / Deg - mount.Roll) : _roll;

        // Heading: camera azimuth when upright, screen-top azimuth when lying flat.
        double heading;
        if (Math.Abs(fZ) < 0.7) heading = Math.Atan2(fX, fY) / Deg;
        else heading = Math.Atan2(upX, upY) / Deg;
        heading = Fmt.Norm360(heading);

        // Uncalibrated iOS: fall back to the OS compass value.
        if (!absolute && double.IsNaN(_northOffset) && compassHeading is double c2)
            heading = c2;

        if (!_init)
        {
            _pitch = pitch; _roll = roll; _heading = heading; _init = true;
        }
        else
        {
            var k = Smoothing;
            _pitch += k * (pitch - _pitch);
            _roll = Fmt.Norm360(_roll + k * Fmt.AngleDiff(_roll, roll));
            _heading = Fmt.Norm360(_heading + k * Fmt.AngleDiff(_heading, heading));
        }

        var rollOut = _roll > 180 ? _roll - 360 : _roll;
        return new Attitude(_pitch, rollOut, _heading, calibrated);
    }
}
