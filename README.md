# Litra Control Creative Console Plugin

A plugin for the MX Creative Console device to control the Litra Glow by Logitech.

## Overview

This plugin enables control of Logitech Litra Glow lighting devices through the MX Creative Console, providing intuitive access to brightness, temperature, and power controls.

## Platform Support

- Windows
- macOS

## Development

This plugin is built using the Logi Actions SDK, which leverages C# and .NET for plugin development.

### Prerequisites

- .NET SDK
- Visual Studio or Visual Studio Code with C# extension
- Logi Plugin Tool
- MX Creative Console hardware (for testing)

### Project Structure

```
LitraControlCreativeConsolePlugin/
├── src/                          # Source code
├── metadata/                     # Plugin manifest and assets
│   ├── loupedeckPackage.yaml    # Plugin configuration
│   └── icon256x256.png          # Plugin icon
├── win/                          # Windows binaries (build output)
├── mac/                          # macOS binaries (build output)
└── README.md
```

## Features

### Implemented
- ✅ Power toggle (on/off/toggle)
- ✅ Automatic device discovery
- ✅ USB HID communication
- ✅ Multi-device support (uses primary device)

### Planned
- ⏳ Brightness control (0-250 lux)
- ⏳ Color temperature control (2700K-6500K)
- ⏳ Button LED feedback
- ⏳ Action icons

## Building

### Prerequisites
- .NET SDK 8.0 or later
- Visual Studio 2022 or VS Code with C# extension

### Build Commands

**Windows:**
```bash
dotnet restore src/LitraControlPlugin.csproj
dotnet build src/LitraControlPlugin.csproj -c Release -o win
```

**macOS:**
```bash
dotnet restore src/LitraControlPlugin.csproj
dotnet build src/LitraControlPlugin.csproj -c Release -o mac
```

## Installation

1. Build the plugin for your platform (see above)
2. Use the Logi Plugin Tool to package the plugin
3. Install via Logi Options+ software
4. Assign actions to MX Creative Console buttons

See [IMPLEMENTATION.md](IMPLEMENTATION.md) for detailed technical documentation.

## License

MIT License - See LICENSE file for details.

## Acknowledgments

- Built with [Logi Actions SDK](https://github.com/Logitech/actions-sdk)
- Supports Logitech MX Creative Console and Litra Glow devices
