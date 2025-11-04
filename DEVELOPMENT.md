# Development Guide

## Logi Actions SDK

This plugin is built using the Logi Actions SDK, which provides the framework for creating plugins for Logitech devices including the MX Creative Console.

### SDK Resources

- **Official Documentation**: https://logitech.github.io/actions-sdk-docs/
- **GitHub Repository**: https://github.com/Logitech/actions-sdk
- **Developer Community**: Logitech Developer Discord (link available on marketplace developer page)

### Prerequisites

1. **.NET SDK**: Install the latest .NET SDK (8.0 or later)
2. **IDE**: Visual Studio 2022 or Visual Studio Code with C# extension
3. **Logi Plugin Tool**: Download from Logi Developer site for plugin management
4. **Hardware**: MX Creative Console for testing

### Project Structure

```
src/
├── Plugin.cs              # Main plugin entry point
└── LitraControlPlugin.csproj  # Project configuration

metadata/
├── loupedeckPackage.yaml  # Plugin manifest (required)
└── icon256x256.png        # Plugin icon (required for distribution)

win/                       # Windows build output (generated)
mac/                       # macOS build output (generated)
```

### Building the Plugin

#### Windows
```bash
dotnet build src/LitraControlPlugin.csproj -c Release -o win
```

#### macOS
```bash
dotnet build src/LitraControlPlugin.csproj -c Release -o mac
```

### Creating a Plugin Package

The .lplug4 file is a zip archive containing:
- metadata/ directory with loupedeckPackage.yaml and icon
- win/ directory with Windows binaries (if Windows is supported)
- mac/ directory with macOS binaries (if macOS is supported)

Use the Logi Plugin Tool to package the plugin for distribution.

### Testing

The Logi Plugin Tool provides functionality for local testing of plugins before distribution.

### Key SDK Components (To Be Implemented)

1. **Plugin Class**: Inherits from base plugin class provided by SDK
2. **Action Handlers**: Methods to handle button presses, dial turns, etc.
3. **Device Communication**: Interface with Litra Glow device
4. **Settings Management**: Plugin configuration and user preferences
5. **UI Elements**: Custom buttons, dials, and visual feedback

## Next Steps

1. Add Logi Actions SDK NuGet package reference
2. Implement device discovery for Litra Glow
3. Create action handlers for MX Creative Console controls
4. Implement Litra Glow control API integration
5. Add comprehensive error handling
6. Create unit tests
7. Generate icon256x256.png
8. Test with actual hardware
9. Package for distribution

## References

- Litra Glow specifications and control protocol (to be researched)
- MX Creative Console button/dial mapping
- Logi Actions SDK API documentation
