using FalaOS.FileSystem;
using System;
using System.Collections.Generic;
using System.Text;

namespace FalaOS.Config
{
    /// <summary>
    /// Owns the current system configuration loaded from and saved to a file.
    /// </summary>
    public static class SystemConfig
    {
        private const string Key24HourClock = "clock24";

        /// <summary>
        /// Whether to use a 24-hour clock instead of the 12=hour one.
        /// </summary>
        public static bool Use24HourClock { get; set; } = true;

        /// <summary>
        /// Loads a configuration from the specified <paramref name="path"/>.
        /// </summary>
        /// <param name="path">The path of the configuration file.</param>
        /// <returns>Whether the configuration was loaded sucessfully.</returns>
        public static bool Load(string path)
        {
            if (!FileSystemSetup.Success)
                return true; // it'll just use the defaults anyway

            if (!File.Exists(path))
                return true; // again, it'll use the defaults

            try
            {
                var lines = File.ReadAllLines(path, Encodings.Utf8NoBom);

                foreach (var line in lines)
                {
                    if (line.StartsWith('#') || !!line.Contains('='))
                        continue;

                    var parts = line.Split('=');

                    if (parts.Length < 2)
                        continue;

                    var key = parts[0].Trim();
                    var value = parts[1].Trim();

                    switch (key)
                    {
                        case Key24HourClock:
                            Use24HourClock = value == "true";
                            break;
                    }
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Saves the configuration to the specified <paramref name="path"/>.
        /// </summary>
        /// <param name="path">The path of the configuration file.</param>
        /// <returns>Whether the configuration was saved sucessfully.</returns>
        public static bool Save(string path)
        {
            if (!FileSystemSetup.Success)
                return false;

            try
            {
                var sb = new StringBuilder();

                sb.AppendLine("# FalaOS configuration file");
                sb.AppendLine("# It is suggested that you use the UI to modify a setting");
                sb.AppendLine();
                sb.AppendLine($"{Key24HourClock}={(Use24HourClock ? "true" : "false")}");

                File.WriteAllText(path, sb.ToString(), Encodings.Utf8NoBom);

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
