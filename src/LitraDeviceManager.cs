using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace LitraControlPlugin;

/// <summary>
/// Manages discovery and tracking of Litra devices
/// </summary>
public class LitraDeviceManager : IDisposable
{
    private readonly List<LitraDevice> _devices = new();
    private readonly Timer _discoveryTimer;
    private bool _disposed;

    /// <summary>
    /// Event fired when a new device is discovered
    /// </summary>
    public event EventHandler<LitraDevice>? DeviceDiscovered;

    /// <summary>
    /// Event fired when a device is disconnected
    /// </summary>
    public event EventHandler<LitraDevice>? DeviceDisconnected;

    /// <summary>
    /// Gets the list of currently connected devices
    /// </summary>
    public IReadOnlyList<LitraDevice> Devices => _devices.AsReadOnly();

    /// <summary>
    /// Gets the first available Litra device, or null if none are connected
    /// </summary>
    public LitraDevice? PrimaryDevice => _devices.FirstOrDefault();

    public LitraDeviceManager()
    {
        // Start periodic device discovery (every 5 seconds)
        _discoveryTimer = new Timer(DiscoveryCallback, null, TimeSpan.Zero, TimeSpan.FromSeconds(5));
    }

    /// <summary>
    /// Performs device discovery
    /// </summary>
    public void DiscoverDevices()
    {
        try
        {
            var discoveredDevices = LitraDevice.DiscoverDevices();

            // Remove disconnected devices
            var disconnectedDevices = _devices.Where(d => !d.IsConnected).ToList();
            foreach (var device in disconnectedDevices)
            {
                _devices.Remove(device);
                DeviceDisconnected?.Invoke(this, device);
                device.Dispose();
            }

            // Add newly discovered devices
            foreach (var device in discoveredDevices)
            {
                var serialNumber = device.SerialNumber;
                if (!_devices.Any(d => d.SerialNumber == serialNumber))
                {
                    if (device.Connect())
                    {
                        _devices.Add(device);
                        DeviceDiscovered?.Invoke(this, device);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during device discovery: {ex.Message}");
        }
    }

    /// <summary>
    /// Timer callback for periodic device discovery
    /// </summary>
    private void DiscoveryCallback(object? state)
    {
        DiscoverDevices();
    }

    /// <summary>
    /// Toggles power on the primary device
    /// </summary>
    /// <returns>True if successful, false otherwise</returns>
    public bool TogglePrimaryDevicePower()
    {
        var device = PrimaryDevice;
        if (device == null)
        {
            Console.WriteLine("No Litra device connected");
            return false;
        }

        return device.TogglePower();
    }

    /// <summary>
    /// Turns on all connected devices
    /// </summary>
    public void TurnOnAll()
    {
        foreach (var device in _devices)
        {
            device.TurnOn();
        }
    }

    /// <summary>
    /// Turns off all connected devices
    /// </summary>
    public void TurnOffAll()
    {
        foreach (var device in _devices)
        {
            device.TurnOff();
        }
    }

    /// <summary>
    /// Disposes of all devices and stops discovery
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
            return;

        _discoveryTimer?.Dispose();

        foreach (var device in _devices)
        {
            device.Dispose();
        }
        _devices.Clear();

        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
