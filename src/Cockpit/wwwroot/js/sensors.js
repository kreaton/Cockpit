// Thin browser-sensor bridge for the Cockpit Blazor app.
// All maths lives in C#; this file only forwards raw sensor readings.
//
// iOS notes:
//  * DeviceOrientationEvent.requestPermission() must be called synchronously from a
//    user gesture, so the Start button gets a *native* click listener (attachStart)
//    instead of going through Blazor's event pipeline.
//  * Sensors and geolocation only work on HTTPS (or localhost).
(function () {
    'use strict';

    const state = {
        dotnet: null,
        started: false,
        gotAbsolute: false,
        latest: null,
        lastSent: 0,
        raf: 0,
        geoWatch: null,
        wakeLock: null,
        listeners: [],
    };

    const SEND_INTERVAL_MS = 33; // ~30 Hz to .NET

    // How far the screen content is rotated from the device's portrait frame (the frame
    // DeviceOrientation uses): 0, 90 (device right edge up), 180 or 270.
    // iOS keeps the legacy window.orientation, which is in that frame. screen.orientation
    // is the fallback, but iPadOS can report it for the wrong frame (a 90° error turns the
    // horizon sideways), so the OS value is only used when it matches the window's shape
    // and the direction of gravity; otherwise gravity decides.
    function screenAngle(beta, gamma) {
        let a = null;
        if (typeof window.orientation === 'number') a = (window.orientation + 360) % 360;
        else if (screen.orientation && typeof screen.orientation.angle === 'number') a = screen.orientation.angle;

        // Earth "up" in device coordinates: x = -cos(b)·sin(g) (right edge), y = sin(b) (top edge).
        const b = (beta || 0) * Math.PI / 180, g = (gamma || 0) * Math.PI / 180;
        const upX = -Math.cos(b) * Math.sin(g), upY = Math.sin(b);
        const portrait = window.innerHeight >= window.innerWidth;

        // The angle gravity points to for this window shape, when the phone is upright enough to tell.
        let fromGravity = null;
        if (portrait && Math.abs(upY) > 0.5) fromGravity = upY > 0 ? 0 : 180;
        else if (!portrait && Math.abs(upX) > 0.5) fromGravity = upX > 0 ? 90 : 270;

        if (a !== null && (a % 180 === 0) === portrait && (fromGravity === null || fromGravity === a)) return a;
        if (fromGravity !== null) return fromGravity;
        return portrait ? 0 : 90; // lying flat with no usable OS value
    }

    function env() {
        const DOE = window.DeviceOrientationEvent;
        return {
            secure: window.isSecureContext === true,
            hasOrientation: typeof DOE !== 'undefined',
            hasGeolocation: 'geolocation' in navigator,
            needsPermission: !!(DOE && typeof DOE.requestPermission === 'function'),
            ios: /iPad|iPhone|iPod/.test(navigator.userAgent) ||
                (navigator.platform === 'MacIntel' && navigator.maxTouchPoints > 1),
        };
    }

    // ---- motion / orientation -------------------------------------------------

    function requestMotionPermission() {
        const DOE = window.DeviceOrientationEvent;
        if (!DOE) return Promise.resolve('unsupported');
        if (typeof DOE.requestPermission === 'function') {
            // Called synchronously (we're inside the click handler).
            return DOE.requestPermission().catch(() => 'denied');
        }
        return Promise.resolve('granted');
    }

    function onOrientation(absolute) {
        return function (e) {
            if (e.alpha == null && e.beta == null && e.gamma == null) return; // desktop: no sensor
            if (absolute) state.gotAbsolute = true;
            else if (state.gotAbsolute) return; // prefer north-referenced events when available

            const compass = typeof e.webkitCompassHeading === 'number' && e.webkitCompassHeading >= 0
                ? e.webkitCompassHeading : null;

            state.latest = {
                alpha: e.alpha ?? 0,
                beta: e.beta ?? 0,
                gamma: e.gamma ?? 0,
                compass: compass,
                absolute: absolute || e.absolute === true,
                screenAngle: screenAngle(e.beta, e.gamma),
            };
        };
    }

    function pump(ts) {
        state.raf = requestAnimationFrame(pump);
        if (!state.latest || ts - state.lastSent < SEND_INTERVAL_MS || !state.dotnet) return;
        state.lastSent = ts;
        const s = state.latest;
        state.latest = null;
        state.dotnet.invokeMethodAsync('OnOrientation',
            s.alpha, s.beta, s.gamma, s.compass, s.absolute, s.screenAngle).catch(() => { });
    }

    function addListener(target, type, fn) {
        target.addEventListener(type, fn, true);
        state.listeners.push([target, type, fn]);
    }

    function startOrientation() {
        addListener(window, 'deviceorientationabsolute', onOrientation(true));
        addListener(window, 'deviceorientation', onOrientation(false));
        if (!state.raf) state.raf = requestAnimationFrame(pump);
    }

    // ---- geolocation ------------------------------------------------------------

    function startGeolocation() {
        if (!('geolocation' in navigator)) {
            state.dotnet.invokeMethodAsync('OnGeoError', 0, 'Geolocation not supported');
            return;
        }
        if (state.geoWatch != null) return;
        state.geoWatch = navigator.geolocation.watchPosition(
            (pos) => {
                const c = pos.coords;
                state.dotnet.invokeMethodAsync('OnPosition',
                    c.latitude, c.longitude, c.altitude, c.accuracy, c.altitudeAccuracy,
                    c.speed, c.heading, pos.timestamp).catch(() => { });
            },
            (err) => state.dotnet.invokeMethodAsync('OnGeoError', err.code, err.message).catch(() => { }),
            { enableHighAccuracy: true, maximumAge: 0, timeout: 20000 });
    }

    // ---- keep screen awake --------------------------------------------------------

    async function acquireWakeLock() {
        try {
            if ('wakeLock' in navigator && document.visibilityState === 'visible') {
                state.wakeLock = await navigator.wakeLock.request('screen');
            }
        } catch (_) { /* not critical */ }
    }

    document.addEventListener('visibilitychange', () => {
        if (state.started && document.visibilityState === 'visible') acquireWakeLock();
    });

    // ---- public API -------------------------------------------------------------

    function attachStart(button, dotnet) {
        state.dotnet = dotnet;
        if (!button || button.__cockpitBound) return;
        button.__cockpitBound = true;

        button.addEventListener('click', function () {
            // 1) Permission request first, synchronously, inside the user gesture.
            const motion = requestMotionPermission();
            // 2) Geolocation prompt is also triggered from the gesture.
            startGeolocation();
            acquireWakeLock();
            state.started = true;
            dotnet.invokeMethodAsync('OnStarted').catch(() => { });

            motion.then((result) => {
                if (result === 'granted') startOrientation();
                dotnet.invokeMethodAsync('OnMotionPermission', String(result)).catch(() => { });
            });
        });
    }

    function stop() {
        state.listeners.forEach(([t, ty, fn]) => t.removeEventListener(ty, fn, true));
        state.listeners = [];
        if (state.raf) cancelAnimationFrame(state.raf);
        state.raf = 0;
        if (state.geoWatch != null) navigator.geolocation.clearWatch(state.geoWatch);
        state.geoWatch = null;
        if (state.wakeLock) { state.wakeLock.release().catch(() => { }); state.wakeLock = null; }
        state.started = false;
    }

    window.cockpit = { env, attachStart, stop };
})();
