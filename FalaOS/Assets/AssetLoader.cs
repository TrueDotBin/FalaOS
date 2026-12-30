using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;
using FalaOS.FileSystem;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using TrueDotBin.CosmosUtils.Logging;
using TrueDotBin.CosmosUtils.Resources;

namespace FalaOS.Assets
{
    /// <summary>
    /// Loads all of the assets required by FalaOS.
    /// </summary>
    public static class AssetLoader
    {
        /// <summary>
        /// Each font used in the UI.
        /// </summary>
        public static class Fonts
        {
            /// <summary>
            /// The regular variant of the Inter font.
            /// </summary>
            public static TrueTypeFont InterRegular { get; internal set; }

            /// <summary>
            /// The bold variant of the Inter font.
            /// </summary>
            public static TrueTypeFont InterBold { get; internal set; }

            /// <summary>
            /// The regular variant of the JetBrains Mono font.
            /// </summary>
            public static TrueTypeFont JBMRegular { get; internal set; }
        }

        /// <summary>
        /// Each category/item icon used in the UI.
        /// </summary>
        public static class Icons
        {
            /// <summary>
            /// Icons for a category.
            /// </summary>
            public static class Categories
            {
                /// <summary>
                /// The "Settings" category icon.
                /// </summary>
                public static Png Settings { get; internal set; }

                /// <summary>
                /// The "Photo" category icon.
                /// </summary>
                public static Png Photo { get; internal set; }

                /// <summary>
                /// The "File" category icon, uses the exact same icon as <see cref="Items.File"/>.
                /// </summary>
                public static Png File => Items.File;
            }

            /// <summary>
            /// Icons for an item.
            /// </summary>
            public static class Items
            {
                /// <summary>
                /// The "Settings -> About" item icon.
                /// </summary>
                public static Png Info { get; internal set; }

                /// <summary>
                /// The "Settings -> System Settings" item icon.
                /// </summary>
                public static Png SystemSettings { get; internal set; }

                /// <summary>
                /// The "Settings -> Power Off" item icon.
                /// </summary>
                public static Png PowerOff { get; internal set; }

                /// <summary>
                /// The "Settings -> Restart" item icon.
                /// </summary>
                public static Png Restart { get; internal set; }

                /// <summary>
                /// The "Memory Stick" item icon.
                /// </summary>
                public static Png MemoryStick { get; internal set; }

                /// <summary>
                /// The "File" item icon.
                /// </summary>
                public static Png File { get; internal set; }

                /// <summary>
                /// The "Folder" item icon.
                /// </summary>
                public static Png Folder { get; internal set; }
            }

            /// <summary>
            /// The left arrow icon.
            /// </summary>
            public static Png LeftArrow { get; internal set; }

            /// <summary>
            /// The right arrow icon.
            /// </summary>
            public static Png RightArrow { get; internal set; }
        }

        /// <summary>
        /// Sounds used by the interface.
        /// </summary>
        public static class Audio
        {
            /// <summary>
            /// The sound that plays when the user makes a selection.
            /// </summary>
            public static byte[] Select { get; internal set; }

            /// <summary>
            /// The sound that plays when the system starts up.
            /// </summary>
            public static byte[] Startup { get; internal set; }
        }

        private static bool TryLoadResource(string basePath, string path, string embeddedPath, Assembly assembly, out byte[] bytes)
        {
            try
            {
                var fullPath = Path.Combine(basePath, path);

                if (!File.Exists(fullPath))
                {
                    var loadResult = EmbeddedResourceLoader.TryLoadResource(embeddedPath, assembly, out bytes);

                    if (loadResult && FileSystemSetup.Success)
                    {
                        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
                        File.WriteAllBytes(fullPath, bytes);
                    }

                    return loadResult;
                }

                if (FileSystemSetup.Success)
                {
                    bytes = File.ReadAllBytes(fullPath);
                    return true;
                }

                bytes = [];
                return false;
            }
            catch
            {
                bytes = [];
                return false;
            }
        }

