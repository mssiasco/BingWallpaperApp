# Bing Wallpaper App

A Windows desktop tray application that automatically downloads and applies wallpaper images from Bing, Unsplash, or Windows Spotlight. It keeps an on-disk image inventory and can fall back to that inventory when the device is offline.

## Features

- Three image sources:
  - Bing daily-image feed
  - Unsplash API with search, topic, collection, and content filters
  - Windows Spotlight API (v3 or v4)
- Automatic wallpaper changes on a configurable interval (1-1440 minutes)
- Manual **Change Wallpaper** action from the system tray
- Per-monitor wallpaper selection on multi-monitor systems
- Local wallpaper fallback when internet access is unavailable
- Configurable image inventory folder
- Optional HTTP proxy with username/password authentication
- Windows startup registration through `HKCU\...\Windows\CurrentVersion\Run`
- Duplicate avoidance for previously downloaded images
- High-DPI-aware Windows Forms interface

## Requirements

- Windows 10 or Windows 11
- .NET 8 SDK for building from source
- Internet access for Bing, Unsplash, or Spotlight downloads
- An Unsplash access key only when using the Unsplash source

The published app targets `net8.0-windows` and can be distributed as a win-x64 or win-x86 self-contained single-file application.

## Quick Start

### Run a prebuilt build

A prebuilt executable may be available under `bin/Release/net8.0-windows/` or `bin/Release/net8.0-windows/publish/`. Run `BingWallpaperApp.exe`.

The app starts in the Windows notification area. It does not create a normal application window. Open the tray icon context menu to configure or change settings.

### Build and run from source

From the repository root:

```powershell
dotnet restore
dotnet build -c Release
dotnet run --project .\BingWallpaperApp.csproj
```

To run the existing win-x64 configuration:

```powershell
dotnet run --project .\BingWallpaperApp.csproj -r win-x64
```

## First Use

1. Right-click the tray icon.
2. Select **Settings**.
3. Choose an image source: `Bing`, `Unsplash`, or `Spotlight`.
4. Set the inventory folder and change interval.
5. Configure the source-specific options.
6. Click **Save**.

The app attempts to apply a wallpaper immediately when it starts and also on each scheduled timer tick.

## Tray Menu

| Item | Behavior |
|---|---|
| Settings | Opens the configuration window |
| Change Wallpaper | Downloads or selects a wallpaper immediately |
| Open Inventory Path | Opens the configured inventory folder in Explorer |
| Auto Change Wallpaper | Enables or disables scheduled changes |
| Auto Start with Windows | Registers or removes the app in the current user's startup list |
| Exit | Closes the tray app |

## Configuration

Settings are stored as JSON in:

```text
%AppData%\BingWallpaperApp\settings.json
```

The default inventory location is:

```text
%UserProfile%\Pictures\BingWallpapers
```

### General settings

| Setting | Default | Description |
|---|---|---|
| Interval | `60` minutes | Scheduled change interval; range is 1-1440 minutes |
| Inventory Path | Pictures\BingWallpapers | Folder used to cache downloaded images |
| Image Source | `Bing` | Bing, Unsplash, or Spotlight |
| Different Wallpaper on Each Monitor | `false` | Assigns a separate image to each detected monitor |
| Use Local Inventory When Offline | `true` | Uses a random cached JPG, JPEG, PNG, BMP, or WebP file |
| Auto Change Wallpaper | `true` | Starts the scheduled timer |
| Auto Start with Windows | `false` | Adds `BingWallpaperApp.exe` to the current user's Run registry key |

### Bing settings

| Setting | Options | Default |
|---|---|---|
| Image Size | `UHD`, `1920x1080`, `1366x768` | `UHD` |

Bing settings are part of the app's common source configuration. Downloaded files are named from their Bing copyright text and a hash, and existing matching files are reused.

### Unsplash settings

Unsplash requires an access key.

| Setting | Default | Description |
|---|---|---|
| Access Key | Empty | Unsplash API Client ID used as a bearer authorization header |
| Query | `wallpaper` | Search query for random photos |
| Topics | Empty | Optional comma-separated Unsplash topic IDs |
| Content Filter | `high` | `high` or `low` |
| Collections | Empty | Optional comma-separated Unsplash collection IDs |
| Quality (`q`) | `100` | Raw-image quality parameter; range 1-100 |
| NR | `20` | Optional `nr` request parameter; range 0-100 |
| NRS | `20` | Optional `nrs` request parameter; range 0-100 |

Without an access key, Unsplash mode returns no downloaded images.

### Spotlight settings

