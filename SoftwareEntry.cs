using System;

namespace MorrisvilleIT
{
    internal enum InstallType
    {
        /// <summary>A .exe on a network share — launched directly, installer manages its own UI.</summary>
        NetworkExe,
        /// <summary>A Chocolatey command starting with "choco ".</summary>
        Chocolatey,
        /// <summary>A winget command starting with "winget ".</summary>
        Winget
    }

    /// <summary>
    /// Represents a single entry in the software catalog.
    /// The install type is inferred from the command string.
    /// </summary>
    internal class SoftwareEntry
    {
        public string Name    { get; }
        public string Command { get; }
        public InstallType Type { get; }

        public SoftwareEntry(string name, string command)
        {
            Name    = name;
            Command = command;
            Type    = InferType(command);
        }

        private static InstallType InferType(string command)
        {
            string trimmed = command.TrimStart();
            if (trimmed.StartsWith("choco ", StringComparison.OrdinalIgnoreCase))
                return InstallType.Chocolatey;
            if (trimmed.StartsWith("winget ", StringComparison.OrdinalIgnoreCase))
                return InstallType.Winget;
            return InstallType.NetworkExe;
        }
    }
}
