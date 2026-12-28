using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml.Linq;
using ManagedNativeWifi;

namespace WifiManager.Services;

// Native temporary profiles let Windows connect without installing a saved password.
internal static class TemporaryWifiProfile
{
    public static string Create(AvailableNetworkInfo info, string password)
    {
        var hex = Convert.ToHexString(info.Ssid.ToBytes());
        if (hex.Length == 0 || info.BssType != BssType.Infrastructure)
            throw new WifiOperationException("Use Windows Wi-Fi settings to configure this network first.");

        var authentication = (info.AuthenticationAlgorithm, info.CipherAlgorithm) switch
        {
            (AuthenticationAlgorithm.Open, CipherAlgorithm.None) when !info.IsSecurityEnabled => "open",
            (AuthenticationAlgorithm.RSNA_PSK, CipherAlgorithm.CCMP) => "WPA2PSK",
            (AuthenticationAlgorithm.WPA3_SAE, CipherAlgorithm.CCMP) => "WPA3SAE",
            _ => throw new WifiOperationException("Set up this security type in Windows Wi-Fi settings, then refresh.")
        };
        XNamespace ns = "http://www.microsoft.com/networking/WLAN/profile/v1";
        var security = new XElement(ns + "security",
            new XElement(ns + "authEncryption",
                new XElement(ns + "authentication", authentication),
                new XElement(ns + "encryption", info.IsSecurityEnabled ? "AES" : "none"),
                new XElement(ns + "useOneX", false)));

        if (info.IsSecurityEnabled)
        {
            bool rawKey = authentication == "WPA2PSK" && password.Length == 64 && password.All(Uri.IsHexDigit);
            if (!rawKey && (password.Length is < 8 or > 63 || password.Any(char.IsControl)))
                throw new WifiOperationException("Enter a valid Wi-Fi password (8 to 63 characters).");
            security.Add(new XElement(ns + "sharedKey",
                new XElement(ns + "keyType", rawKey ? "networkKey" : "passPhrase"),
                new XElement(ns + "protected", false),
                new XElement(ns + "keyMaterial", password)));
        }

        return new XElement(ns + "WLANProfile",
            new XElement(ns + "name", "WifiManager-" + Guid.NewGuid().ToString("N")),
            new XElement(ns + "SSIDConfig", new XElement(ns + "SSID", new XElement(ns + "hex", hex))),
            new XElement(ns + "connectionType", "ESS"),
            new XElement(ns + "connectionMode", "manual"),
            new XElement(ns + "MSM", security)).ToString(SaveOptions.DisableFormatting);
    }

    private const uint Acm = 8;
    private const uint ConnectionComplete = 10;
    private const int TemporaryProfile = 1;
    private const int Infrastructure = 1;

    public static async Task ConnectAsync(Guid adapter, string hex, string xml, TimeSpan timeout)
    {
        var completed = new TaskCompletionSource<uint>(TaskCreationOptions.RunContinuationsAsynchronously);

        void OnNotification(ref Notification notice, IntPtr context)
        {
            if (notice.Source != Acm || notice.Code != ConnectionComplete || notice.Adapter != adapter ||
                notice.Data == IntPtr.Zero || notice.Size < Marshal.SizeOf<ConnectionResult>()) return;

            var result = Marshal.PtrToStructure<ConnectionResult>(notice.Data);
            if (result.Mode == TemporaryProfile && result.Length is > 0 and <= 32 &&
                Convert.ToHexString(result.Ssid, 0, result.Length) == hex)
                completed.TrySetResult(result.Reason);
        }

        Callback callback = OnNotification;
        Check(WlanOpenHandle(2, IntPtr.Zero, out _, out var handle));
        try
        {
            Check(WlanRegisterNotification(handle, Acm, false, callback, IntPtr.Zero, IntPtr.Zero, out _));
            var parameters = new Parameters { Mode = TemporaryProfile, Profile = xml, BssType = Infrastructure };
            var id = adapter;
            Check(WlanConnect(handle, ref id, ref parameters, IntPtr.Zero));
            var reason = await completed.Task.WaitAsync(timeout);
            if (reason != 0)
            {
                var description = new StringBuilder(512);
                if (WlanReasonCodeToString(reason, 512, description, IntPtr.Zero) == 0)
                    throw new WifiOperationException(description.ToString().Trim());
                throw new WifiOperationException("Connection failed. Check the password and try again.");
            }
        }
        finally
        {
            WlanCloseHandle(handle, IntPtr.Zero);
            GC.KeepAlive(callback);
        }
    }

    private static void Check(uint error)
    {
        if (error == 5) throw new UnauthorizedAccessException();
        if (error != 0) throw new Win32Exception((int)error);
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct Parameters
    {
        public int Mode;
        public string Profile;
        public IntPtr Ssid, BssidList;
        public int BssType;
        public uint Flags;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Notification
    {
        public uint Source, Code;
        public Guid Adapter;
        public uint Size;
        public IntPtr Data;
    }

    // Fixed prefix of WLAN_CONNECTION_NOTIFICATION_DATA, through wlanReasonCode.
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct ConnectionResult
    {
        public int Mode;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)] public string Profile;
        public int Length;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)] public byte[] Ssid;
        public uint BssType, SecurityEnabled, Reason;
    }

    private delegate void Callback(ref Notification notification, IntPtr context);

    [DllImport("wlanapi.dll")]
    private static extern uint WlanOpenHandle(uint version, IntPtr reserved, out uint negotiated, out IntPtr handle);
    [DllImport("wlanapi.dll")]
    private static extern uint WlanRegisterNotification(IntPtr handle, uint source, bool ignore,
        Callback callback, IntPtr context, IntPtr reserved, out uint previous);
    [DllImport("wlanapi.dll")]
    private static extern uint WlanConnect(IntPtr handle, ref Guid id, ref Parameters parameters, IntPtr reserved);
    [DllImport("wlanapi.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern uint WlanReasonCodeToString(uint reason, uint size, StringBuilder text, IntPtr reserved);
    [DllImport("wlanapi.dll")]
    private static extern uint WlanCloseHandle(IntPtr handle, IntPtr reserved);
}
