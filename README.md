# Cockpit

![Blazor WebAssembly](https://img.shields.io/badge/Blazor-WebAssembly-lightgrey)
![.NET 10](https://img.shields.io/badge/.NET-10-lightgrey)
![Installable web app](https://img.shields.io/badge/PWA-installable-lightgrey)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue)](LICENSE)
[![GitHub stars](https://img.shields.io/github/stars/kreaton/Cockpit?style=flat&logo=github&color=yellow)](https://github.com/kreaton/Cockpit/stargazers)

⭐ If Cockpit puts a smile on your face on your next trip, [star it on GitHub](https://github.com/kreaton/Cockpit). It's free, made by one developer, and stars are how other people find it. I'd also be grateful if you [buy me a coffee ☕](https://www.buymeacoffee.com/phejndorf) to show your appreciation.

![Cockpit: speed, attitude, heading and altitude in demo mode](images/banner.png)

**Turn your phone into an instrument panel: artificial horizon, compass, ground speed, altimeter, vertical speed and position, driven by its motion sensors and GPS.**

▶️ **Try it:** <https://kreaton.github.io/Cockpit/> (on a desktop, try <https://kreaton.github.io/Cockpit/?demo>)

It is a Blazor WebAssembly app (.NET 10) that runs entirely in the browser, with no server or backend. Sensor readings and your position stay on your device.

## What's in it

- **Attitude indicator**: a tall, rectangular artificial horizon like a glass-cockpit display, with pitch ladder and bank scale, from the DeviceOrientation API.
- **Heading indicator** with magnetic heading and GPS track.
- **Ground speed** and **altimeter** with vertical speed, from the Geolocation API.
- **Set level**: mount the phone or tablet at whatever angle suits you, hold the aircraft level and tap **Set level** under the horizon. The offset is saved on the device for each screen orientation; **Reset** clears it.
- **Digital clock** with local time, UTC and elapsed time since you started.
- **Position** in degrees with accuracy, and a link to open it in Maps.
- Aviation units (kt · ft · fpm) or metric (km/h · m · m/s) at the tap of a button.
- **Demo mode** that flies a simulated flight, for desktops or a quick look. Add `?demo` to the URL to start in it.
- Keeps the screen awake while running, and works fullscreen from the home screen.

## Using it on a phone

Browsers only allow motion sensors and GPS on HTTPS, which GitHub Pages provides.

Open the link in Safari (or Chrome on Android), tap **Start sensors**, and allow Motion & Orientation and Location.
Hold the phone upright like a windshield (back camera facing forward), in portrait or landscape.
If it sits leaning back in a holder, tap **Set level** while level. On iPhone, lay it flat for a second once so the compass can calibrate. "Add to Home Screen" gives a fullscreen app.

## Caveats

- This is a toy, not a navigation instrument. Don't use it to fly, sail or drive.
- The attitude comes from the phone's orientation sensor alone, so turns and acceleration tilt the horizon, as they would on an uncompensated instrument.
- Altitude is GPS altitude, which is less accurate than position. Speed and track need the phone to be moving.

## Project layout

```
Cockpit.slnx
src/Cockpit/
  App.razor                    The instrument panel, start overlay and footer
  Components/                  SVG instruments (attitude, speed, altitude, heading) and the digital clock
  Services/
    AttitudeEstimator.cs       alpha/beta/gamma -> pitch, roll, heading (rotation matrix, no gimbal jumps)
    SensorHub.cs               State, JS callbacks, derived speed/track/vertical speed, demo mode
    Units.cs                   Aviation and metric units
  Fmt.cs                       Invariant-culture formatting for SVG
  BuildInfo.cs                 Version, build time and commit shown in the footer
  wwwroot/
    index.html                 Host page, <base href>
    css/app.css                All styling
    js/sensors.js              Thin bridge: permissions, sensor events, geolocation, wake lock
    manifest.webmanifest
    icons/                     App icons and favicon, rendered from art/icon.svg
art/icon.svg                   Source of the app icon
tools/
  make-icons.ps1               Renders the PNG icons from art/icon.svg
  make-banner.ps1              Takes the README banner (images/banner.png) from the running app
```

## Running locally

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run --project src/Cockpit
```

Then open http://localhost:64836 and use **Demo** mode (a desktop has no motion sensors).

To try the real sensors on a phone during development, serve it over HTTPS, for example with a tunnel: `cloudflared tunnel --url http://localhost:64836`.

Stop the app before building it again. A running dev server keeps the list of files it started with, and after a rebuild the page can hang while loading.

## Publishing

Pushing to `main` builds the app and deploys it to GitHub Pages (<https://kreaton.github.io/Cockpit/>) with [`.github/workflows/deploy.yml`](.github/workflows/deploy.yml). The version is `1.0.<run number>`, set in [`Directory.Build.props`](Directory.Build.props).

Pages serves the app from `/Cockpit/`, so the workflow rewrites `<base href="/" />` in `index.html` to match.

## Icons and banner

Both are made with PowerShell and headless Edge:

```bash
powershell -File tools/make-icons.ps1
pwsh -File tools/make-banner.ps1   # with the app running on localhost:64836
```

## Changelog

See [CHANGELOG.md](https://github.com/kreaton/Cockpit/blob/changelog/CHANGELOG.md) for what changed in each deployed version. It is rebuilt from the commit history after every deploy (`.github/workflows/changelog.yml`).

## License & Authorship

This project is distributed under the terms of the [MIT License](LICENSE).

**AI authorship note:** Most of the source code in this repository was generated with AI coding agents (Claude Code), under my direction and review. Purely AI-generated material may not be eligible for copyright protection in some jurisdictions. To the extent any part of this project is protected by copyright, it is licensed under the MIT License, and the license's warranty and liability disclaimers apply to the project as a whole.

<!-- notices:start -->
### Independent development

Cockpit is an independent, personal project developed by Per Hejndorf. It is not affiliated with, endorsed by or sponsored by Apple, Google, Cloudflare, Microsoft or any other rights holder. Product names and logos are trademarks of their respective owners and are used only to identify the services and tools the project works with.

### Third-party notices and asset provenance

[THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) lists every third-party library, font and online service the project uses, with version, licence, source and whether it was modified. It also records where the icons, images, audio and video came from and how they are licensed.
<!-- notices:end -->
