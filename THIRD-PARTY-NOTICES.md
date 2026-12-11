# Third-party notices

**Cockpit** is © 2026 Per Hejndorf and is licensed under the [MIT License](LICENSE), except where stated below. This file lists the third-party components, assets and online services it uses, each under its own licence or terms. Licence texts and copyright notices are kept by the upstream projects at the *Source* links; where a licence requires its notice to travel with binaries, the upstream package already carries it.

_Last reviewed: 2026-12-11. Versions are the ones resolved in this repository at that date; Dependabot keeps them current, so check the project files for the exact version of a given release._

## Libraries included in the application

| Library | Version | Licence | Source | Modified |
|---|---|---|---|---|
| .NET runtime and Blazor WebAssembly (shipped in `_framework/`) | 10.0 | MIT | [dotnet/runtime](https://github.com/dotnet/runtime), [dotnet/aspnetcore](https://github.com/dotnet/aspnetcore) | No |
| Microsoft.AspNetCore.Components.WebAssembly | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.AspNetCore.Components.WebAssembly/10.0.16) | No |

<details>
<summary>Indirect (transitive) dependencies — 25 packages</summary>

These packages are pulled in by the libraries above and are shipped with the application. All are used unmodified.

| Library | Version | Licence | Source | Modified |
|---|---|---|---|---|
| Microsoft.AspNetCore.Authorization | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.AspNetCore.Authorization/10.0.16) | No |
| Microsoft.AspNetCore.Components | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.AspNetCore.Components/10.0.16) | No |
| Microsoft.AspNetCore.Components.Forms | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.AspNetCore.Components.Forms/10.0.16) | No |
| Microsoft.AspNetCore.Components.Web | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.AspNetCore.Components.Web/10.0.16) | No |
| Microsoft.AspNetCore.Metadata | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.AspNetCore.Metadata/10.0.16) | No |
| Microsoft.Extensions.Configuration | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.Configuration/10.0.16) | No |
| Microsoft.Extensions.Configuration.Abstractions | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.Configuration.Abstractions/10.0.16) | No |
| Microsoft.Extensions.Configuration.Binder | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.Configuration.Binder/10.0.16) | No |
| Microsoft.Extensions.Configuration.FileExtensions | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.Configuration.FileExtensions/10.0.16) | No |
| Microsoft.Extensions.Configuration.Json | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.Configuration.Json/10.0.16) | No |
| Microsoft.Extensions.DependencyInjection | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.DependencyInjection/10.0.16) | No |
| Microsoft.Extensions.DependencyInjection.Abstractions | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.DependencyInjection.Abstractions/10.0.16) | No |
| Microsoft.Extensions.Diagnostics | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.Diagnostics/10.0.16) | No |
| Microsoft.Extensions.Diagnostics.Abstractions | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.Diagnostics.Abstractions/10.0.16) | No |
| Microsoft.Extensions.FileProviders.Abstractions | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.FileProviders.Abstractions/10.0.16) | No |
| Microsoft.Extensions.FileProviders.Physical | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.FileProviders.Physical/10.0.16) | No |
| Microsoft.Extensions.FileSystemGlobbing | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.FileSystemGlobbing/10.0.16) | No |
| Microsoft.Extensions.Logging | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.Logging/10.0.16) | No |
| Microsoft.Extensions.Logging.Abstractions | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.Logging.Abstractions/10.0.16) | No |
| Microsoft.Extensions.Options | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.Options/10.0.16) | No |
| Microsoft.Extensions.Options.ConfigurationExtensions | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.Options.ConfigurationExtensions/10.0.16) | No |
| Microsoft.Extensions.Primitives | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.Primitives/10.0.16) | No |
| Microsoft.Extensions.Validation | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.Validation/10.0.16) | No |
| Microsoft.JSInterop | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.JSInterop/10.0.16) | No |
| Microsoft.JSInterop.WebAssembly | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.JSInterop.WebAssembly/10.0.16) | No |

</details>

## Build, test and tooling (not distributed)

Used to build or render promotional material only; not part of the shipped application.

| Library | Version | Licence | Source | Modified |
|---|---|---|---|---|
| Microsoft.AspNetCore.Components.WebAssembly.DevServer | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.AspNetCore.Components.WebAssembly.DevServer/10.0.16) | No |

## Online services

| Service | Used for | Terms |
|---|---|---|
| Cloudflare Web Analytics | Anonymous page-view counts (no cookies), loaded from `static.cloudflareinsights.com` in `index.html` | [Cloudflare terms](https://www.cloudflare.com/website-terms/) and [privacy policy](https://www.cloudflare.com/privacypolicy/) |
| Apple Maps | The "Open in Maps" link opens the current position on `maps.apple.com`; nothing is sent until the user taps it | [Apple Maps terms](https://www.apple.com/legal/internet-services/maps/) |
| Buy Me a Coffee | Link in the footer | [Buy Me a Coffee terms](https://www.buymeacoffee.com/terms) |

Motion, orientation and position come from the browser's own DeviceOrientation and Geolocation APIs on the user's device; the app sends none of it anywhere.

## Icons, images, audio and video

| Asset(s) | Origin | Licence |
|---|---|---|
| `art/icon.svg`, `src/Cockpit/wwwroot/icons/` (8 files: .png, rendered from `art/icon.svg` by `tools/make-icons.ps1`) | Drawn by the author as SVG (written with an AI coding agent), not made with an image-generation tool: an artificial horizon with sky, ground, pitch ladder and aircraft symbol | MIT (as part of this project) |
| `images/banner.png` | Screenshot of the app in demo mode, taken by `tools/make-banner.ps1` | MIT (as part of this project) |
| Attitude indicator, airspeed indicator, altimeter and heading indicator | Drawn as SVG by the app's own code (`Components/`) | MIT (as part of this project) |
| `src/Cockpit/wwwroot/bmc-logo.svg` | The Buy Me a Coffee cup logo, used only to mark the link to the author's Buy Me a Coffee page | Trademark of Buy Me a Coffee; not covered by this project's MIT licence |
| Emoji in the interface (💛) | Not shipped: drawn at run time by the fonts installed on the user's device | — |

## Trademarks

Microsoft, Windows, .NET, Blazor and other Microsoft product names are trademarks of the Microsoft group of companies. Apple, iPhone, iOS, Safari and Apple Maps are trademarks of Apple Inc. Cloudflare is a trademark of Cloudflare, Inc. Buy Me a Coffee and its logo are trademarks of their owner. All other product names, logos and brands mentioned in this repository are the property of their respective owners. They are used only to identify the services and tools this project works with, and their use does not imply endorsement.
