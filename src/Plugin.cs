using System;

namespace LitraControlPlugin;

/// <summary>
/// Main plugin class for Litra Glow control via MX Creative Console
/// This class serves as the entry point for the Logi Actions SDK plugin
/// </summary>
public class Plugin : IDisposable
{
    private static Plugin? _instance;
    private readonly LitraDeviceManager _deviceManager;
    private bool _disposed;

    /// <summary>
    /// Gets the singleton instance of the plugin
    /// </summary>
    public static Plugin Instance => _instance ?? throw new InvalidOperationException("Plugin not initialized");

    /// <summary>
    /// Gets the device manager for accessing Litra devices
    /// </summary>
    public LitraDeviceManager DeviceManager => _deviceManager;

    public Plugin()
    {
        _instance = this;
        _deviceManager = new LitraDeviceManager();

        // Subscribe to device events
        _deviceManager.DeviceDiscovered += OnDeviceDiscovered;
        _deviceManager.DeviceDisconnected += OnDeviceDisconnected;

        Console.WriteLine("Litra Control Plugin initialized");
    }

    /// <summary>
    /// Called when a new Litra device is discovered
    /// </summary>
    private void OnDeviceDiscovered(object? sender, LitraDevice device)
    {
        Console.WriteLine($"Litra device discovered: {device.SerialNumber}");
    }

    /// <summary>
    /// Called when a Litra device is disconnected
    /// </summary>
    private void OnDeviceDisconnected(object? sender, LitraDevice device)
    {
        Console.WriteLine($"Litra device disconnected: {device.SerialNumber}");
    }

    /// <summary>
    /// Toggles the power state of the primary Litra device
    /// </summary>
    /// <returns>True if successful, false otherwise</returns>
    public bool TogglePower()
    {
        try
        {
            var result = _deviceManager.TogglePrimaryDevicePower();
            if (result)
            {
                var device = _deviceManager.PrimaryDevice;
                Console.WriteLine($"Litra device power toggled to: {(device?.IsOn == true ? "ON" : "OFF")}");
            }
            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error toggling power: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Turns on the primary Litra device
    /// </summary>
    public bool TurnOn()
    {
        var device = _deviceManager.PrimaryDevice;
        if (device == null)
        {
            Console.WriteLine("No Litra device connected");
            return false;
        }
        return device.TurnOn();
    }

    /// <summary>
    /// Turns off the primary Litra device
    /// </summary>
    public bool TurnOff()
    {
        var device = _deviceManager.PrimaryDevice;
        if (device == null)
        {
            Console.WriteLine("No Litra device connected");
            return false;
        }
        return device.TurnOff();
    }

    /// <summary>
    /// Gets the current power state of the primary device
    /// </summary>
    public bool IsPowerOn()
    {
        var device = _deviceManager.PrimaryDevice;
        return device?.IsOn ?? false;
    }

    /// <summary>
    /// Disposes of the plugin and releases resources
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
            return;

        _deviceManager?.Dispose();
        _disposed = true;

        Console.WriteLine("Litra Control Plugin disposed");
        GC.SuppressFinalize(this);
    }

    // TODO: Future enhancements:
    // - Brightness control (0-250 lux range)
    // - Color temperature control (2700K-6500K range)
    // - Multiple device support
    // - Device status monitoring and UI updates
}
