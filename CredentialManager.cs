using System;
using System.Runtime.InteropServices;
using System.Text;

namespace MorrisvilleIT
{
    /// <summary>
    /// Stores and retrieves credentials using the Windows Credential Manager (advapi32).
    /// Credentials are encrypted by the OS, scoped to the current user and machine.
    /// </summary>
    internal static class CredentialManager
    {
        private const uint CRED_TYPE_GENERIC = 1;
        private const uint CRED_PERSIST_LOCAL_MACHINE = 2;
        private const string TARGET = "MorrisvilleIT";

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct CREDENTIAL
        {
            public uint Flags;
            public uint Type;
            public string TargetName;
            public string Comment;
            public System.Runtime.InteropServices.ComTypes.FILETIME LastWritten;
            public uint CredentialBlobSize;
            public IntPtr CredentialBlob;
            public uint Persist;
            public uint AttributeCount;
            public IntPtr Attributes;
            public string TargetAlias;
            public string UserName;
        }

        [DllImport("advapi32.dll", EntryPoint = "CredReadW", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool CredRead(string target, uint type, uint flags, out IntPtr credential);

        [DllImport("advapi32.dll", EntryPoint = "CredWriteW", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool CredWrite([In] ref CREDENTIAL credential, uint flags);

        [DllImport("advapi32.dll", EntryPoint = "CredDeleteW", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool CredDelete(string target, uint type, uint flags);

        [DllImport("advapi32.dll", EntryPoint = "CredFree", SetLastError = true)]
        private static extern void CredFree(IntPtr buffer);

        /// <summary>Saves credentials to the Windows Credential Manager.</summary>
        public static void Save(string username, string password)
        {
            byte[] blob = Encoding.Unicode.GetBytes(password);
            var cred = new CREDENTIAL
            {
                Type = CRED_TYPE_GENERIC,
                TargetName = TARGET,
                UserName = username,
                CredentialBlobSize = (uint)blob.Length,
                CredentialBlob = Marshal.AllocHGlobal(blob.Length),
                Persist = CRED_PERSIST_LOCAL_MACHINE
            };
            Marshal.Copy(blob, 0, cred.CredentialBlob, blob.Length);
            try
            {
                CredWrite(ref cred, 0);
            }
            finally
            {
                Marshal.FreeHGlobal(cred.CredentialBlob);
            }
        }

        /// <summary>
        /// Loads credentials from the Windows Credential Manager.
        /// Returns (null, null) if no stored credential exists.
        /// </summary>
        public static (string Username, string Password) Load()
        {
            if (!CredRead(TARGET, CRED_TYPE_GENERIC, 0, out IntPtr ptr))
                return (null, null);
            try
            {
                var cred = Marshal.PtrToStructure<CREDENTIAL>(ptr);
                byte[] blob = new byte[cred.CredentialBlobSize];
                Marshal.Copy(cred.CredentialBlob, blob, 0, blob.Length);
                return (cred.UserName, Encoding.Unicode.GetString(blob));
            }
            finally
            {
                CredFree(ptr);
            }
        }

        /// <summary>Removes stored credentials from the Windows Credential Manager.</summary>
        public static void Delete()
        {
            CredDelete(TARGET, CRED_TYPE_GENERIC, 0);
        }
    }
}
