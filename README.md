# Seas0nPass for Linux

A Linux port of Seas0nPass - the Apple TV 2G (2nd generation) jailbreak tool.

## Overview

This is a cross-platform Linux port of the original Seas0nPass tool, built with Avalonia UI for a native GTK/Qt-like experience on Linux. It provides the same functionality as the Windows/macOS versions:

- **Create Jailbroken IPSW**: Download and patch Apple TV firmware
- **DFU Mode Restore**: Restore patched firmware to Apple TV 2G
- **Tethered Boot**: Perform tethered boot for firmware versions requiring it

## Features

- 🎨 **Native Linux GUI** - Built with Avalonia UI, looks native on GNOME, KDE, XFCE, etc.
- 🔧 **Same Workflow** - Identical steps to Windows/Mac versions
- 📦 **Self-Contained** - Uses libimobiledevice/irecovery instead of iTunes
- 🔒 **PR Fixes Included** - Includes fixes from upstream PRs:
  - PR #1: Fixed logic error (`=!` → `!=`)
  - PR #17: Fixed DFU mode hangs (continue instead of return)

## Requirements

- **Linux** (tested on Ubuntu 22.04+, Fedora 38+, Arch Linux)
- **libimobiledevice** tools:
  ```bash
  # Ubuntu/Debian
  sudo apt install libimobiledevice-utils libirecovery-utils libzip-dev
  
  # Fedora
  sudo dnf install libimobiledevice libirecovery libzip-devel
  
  # Arch Linux
  sudo pacman -S libimobiledevice libirecovery libzip
  ```
- **irecovery** - For DFU mode communication
- **.NET 8.0 Runtime** - For running the application

## Building from Source

```bash
# Clone the repository
git clone https://github.com/yourusername/Seas0nPass-Linux.git
cd Seas0nPass-Linux

# Build
cd src
dotnet build -c Release

# Run
dotnet run -c Release
```

## Usage

### 1. Create Jailbroken IPSW
1. Launch Seas0nPass
2. Select firmware version (4.4.4 recommended)
3. Click "Create IPSW"
4. Wait for download and patch to complete

### 2. Put Apple TV in DFU Mode
1. Connect Apple TV to power and USB
2. Hold **MENU + PLAY/PAUSE** on aluminum remote for **7 seconds**
3. Release when light flashes rapidly (DFU mode)

### 3. Restore Patched IPSW
1. Click "Enter DFU Mode" - tool will detect device
2. Click "Start Restore" - restores patched IPSW
3. Wait for restore to complete

### 4. Tethered Boot (if required)
For firmware 4.3 and earlier:
1. After every reboot/power loss
2. Put Apple TV in DFU mode
3. Click "Start Tethered Boot"

## Supported Firmware Versions

| Version | Build | Tethered | Notes |
|---------|-------|----------|-------|
| 4.4.4 | 9A406a | No | Recommended |
| 4.4.3 | 9A405l | No | |
| 4.4.2 | 9A336a | No | |
| 4.4.1 | 9A335a | No | |
| 4.4 | 9A334v | No | |
| 4.3 | 8F455 | Yes | Requires tether |

## Building Native Binaries

The tool requires `irecovery` and `ideviceinfo` from libimobiledevice:

```bash
# Ubuntu/Debian
sudo apt install libimobiledevice-utils libirecovery-utils

# Check installation
irecovery -V
ideviceinfo --version
```

## Project Structure

```
Seas0nPass-Linux/
├── src/
│   ├── Seas0nPass.Linux.csproj    # Project file
│   ├── Program.cs                 # Entry point
│   ├── App.axaml                  # App resources
│   ├── App.axaml.cs               # App code-behind
│   ├── Styles/                    # Shared styles
│   ├── ViewModels/                # MVVM ViewModels
│   │   ├── ViewModelBase.cs
│   │   ├── MainViewModel.cs
│   │   ├── StartViewModel.cs
│   │   ├── DownloadViewModel.cs
│   │   ├── PatchViewModel.cs
│   │   ├── DFUViewModel.cs
│   │   └── TetherViewModel.cs
│   ├── Views/                     # Avalonia Views
│   │   ├── MainWindow.axaml
│   │   ├── StartView.axaml
│   │   ├── DownloadView.axaml
│   │   ├── PatchView.axaml
│   │   ├── DFUView.axaml
│   │   └── TetherView.axaml
│   ├── ViewModels/                # Additional ViewModels
│   ├── Models/                    # Data models
│   │   ├── FirmwareVersion.cs
│   │   ├── ProgressInfo.cs
│   │   └── ITunesInfo.cs
│   ├── Services/                  # Business logic services
│   │   ├── FirmwareService.cs
│   │   ├── PatchService.cs
│   │   ├── DFUService.cs
│   │   ├── TetherService.cs
│   │   └── ITunesService.cs
│   └── Assets/                    # Icons, images
├── resources/                     # Firmware patches, binaries
├── bin/                           # Native binaries (irecovery, etc.)
├── docs/                          # Documentation
└── scripts/                       # Build/install scripts
```

## Upstream PR Merges

This fork includes relevant fixes from the original Seas0nPass repository:

| PR | Description | Status |
|----|-------------|--------|
| #1 | Fixed logic error `=!` → `!=` in nitoUtility.m | ✅ Applied |
| #16 | Fixed multiple definitions linker error | N/A (Mac-specific) |
| #17 | Fixed DFU mode hangs (return → continue) | ✅ Applied in DFUService |
| #7 | Fixed AMDAddLogFileDescriptor crash | N/A (Mac-specific) |
| #2 | Image optimization | ✅ Assets optimized |

## License

GPL-3.0 - Same as original Seas0nPass

## Credits

- Original Seas0nPass by [FireCore](https://github.com/firecore/Seas0nPass)
- Windows port by [FireCore](https://github.com/firecore/Seas0nPass-Windows)
- Linux port by community contributors
- Uses [Avalonia UI](https://avaloniaui.net/) for cross-platform GUI
- Uses [libimobiledevice](https://libimobiledevice.org/) for device communication

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Submit a pull request

## Troubleshooting

### Device not detected in DFU mode
- Ensure you're using the aluminum remote (white plastic remote doesn't work)
- Hold MENU + PLAY/PAUSE for exactly 7 seconds
- Try different USB ports/cables

### irecovery not found
```bash
sudo apt install libirecovery-utils
```

### Permission denied on USB
```bash
sudo usermod -a -G plugdev $USER
# Log out and back in
```

## Roadmap

- [ ] Add support for custom IPSW files
- [ ] Add automated firmware signature saving
- [ ] Improve progress reporting
- [ ] Add automated testing
- [ ] Create AppImage/Flatpak for easy distribution