        /// <summary>
        /// Loads all of the assets.
        /// </summary>
        public static bool Load()
        {
            var asm = typeof(AssetLoader).Assembly;

            if (!TryLoadResource(BasePaths.FontsPath, "inter-regular.ttf", "FalaOS.Resources.Fonts.InterRegular.ttf",
                asm, out var interRegBytes))
            {
                Logger.Global.Log(LogLevel.Error, "Failed to load Inter Regular font");
                return false;
            }


            if (!TryLoadResource(BasePaths.FontsPath, "jetbrainsmono-regular.ttf", "FalaOS.Resources.Fonts.JBMRegular.ttf",
                asm, out var jbmRegBytes))
            {
                Logger.Global.Log(LogLevel.Error, "Failed to load JetBrains Mono Regular font");
                return false;
            }

            if (!TryLoadResource(BasePaths.FontsPath, "inter-bold.ttf", "FalaOS.Resources.Fonts.InterBold.ttf",
                asm, out var interBoldBytes))
            {
                Logger.Global.Log(LogLevel.Error, "Failed to load Inter Bold font");
                return false;
            }

            if (!TryLoadResource(BasePaths.CategoryIconsPath, "settings.png", "FalaOS.Resources.Icons.Categories.Settings.png",
                asm, out var settingsBytes))
            {
                Logger.Global.Log(LogLevel.Error, "Failed to load settings icon");
                return false;
            }

            if (!TryLoadResource(BasePaths.IconsPath, "arrow-left.png", "FalaOS.Resources.Icons.LeftArrow.png",
                asm, out var leftArrowBytes))
            {
                Logger.Global.Log(LogLevel.Error, "Failed to load left arrow icon");
                return false;
            }

            if (!TryLoadResource(BasePaths.IconsPath, "arrow-right.png", "FalaOS.Resources.Icons.RightArrow.png",
                asm, out var rightArrowBytes))
            {
                Logger.Global.Log(LogLevel.Error, "Failed to load right arrow icon");
                return false;
            }

            if (!TryLoadResource(BasePaths.ItemIconsPath, "info.png", "FalaOS.Resources.Icons.Items.Info.png",
                asm, out var infoBytes))
            {
                Logger.Global.Log(LogLevel.Error, "Failed to load information icon");
                return false;
            }

            if (!TryLoadResource(BasePaths.ItemIconsPath, "power-off.png", "FalaOS.Resources.Icons.Items.PowerOff.png",
                asm, out var powerOffBytes))
            {
                Logger.Global.Log(LogLevel.Error, "Failed to load power off icon");
                return false;
            }

            if (!TryLoadResource(BasePaths.ItemIconsPath, "restart.png", "FalaOS.Resources.Icons.Items.Restart.png",
                asm, out var restartBytes))
            {
                Logger.Global.Log(LogLevel.Error, "Failed to load restart icon");
                return false;
            }

            if (!TryLoadResource(BasePaths.ItemIconsPath, "system-settings.png", "FalaOS.Resources.Icons.Items.SysSettings.png",
                asm, out var sysSettingsBytes))
            {
                Logger.Global.Log(LogLevel.Error, "Failed to load System Settings icon");
                return false;
            }

            if (!TryLoadResource(BasePaths.ItemIconsPath, "memory-stick.png", "FalaOS.Resources.Icons.Items.MemoryStick.png",
                asm, out var memStickBytes))
            {
                Logger.Global.Log(LogLevel.Error, "Failed to load Memory Stick icon");
                return false;
            }

            if (!TryLoadResource(BasePaths.ItemIconsPath, "file.png", "FalaOS.Resources.Icons.Items.File.png",
                asm, out var fileBytes))
            {
                Logger.Global.Log(LogLevel.Error, "Failed to load file icon");
                return false;
            }

            if (!TryLoadResource(BasePaths.ItemIconsPath, "folder.png", "FalaOS.Resources.Icons.Items.Folder.png",
                asm, out var folderBytes))
            {
                Logger.Global.Log(LogLevel.Error, "Failed to load folder icon");
                return false;
            }

            if (!TryLoadResource(BasePaths.CategoryIconsPath, "photo.png", "FalaOS.Resources.Icons.Categories.Photo.png",
                asm, out var photoBytes))
            {
                Logger.Global.Log(LogLevel.Error, "Failed to load photo category icon");
                return false;
            }

            if (!TryLoadResource(BasePaths.AudioPath, "select.wav", "FalaOS.Resources.Audio.Select.wav",
                asm, out var selectBytes))
            {
                Logger.Global.Log(LogLevel.Error, "Failed to load selection sound");
                return false;
            }

            if (!TryLoadResource(BasePaths.AudioPath, "startup.wav", "FalaOS.Resources.Audio.Startup.wav",
                asm, out var startBytes))
            {
                Logger.Global.Log(LogLevel.Error, "Failed to load startup sound");
                return false;
            }

            Fonts.InterRegular = new(interRegBytes);
            Fonts.InterBold = new(interBoldBytes);
            Fonts.JBMRegular = new(jbmRegBytes);

            Icons.Categories.Settings = new(settingsBytes);
            Icons.Categories.Photo = new(photoBytes);

            Icons.LeftArrow = new(leftArrowBytes);
            Icons.RightArrow = new(rightArrowBytes);

            Icons.Items.Info = new(infoBytes);
            Icons.Items.SystemSettings = new(sysSettingsBytes);
            Icons.Items.PowerOff = new(powerOffBytes);
            Icons.Items.Restart = new(restartBytes);
            Icons.Items.MemoryStick = new(memStickBytes);
            Icons.Items.File = new(fileBytes);
            Icons.Items.Folder = new(folderBytes);

            Audio.Select = selectBytes;
            Audio.Startup = startBytes;

            return true;
        }
    }
}
