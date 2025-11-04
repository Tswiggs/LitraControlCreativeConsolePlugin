using System;

namespace LitraControlPlugin.Actions;

/// <summary>
/// Action that toggles the power state of the Litra device
/// This class will be integrated with the Logi Actions SDK when the SDK package is added
/// </summary>
public class PowerToggleAction
{
    private readonly Plugin _plugin;

    /// <summary>
    /// Gets the unique identifier for this action
    /// </summary>
    public const string ActionId = "com.tswiggs.litra.power.toggle";

    /// <summary>
    /// Gets the display name for this action
    /// </summary>
    public const string ActionName = "Toggle Power";

    /// <summary>
    /// Gets the description for this action
    /// </summary>
    public const string ActionDescription = "Toggles the power state of your Litra Glow light";

    public PowerToggleAction()
    {
        _plugin = Plugin.Instance;
    }

    /// <summary>
    /// Called when the action button is pressed on the MX Creative Console
    /// This method will be called by the Logi Actions SDK framework
    /// </summary>
    public void OnButtonPressed()
    {
        try
        {
            var success = _plugin.TogglePower();
            if (!success)
            {
                Console.WriteLine("Failed to toggle power - no device connected or command failed");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error executing power toggle action: {ex.Message}");
        }
    }

    /// <summary>
    /// Gets the current state for UI feedback
    /// Returns true if the light is on, false otherwise
    /// </summary>
    public bool GetCurrentState()
    {
        return _plugin.IsPowerOn();
    }

    // TODO: Once Logi Actions SDK is integrated, implement:
    // - Inherit from SDK base action class
    // - Override SDK-specific methods for button press handling
    // - Implement visual feedback (LED on button)
    // - Add icon support
    // - Handle connection state changes
}
