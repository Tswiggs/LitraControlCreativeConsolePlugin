using System;

namespace LitraControlPlugin.Actions;

/// <summary>
/// Action that turns off the Litra device
/// </summary>
public class PowerOffAction
{
    private readonly Plugin _plugin;

    public const string ActionId = "com.tswiggs.litra.power.off";
    public const string ActionName = "Power Off";
    public const string ActionDescription = "Turns off your Litra Glow light";

    public PowerOffAction()
    {
        _plugin = Plugin.Instance;
    }

    public void OnButtonPressed()
    {
        try
        {
            var success = _plugin.TurnOff();
            if (!success)
            {
                Console.WriteLine("Failed to turn off - no device connected or command failed");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error executing power off action: {ex.Message}");
        }
    }
}
