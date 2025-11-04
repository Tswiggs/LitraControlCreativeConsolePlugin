using System;

namespace LitraControlPlugin.Actions;

/// <summary>
/// Action that turns on the Litra device
/// </summary>
public class PowerOnAction
{
    private readonly Plugin _plugin;

    public const string ActionId = "com.tswiggs.litra.power.on";
    public const string ActionName = "Power On";
    public const string ActionDescription = "Turns on your Litra Glow light";

    public PowerOnAction()
    {
        _plugin = Plugin.Instance;
    }

    public void OnButtonPressed()
    {
        try
        {
            var success = _plugin.TurnOn();
            if (!success)
            {
                Console.WriteLine("Failed to turn on - no device connected or command failed");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error executing power on action: {ex.Message}");
        }
    }
}
