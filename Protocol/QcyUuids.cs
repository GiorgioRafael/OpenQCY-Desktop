namespace OpenQCY_Desktop.Protocol;

public static class QcyUuids
{
    public static readonly Guid MainService = Guid.Parse("0000a001-0000-1000-8000-00805f9b34fb");
    public static readonly Guid Command = Guid.Parse("00001001-0000-1000-8000-00805f9b34fb");
    public static readonly Guid Notification = Guid.Parse("00001002-0000-1000-8000-00805f9b34fb");
    public static readonly Guid FirmwareVersion = Guid.Parse("00000007-0000-1000-8000-00805f9b34fb");
    public static readonly Guid Battery = Guid.Parse("00000008-0000-1000-8000-00805f9b34fb");
    public static readonly Guid Equalizer = Guid.Parse("0000000b-0000-1000-8000-00805f9b34fb");
    public static readonly Guid KeyFunctions = Guid.Parse("0000000d-0000-1000-8000-00805f9b34fb");

    public const ushort CompanyId = 0x521C;
    public const ushort N70BlackVendorId = 23872;
    public const ushort N70AlternateVendorId = 23877;
    public const ushort N60VendorId = 23874;
    public const ushort N60AlternateVendorId = 23879;

    public static bool IsSupported(ushort vendorId) =>
        vendorId is N70BlackVendorId or N70AlternateVendorId
            or N60VendorId or N60AlternateVendorId;

    public static bool LooksLikeQcyName(string? name) =>
        !string.IsNullOrWhiteSpace(name) &&
        (name.Contains("N70", StringComparison.OrdinalIgnoreCase) ||
            name.Contains("N60", StringComparison.OrdinalIgnoreCase)) &&
        (name.Contains("QCY", StringComparison.OrdinalIgnoreCase) ||
            name.Contains("MeloBuds", StringComparison.OrdinalIgnoreCase));

    public static string DisplayName(ushort vendorId) => vendorId switch
    {
        N60VendorId or N60AlternateVendorId => "QCY MeloBuds N60",
        N70BlackVendorId or N70AlternateVendorId => "QCY MeloBuds N70",
        _ => "QCY earbuds",
    };
}