| Setting | Options | Default |
|---|---|---|
| Locale | `Auto` or listed locale | `Auto` |
| API Version | `v4`, `v3` | `v4` |

V4 uses the Windows 11 Spotlight endpoint and supports 4K landscape images. V3 uses the Windows 10 endpoint and includes SHA-256/file-size integrity fields when supplied by the API.

### Proxy settings

| Setting | Default | Description |
|---|---|---|
| Use Proxy | `false` | Enables HTTP proxy use |
| Address | Empty | Proxy host or address |
| Port | `8080` | Proxy port |
| Username | Empty | Optional proxy username |
| Password | Empty | Optional proxy password |

The proxy settings apply to source downloads and connectivity checks.

## Multi-Monitor Behavior

When **Different Wallpaper on Each Monitor** is enabled, the app:

1. Detects the monitor count and device paths.
2. Downloads or selects up to one image per monitor.
3. Applies each image through the Windows Desktop Wallpaper COM interface.

If per-monitor setup is unavailable or only one monitor is detected, the app applies the first selected image to all monitors.

## Offline Behavior

Before downloading, the app performs a short HEAD request to Google's no-content endpoint. If connectivity fails:

- With local fallback enabled, it chooses a random supported image from the inventory folder and applies it.
- With local fallback disabled, it returns without changing the wallpaper.

A missing inventory folder or inventory containing no supported images also prevents a wallpaper change.

## Publishing

The repository includes `Properties/PublishProfiles/FolderProfile.pubxml`, configured for:

- Release configuration
- win-x64 runtime
- Self-contained deployment
- Single-file output
- Ready-to-run compilation

Publish with:

```powershell
dotnet publish .\BingWallpaperApp.csproj -p:PublishProfile=FolderProfile -c Release
```

The profile publishes to:

```text
bin\Release\net8.0-windows\publish\win-x64\
```

### Build other architectures

```powershell
dotnet publish .\BingWallpaperApp.csproj -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true
dotnet publish .\BingWallpaperApp.csproj -c Release -r win-x86 --self-contained true /p:PublishSingleFile=true
```

Publish output is written to the standard `bin/Release/net8.0-windows/publish/<runtime-id>/` location unless overridden.

## Project Structure

| File | Responsibility |
|---|---|
| `Program.cs` | Application entry point and Windows Forms initialization |
| `TrayApplicationContext.cs` | Tray icon, menu, timer, startup registration, and exit lifecycle |
| `SettingsForm.cs/.Designer.cs` | Settings UI and save handling |
| `AppSettings.cs` | Settings model and JSON persistence |
| `WallpaperService.cs` | Source selection, downloading, caching, connectivity, and wallpaper application |
| `SpotlightApi.cs` | Windows Spotlight API request and response parsing |
| `MonitorService.cs` | Multi-monitor discovery and per-monitor wallpaper assignment |
| `FileHashHelper.cs` | File and stream hashing utilities |
| `app.ico` | Application and tray icon asset |

## Data and Privacy

- Settings, including proxy credentials and the Unsplash access key, are stored locally in `%AppData%\BingWallpaperApp\settings.json`.
- Downloaded wallpapers are stored in the configured inventory path.
- Network requests are sent to Bing, Unsplash, or Microsoft Spotlight, depending on the selected source.
- The app checks connectivity through `http://www.google.com/gen_204`.
- There is no built-in telemetry or analytics service in this project.

## Troubleshooting

### No wallpaper appears

- Confirm internet access.
- Confirm the selected source and required credentials.
- If Unsplash is selected, verify that an access key is configured.
- Open the inventory folder and confirm it contains images.
- Try **Change Wallpaper** manually.

### The app is missing from the tray

- Check Windows notification-area settings.
- Restart `BingWallpaperApp.exe`.

### Startup registration does not work

- Use **Auto Start with Windows** from the tray menu again.
- Verify the registry value under:

```text
HKCU\SOFTWARE\Microsoft\Windows\CurrentVersion\Run
```

- The registration uses the path of the currently running executable.

### Unsplash requests fail

- Verify the access key.
- Check topic and collection IDs.
- Confirm the Unsplash account has API access and has not exhausted its quota.

### Proxy connections fail

- Verify the proxy address and port.
- Test username/password values.
- Confirm the proxy supports the source endpoints and the app's HEAD connectivity check.

## Development Notes

- The app is a Windows Forms desktop application with an application context rather than a main form.
- JSON parsing uses Newtonsoft.Json.
- Wallpaper application uses `SystemParametersInfo` for a single image or the Desktop Wallpaper COM interface for per-monitor assignment.
- Network operations have a 30-second HTTP timeout; connectivity checks have a 5-second timeout.
