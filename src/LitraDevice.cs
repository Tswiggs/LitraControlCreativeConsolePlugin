using HidSharp;
using System;
using System.Linq;

namespace LitraControlPlugin;

/// <summary>
/// Represents a Logitech Litra Glow device and provides methods to control it via USB HID
/// </summary>
public class LitraDevice : IDisposable
{
    // Litra Glow USB identifiers
    private const int VendorId = 0x046d;  // Logitech
    private const int ProductIdGlow = 0xc900;  // Litra Glow
    private const int ProductIdBeam = 0xc901;  // Litra Beam (for future support)

    // HID command constants
    private const byte CommandPowerOn = 0x01;
    private const byte CommandPowerOff = 0x00;

    private HidDevice? _device;
    private HidStream? _stream;
    private bool _isOn;
    private bool _disposed;

    /// <summary>
    /// Gets whether the device is currently powered on
    /// </summary>
    public bool IsOn => _isOn;

    /// <summary>
    /// Gets whether the device is connected
    /// </summary>
    public bool IsConnected => _stream != null && _stream.CanWrite;

    /// <summary>
    /// Gets the device serial number
    /// </summary>
    public string? SerialNumber => _device?.GetSerialNumber();

    /// <summary>
    /// Discovers and returns all connected Litra devices
    /// </summary>
    /// <returns>Array of discovered Litra devices</returns>
    public static LitraDevice[] DiscoverDevices()
    {
        var deviceList = DeviceList.Local;
        var litraDevices = deviceList.GetHidDevices()
            .Where(d => d.VendorID == VendorId &&
                       (d.ProductID == ProductIdGlow || d.ProductID == ProductIdBeam))
            .Select(d => new LitraDevice(d))
            .ToArray();

        return litraDevices;
    }

    /// <summary>
    /// Creates a new LitraDevice instance for the given HID device
    /// </summary>
    private LitraDevice(HidDevice device)
    {
        _device = device;
    }

    /// <summary>
    /// Opens a connection to the Litra device
    /// </summary>
    /// <returns>True if connection was successful, false otherwise</returns>
    public bool Connect()
    {
        try
        {
            if (_device == null)
                return false;

            if (_stream != null && _stream.CanWrite)
                return true; // Already connected

            _stream = _device.Open();
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to connect to Litra device: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Closes the connection to the Litra device
    /// </summary>
    public void Disconnect()
    {
        _stream?.Close();
        _stream?.Dispose();
        _stream = null;
    }

    /// <summary>
    /// Turns the Litra device on
    /// </summary>
    /// <returns>True if successful, false otherwise</returns>
    public bool TurnOn()
    {
        if (!IsConnected && !Connect())
            return false;

        try
        {
            var command = new byte[] { 0x11, 0xff, 0x04, 0x1c, CommandPowerOn };
            SendCommand(command);
            _isOn = true;
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to turn on Litra device: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Turns the Litra device off
    /// </summary>
    /// <returns>True if successful, false otherwise</returns>
    public bool TurnOff()
    {
        if (!IsConnected && !Connect())
            return false;

        try
        {
            var command = new byte[] { 0x11, 0xff, 0x04, 0x1c, CommandPowerOff };
            SendCommand(command);
            _isOn = false;
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to turn off Litra device: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Toggles the power state of the Litra device
    /// </summary>
    /// <returns>True if successful, false otherwise</returns>
    public bool TogglePower()
    {
        return _isOn ? TurnOff() : TurnOn();
    }

    /// <summary>
    /// Sends a raw HID command to the device
    /// </summary>
    private void SendCommand(byte[] command)
    {
        if (_stream == null || !_stream.CanWrite)
            throw new InvalidOperationException("Device not connected");

        // HID reports need to be padded to the correct length (20 bytes for Litra)
        var report = new byte[20];
        Array.Copy(command, 0, report, 0, Math.Min(command.Length, report.Length));

        _stream.Write(report);
        _stream.Flush();
    }

    /// <summary>
    /// Disposes of the device connection
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
            return;

        Disconnect();
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
