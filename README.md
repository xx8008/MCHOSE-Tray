<p align="center">
  <img src="assets/app.png" width="96" alt="MCHOSE Tray neon mouse icon">
</p>

<h1 align="center">MCHOSE Tray — Neon Obsidian Edition</h1>

<p align="center">
  A lightweight, 100% offline Windows tray utility for MCHOSE mice — featuring a custom
  <strong>Neon Obsidian UI</strong>, <strong>clockwise-spinning RGB hover glows</strong>,
  <strong>6 switchable themes &amp; color cycles</strong>, and direct USB HID control without
  vendor bloat or telemetry.
</p>

<p align="center">
  <img src="docs/images/battery-ui.png" width="54%" alt="Battery Dashboard">
  <img src="docs/images/mouse-ui.png" width="44%" alt="Mouse Settings">
</p>

## What It Does

MCHOSE Tray talks directly to your MCHOSE mouse over local USB HID (both 2.4 GHz wireless receiver and USB cable), giving you live battery telemetry and full onboard sensor configuration without needing M HUB or any background web services.

## Cool Features

### Neon Obsidian UI & 6 Switchable Themes
- **6 Built-In Themes & Matching Color Cycles** (switchable live in **Settings → Theme & colorway**):
  - **Aurora Cyber** — Cyan → Electric Blue → Violet → Magenta
  - **Crimson Ember** — Crimson → Coral → Amber Gold → Rose
  - **Emerald Matrix** — Neon Mint → Emerald → Teal → Lime
  - **Solar Flare** — Amber → Gold → Flame → Peach
  - **Royal Synthwave** — Hot Pink → Neon Purple → Electric Violet → Cyan
  - **Arctic Frost** — Ice White → Sky → Cobalt → Mint
- **Clockwise-Spinning Multi-Color Hover Glows**: Hovering over cards, navigation items, buttons, toggle switches, dropdowns, or DPI inputs illuminates them with a smooth, GPU-accelerated clockwise-spinning neon border and outer halo (zero animation overhead when idle).
- **Color-Cycling Power Bar & Pulsing Font Glow**: The battery progress bar continuously flows through the active theme's 4 neon colors, paired with crisp white text and a breathing theme-colored glow.
- **Custom Dark Title Bar & Neon Mouse Logo**: Frameless dark window chrome with glowing caption buttons and a custom neon mouse + wireless signal icon.

### Glowing Taskbar Tray Icon & Hover Popup
<p align="left">
  <img src="docs/images/tray-popup.png" height="90" alt="Glowing tray hover popup">
  <img src="docs/images/tray-charging.png" height="72" alt="Charging tray icon">
</p>

- **Color-Cycling Tray Badge**: Pre-rendered 24-frame neon badge right in your Windows taskbar that smoothly cycles through your active theme's colorway (plus a glowing lightning bolt and animated fill bar while charging, and a pulsing crimson/amber alert when battery is low).
- **Custom Floating Hover Popup**: Hovering over the tray icon displays a custom borderless, glowing popup card with the device name, live battery %, connection type, and flowing battery bar.
- **Low / Critical / Full Battery Notifications**: Optional Windows toast notifications so you know when to plug in or unplug.

### Direct Onboard Mouse Settings
All changes are written straight to the mouse's own onboard memory:
- **Mode**: Performance / Gaming / Extreme
- **DPI**: Up to 6 stages (200 – 42,000 DPI) + active stage selection
- **Polling Rate**: 125 – 8000 Hz (independently for 2.4 GHz receiver and USB cable)
- **Sensor Tuning**: Lift-off distance (0.7 / 1.0 / 2.0 mm), Motion Sync, Angle Snapping, Ripple Control, Key Debounce (0 – 20 ms), Sleep Timer (1 – 100 min or Never), Sensor Rotation (−30° to +30°)

## Privacy & Performance
- **100% Offline**: Zero network requests, zero telemetry, zero accounts.
- **Portable**: Single-folder build; settings are saved locally in `%LOCALAPPDATA%\MchoseTray\settings.json`.
- **Gaming-Friendly**: Tray animations swap pre-rendered icon handles in memory, hover glows only run while hovered, and the main window is released when closed.

## Building

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) on Windows:

```powershell
dotnet build MCHOSE.sln

# Standalone single-file exe (no runtime needed)
dotnet publish MCHOSE.csproj -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:EnableCompressionInSingleFile=true -p:DebugType=none -o publish/sc
```

## Credits & License
Forked from [michalzembron/MCHOSE-Tray](https://github.com/michalzembron/MCHOSE-Tray) and customized with the Neon Obsidian UI, multi-theme colorway engine, glowing tray icons, and floating hover popup.  
Licensed under the [MIT License](LICENSE).
