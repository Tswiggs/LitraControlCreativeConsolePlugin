# Power Toggle Implementation

This document describes the implementation of the power toggle functionality for the Litra Control Creative Console Plugin.

## Overview

The power toggle feature allows users to control their Logitech Litra Glow lighting device from the MX Creative Console. The implementation consists of three main components:

1. **USB HID Communication Layer** - Direct device control via USB
2. **Device Management** - Discovery and tracking of Litra devices
3. **Action Handlers** - Integration with MX Creative Console buttons

## Architecture

### Core Components

#### LitraDevice (`src/LitraDevice.cs`)
- Handles low-level USB HID communication with Litra Glow devices
- Implements power on/off/toggle commands
- Uses HidSharp library for cross-platform USB access
- Device identifiers:
  - Vendor ID: 0x046d (Logitech)
  - Product ID: 0xc900 (Litra Glow)
  - Product ID: 0xc901 (Litra Beam - for future support)

**Power Commands:**
- Power On: `0x11, 0xff, 0x04, 0x1c, 0x01`
- Power Off: `0x11, 0xff, 0x04, 0x1c, 0x00`

#### LitraDeviceManager (`src/LitraDeviceManager.cs`)
- Manages device discovery and lifecycle
- Performs periodic device scanning (every 5 seconds)
- Provides events for device connection/disconnection
- Handles multiple devices (currently uses primary device)

#### Plugin (`src/Plugin.cs`)
- Main plugin entry point for Logi Actions SDK
- Singleton pattern for global access
- Provides high-level API for power control
- Manages device manager lifecycle

### Action Classes

Located in `src/Actions/`:

1. **PowerToggleAction** - Toggles between on/off states
   - Action ID: `com.tswiggs.litra.power.toggle`
   - Supports state feedback (on/off)

2. **PowerOnAction** - Explicitly turns light on
   - Action ID: `com.tswiggs.litra.power.on`

3. **PowerOffAction** - Explicitly turns light off
   - Action ID: `com.tswiggs.litra.power.off`

## USB Protocol

The Litra Glow uses a proprietary USB HID protocol. Commands are sent as 20-byte HID reports:

```
Byte Layout:
[0] = 0x11 (command header)
[1] = 0xff (command type)
[2] = 0x04 (function)
[3] = 0x1c (power control)
[4] = 0x01 for ON, 0x00 for OFF
[5-19] = 0x00 (padding)
```

## Dependencies

- **HidSharp 2.1.0** - Cross-platform USB HID library
- **.NET 8.0** - Runtime framework
- **Logi Actions SDK** - To be added (commented out in .csproj)

## Configuration

The plugin is configured via `metadata/loupedeckPackage.yaml`:
- Plugin metadata (name, version, author)
- Action definitions with IDs and descriptions
- Button state configurations
- Image references for UI

## Usage

When integrated with the MX Creative Console:

1. **User presses power toggle button**
2. **MX Creative Console → PowerToggleAction.OnButtonPressed()**
3. **PowerToggleAction → Plugin.TogglePower()**
4. **Plugin → LitraDeviceManager.TogglePrimaryDevicePower()**
5. **LitraDeviceManager → LitraDevice.TogglePower()**
6. **LitraDevice → USB HID command sent to hardware**

## Device Discovery

The plugin automatically discovers Litra devices:
1. Scans USB devices on startup
2. Periodic rescans every 5 seconds
3. Connects to first available device as "primary"
4. Fires events when devices are added/removed

## Error Handling

- Graceful handling of missing devices
- Console logging for debugging
- Connection retry on device reconnect
- Proper cleanup on plugin disposal

## Future Enhancements

The following features are planned for future releases:
- Brightness control (0-250 lux range)
- Color temperature control (2700K-6500K range)
- Multiple device support
- Device status monitoring with UI updates
- Visual feedback on console buttons
- Action icons

## Testing

To test this implementation:

1. **Build the plugin:**
   ```bash
   dotnet restore src/LitraControlPlugin.csproj
   dotnet build src/LitraControlPlugin.csproj -c Release -o win
   ```

2. **Connect a Litra Glow device** via USB

3. **Load the plugin** using Logi Plugin Tool

4. **Assign actions** to MX Creative Console buttons

5. **Test functionality:**
   - Press toggle button - light should turn on/off
   - Verify device reconnection handling
   - Check console logs for errors

## Known Limitations

1. **Logi Actions SDK not yet integrated** - Action classes need SDK base class inheritance once SDK is available
2. **No action icons** - Placeholder image references in manifest
3. **No visual feedback** - Button LED states not yet implemented
4. **Single device support** - Currently uses first discovered device
5. **No state persistence** - Power state not saved between plugin restarts

## Integration Notes

When the Logi Actions SDK package becomes available:

1. Uncomment the SDK package reference in `LitraControlPlugin.csproj`
2. Update action classes to inherit from SDK base action class
3. Implement SDK-specific lifecycle methods
4. Add visual feedback support for button LEDs
5. Implement proper action registration
6. Add action icons to `metadata/images/`

## References

- [Logi Actions SDK Documentation](https://logitech.github.io/actions-sdk-docs/)
- [HidSharp Library](https://github.com/IntergatedCircuits/HidSharp)
- [Litra Protocol Research](https://github.com/timrogers/litra) - JavaScript implementation
- [Litra Driver](https://github.com/kharyam/litra-driver) - Python implementation

## License

MIT License - See LICENSE file for details.
