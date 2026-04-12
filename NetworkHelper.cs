using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace MorrisvilleIT
{
    /// <summary>
    /// Maps and unmaps network drives using WNetAddConnection2 (mpr.dll).
    /// Keeps credentials out of command-line arguments and process lists.
    /// </summary>
    internal static class NetworkHelper
    {
        private const uint RESOURCETYPE_DISK = 0x1;
        private const uint CONNECT_UPDATE_PROFILE = 0x1; // makes mapping persistent

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct NETRESOURCE
        {
            public uint dwScope;
            public uint dwType;
            public uint dwDisplayType;
            public uint dwUsage;
            public string lpLocalName;
            public string lpRemoteName;
            public string lpComment;
            public string lpProvider;
        }

        [DllImport("mpr.dll", CharSet = CharSet.Unicode)]
        private static extern uint WNetAddConnection2(
            ref NETRESOURCE netResource,
            string password,
            string username,
            uint flags);

        [DllImport("mpr.dll", CharSet = CharSet.Unicode)]
        private static extern uint WNetCancelConnection2(
            string name,
            uint flags,
            bool force);

        /// <summary>
        /// Maps a UNC path to a drive letter. Returns the Win32 error code (0 = success).
        /// </summary>
        public static Task<uint> MapDriveAsync(string driveLetter, string uncPath, string domain, string username, string password)
        {
            return Task.Run(() =>
            {
                var resource = new NETRESOURCE
                {
                    dwType = RESOURCETYPE_DISK,
                    lpLocalName = driveLetter + ":",
                    lpRemoteName = uncPath
                };
                return WNetAddConnection2(ref resource, password, domain + "\\" + username, CONNECT_UPDATE_PROFILE);
            });
        }

        /// <summary>
        /// Connects to a UNC path without assigning a drive letter (e.g. print/software shares).
        /// Returns the Win32 error code (0 = success).
        /// </summary>
        public static Task<uint> ConnectShareAsync(string uncPath, string domain, string username, string password)
        {
            return Task.Run(() =>
            {
                var resource = new NETRESOURCE
                {
                    dwType = RESOURCETYPE_DISK,
                    lpRemoteName = uncPath
                };
                return WNetAddConnection2(ref resource, password, domain + "\\" + username, 0);
            });
        }

        /// <summary>
        /// Unmaps a drive letter. Returns the Win32 error code (0 = success).
        /// </summary>
        public static Task<uint> UnmapDriveAsync(string driveLetter)
        {
            return Task.Run(() => WNetCancelConnection2(driveLetter + ":", CONNECT_UPDATE_PROFILE, true));
        }
    }
}
