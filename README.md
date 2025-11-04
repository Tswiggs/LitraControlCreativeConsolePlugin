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

## Building

TBD - Build instructions will be added once implementation begins.

## Installation

TBD - Installation instructions will be added once the plugin is functional.

## License

MIT License - See LICENSE file for details.

## Acknowledgments

- Built with [Logi Actions SDK](https://github.com/Logitech/actions-sdk)
- Supports Logitech MX Creative Console and Litra Glow devices
