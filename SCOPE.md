# Litra Control Plugin - Scope & Planning

## Overview
This document defines the scope and functionality for the Litra Control plugin for the MX Creative Console, enabling control of Logitech Litra Glow lighting devices.

## Litra Glow Device Capabilities

The Litra Glow supports the following controls:
- **Power**: On/Off toggle
- **Brightness**: Adjustable 0-100% (max 250 lumens)
- **Color Temperature**: Adjustable 2700K-6500K (warm to cool white)

## Plugin Button Architecture

### 1. Main Menu Button
**Function**: Opens a sub-menu displaying all available Litra controls

**Button Display**:
- Icon: Litra Glow device icon
- Label: "Litra Control"
- State indicator: Shows current power state (on/off) via icon or color

**Sub-menu Contents**:
When pressed, displays the following options:
- Power Toggle button
- Brightness Control button
- Temperature Control button
- Device Selection button (if multiple devices detected)

### 2. Power Toggle Button

**Function**: Direct power on/off control

**Behavior**:
- Single press: Toggle power state (on → off, off → on)
- Visual feedback: Icon changes based on power state
- Available: Both as standalone button AND in sub-menu

**Display States**:
- On: Bright/highlighted icon
- Off: Dimmed/grey icon

### 3. Brightness Control Button

**Function**: Adjust brightness level (0-100%)

**Behavior**:
- Opens adjustment sub-dialog with up/down controls
- Similar to built-in Creative Console adjustment buttons
- Shows current brightness level as percentage or visual indicator

**Sub-dialog Controls**:
- **Up button**: Increase brightness (increment by 5-10%)
- **Down button**: Decrease brightness (decrement by 5-10%)
- **Display**: Shows current brightness value (e.g., "75%")
- **Quick presets** (optional):
  - 25% (Low)
  - 50% (Medium)
  - 75% (High)
  - 100% (Max)

**Available**: Both as standalone button AND in sub-menu

### 4. Temperature Control Button

**Function**: Adjust color temperature (2700K-6500K)

**Behavior**:
- Opens adjustment sub-dialog with up/down controls
- Similar to built-in Creative Console adjustment buttons
- Shows current temperature in Kelvin

**Sub-dialog Controls**:
- **Up button**: Increase temperature (cooler/more blue) - increment by 200-500K
- **Down button**: Decrease temperature (warmer/more yellow) - decrement by 200-500K
- **Display**: Shows current temperature value (e.g., "3200K")
- **Quick presets** (optional):
  - 2700K (Warm/Sunset)
  - 3200K (Warm White)
  - 4500K (Neutral)
  - 5600K (Daylight)
  - 6500K (Cool/Bright)

**Available**: Both as standalone button AND in sub-menu

### 5. Device Selection Button (Multi-Device Support)

**Function**: Select which Litra device to control (if multiple devices connected)

**Behavior**:
- Opens list of detected Litra devices
- Shows device names/identifiers
- Indicates currently selected device
- Auto-selects if only one device detected

**Available**: In sub-menu only (conditional - only appears if multiple devices detected)

## Button Layout Options

### Option A: Compact (4 buttons)
Users can add the following buttons to their console:
1. **Main Menu** - Opens sub-menu with all controls
2. **Power Toggle** - Direct power control
3. **Brightness** - Opens brightness adjustment
4. **Temperature** - Opens temperature adjustment

### Option B: Menu Only (1 button)
Users can add just:
1. **Main Menu** - Opens sub-menu with all controls inside

### Option C: Full Suite (Individual buttons only)
Users can add individual controls:
1. **Power Toggle**
2. **Brightness**
3. **Temperature**

All approaches provide the same functionality; users can choose their preferred layout.

## Technical Implementation Requirements

### Device Communication
- **USB HID Communication**: Interface with Litra Glow via USB HID protocol
- **Device Discovery**: Detect connected Litra Glow devices
- **State Synchronization**: Read current device state (power, brightness, temperature)
- **Command Execution**: Send control commands to device

### SDK Integration
- **Logi Actions SDK**: Utilize SDK for Creative Console integration
- **Button Registration**: Register all button types with the console
- **Event Handling**: Handle button press, dial turn, and sub-menu events
- **Visual Feedback**: Update button displays based on device state

### State Management
- **Current State Tracking**: Maintain sync with device state
- **Multi-Device Support**: Track state for multiple devices independently
- **Persistence**: Remember last selected device and settings

### Error Handling
- **Device Not Found**: Handle case when no Litra devices detected
- **Connection Loss**: Handle device disconnect during operation
- **USB Communication Errors**: Graceful handling of communication failures
- **User Feedback**: Display error states on buttons

## User Experience Considerations

### Visual Feedback
- Real-time updates of button states
- Clear indication of current values (brightness %, temperature K)
- Visual differentiation between on/off states
- Loading/processing indicators for slower operations

### Interaction Flow
1. User presses Main Menu or individual button
2. Sub-menu/dialog appears instantly
3. Adjustments update device in real-time
4. Visual feedback confirms changes
5. Exit sub-menu to return to main screen

### Performance
- Commands execute within 100ms
- UI updates within 50ms
- Smooth adjustment transitions
- No lag or stuttering during rapid adjustments

## Future Enhancement Possibilities (Out of Current Scope)

- **Presets Management**: Save and recall custom lighting presets
- **Scene Integration**: Trigger lighting changes based on active application
- **Scheduling**: Time-based lighting adjustments
- **Multiple Device Control**: Control all devices simultaneously
- **Advanced Effects**: Blinking, fading, or other effects
- **Litra Beam Support**: Support for other Litra product lines

## Dependencies

### External Libraries
- **Logi Actions SDK**: For Creative Console integration (NuGet package)
- **HIDSharp or similar**: For USB HID communication with Litra Glow
- **System.Device.Usb** (or platform-specific USB libraries)

### Hardware Requirements
- MX Creative Console device
- Litra Glow lighting device
- USB connection for Litra Glow

### Software Requirements
- .NET 8.0 or later
- Logi Options+ installed (for Creative Console support)
- Windows 10+ or macOS 12+

## Success Criteria

The plugin will be considered complete when:
1. ✅ All buttons (main menu, power, brightness, temperature) are functional
2. ✅ Sub-menu navigation works smoothly
3. ✅ Adjustment dialogs allow precise control of brightness and temperature
4. ✅ Device state synchronizes correctly
5. ✅ Visual feedback is clear and responsive
6. ✅ Multi-device support functions correctly
7. ✅ Error handling covers common failure scenarios
8. ✅ Plugin can be packaged and installed via .lplug4 file
9. ✅ Testing validates functionality on both Windows and macOS

## Development Phases

### Phase 1: Foundation
- Set up Logi Actions SDK integration
- Implement USB HID communication with Litra Glow
- Basic device discovery and connection

### Phase 2: Core Functionality
- Implement power toggle
- Implement brightness control
- Implement temperature control
- Basic button registration

### Phase 3: UI/UX
- Create main menu button with sub-menu
- Create adjustment dialogs for brightness/temperature
- Implement visual feedback and state indicators

### Phase 4: Polish & Testing
- Multi-device support
- Error handling and edge cases
- Cross-platform testing (Windows/macOS)
- Performance optimization

### Phase 5: Packaging & Distribution
- Create plugin icon
- Package .lplug4 file
- Documentation and user guide
- Release preparation
