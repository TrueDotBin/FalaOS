using FalaOS.FileSystem;
using FalaOS.Graphics.Interface;
using FalaOS.Graphics.Interface.Theming;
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
        private const string KeyWallpaperPath = "wallpaper";
        private const string KeyWallpaperMode = "wallpaperMode";
        private const string KeyTheme = "theme";

        /// <summary>
        /// Whether to use a 24-hour clock instead of the 12-hour one.
        /// </summary>
        public static bool Use24HourClock { get; set; } = true;

        /// <summary>
        /// Loads a configuration from the specified <paramref name="path"/>.
        /// </summary>
        /// <param name="path">The path of the configuration file.</param>
        /// <returns>Whether the configuration was loaded successfully.</returns>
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
                    if (line.StartsWith('#'))
                        continue;

                    var eq = line.IndexOf('=');
                    if (eq <= 0)
                        continue;

                    var key = line[..eq].Trim();
                    var value = line[(eq + 1)..].Trim();

                    switch (key)
                    {
                        case Key24HourClock:
                            Use24HourClock = value == "true";
                            break;

                        case KeyWallpaperPath:
                            WallpaperRenderer.WallpaperPath = value;
                            break;

                        case KeyWallpaperMode:
                            if (Enum.TryParse<WallpaperMode>(value, true, out var mode))
                                WallpaperRenderer.Mode = mode;

                            break;

                        case KeyTheme:
                            if (!int.TryParse(value, out var themeIndex))
                                return false;

                            if (themeIndex >= ThemeManager.Themes.Count || themeIndex < 0)
                                return false;

                            var theme = ThemeManager.Themes[themeIndex];
                            ThemeManager.Current = theme;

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
        /// <returns>Whether the configuration was saved successfully.</returns>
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
                sb.AppendLine($"{KeyWallpaperPath}={WallpaperRenderer.WallpaperPath}");
                sb.AppendLine($"{KeyWallpaperMode}={Enum.GetName(WallpaperRenderer.Mode)}");

                var themeIndex = ThemeManager.Themes.IndexOf(ThemeManager.Current);
                sb.AppendLine($"{KeyTheme}={themeIndex}");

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
