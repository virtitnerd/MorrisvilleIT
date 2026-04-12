using System;
using System.Collections.Generic;
using System.IO;

namespace MorrisvilleIT
{
    /// <summary>
    /// Loads the software catalog from a CSV file.
    ///
    /// CSV format (header row required):
    ///   Name,Command
    ///
    /// Command examples:
    ///   \\software\ClientSW$\Adobe\setup.exe   → NetworkExe (launched directly)
    ///   choco install vlc -y                   → Chocolatey
    ///   winget install --id XYZ                → Winget
    ///
    /// Source priority:
    ///   1. \\software\software.csv  (IT-managed network share)
    ///   2. software.csv next to the .exe       (local fallback / offline testing)
    /// </summary>
    internal static class SoftwareCatalog
    {
        private const string NetworkCsvPath = @"\\software\software.csv";

        public static List<SoftwareEntry> Load()
        {
            string[] candidates =
            {
                NetworkCsvPath,
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "software.csv")
            };

            foreach (string path in candidates)
            {
                try
                {
                    if (!File.Exists(path)) continue;
                    var entries = ParseCsv(path);
                    Logger.Info($"SoftwareCatalog: loaded {entries.Count} entries from '{path}'");
                    return entries;
                }
                catch (Exception ex)
                {
                    Logger.Warn($"SoftwareCatalog: could not read '{path}': {ex.Message}");
                }
            }

            Logger.Warn("SoftwareCatalog: no catalog found — software install unavailable.");
            return new List<SoftwareEntry>();
        }

        private static List<SoftwareEntry> ParseCsv(string path)
        {
            var entries = new List<SoftwareEntry>();
            string[] lines = File.ReadAllLines(path);

            // Row 0 is the header — skip it
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrEmpty(line)) continue;

                // Split on the first comma only; the command column may contain commas
                int comma = line.IndexOf(',');
                if (comma <= 0) continue;

                string name    = line.Substring(0, comma).Trim();
                string command = line.Substring(comma + 1).Trim();

                if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(command))
                    entries.Add(new SoftwareEntry(name, command));
            }

            return entries;
        }
    }
}
