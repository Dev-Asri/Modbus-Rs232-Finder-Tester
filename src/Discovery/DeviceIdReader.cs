using ModbusStudio.Core.Interfaces;
using ModbusStudio.Core.Models;

namespace ModbusStudio.Discovery;

/// <summary>
/// Reads FC 43/14 (MEI 0x0E) device identification and matches against local device profiles.
/// </summary>
public sealed class DeviceIdReader
{
    public async Task<DeviceIdentity> ReadAsync(
        IModbusTransport transport,
        byte unitId,
        byte readDeviceIdCode = 0x02,
        CancellationToken cancellationToken = default)
    {
        return await transport.ReadDeviceIdentificationAsync(unitId, readDeviceIdCode, 0x00, cancellationToken).ConfigureAwait(false);
    }

    public static bool IsProfileMatch(DeviceIdentity identity, DeviceProfile profile)
    {
        if (!profile.DeviceInfo.AutoMatchFc43)
            return false;

        bool vendorMatch = string.IsNullOrWhiteSpace(profile.DeviceInfo.VendorName)
            || string.Equals(identity.VendorName.Trim(), profile.DeviceInfo.VendorName.Trim(), StringComparison.OrdinalIgnoreCase);

        bool productMatch = !string.IsNullOrWhiteSpace(profile.DeviceInfo.ProductCode)
            && (string.Equals(identity.ProductCode.Trim(), profile.DeviceInfo.ProductCode.Trim(), StringComparison.OrdinalIgnoreCase)
                || string.Equals(identity.ModelName.Trim(), profile.DeviceInfo.ProductCode.Trim(), StringComparison.OrdinalIgnoreCase));

        return vendorMatch && productMatch;
    }
}
