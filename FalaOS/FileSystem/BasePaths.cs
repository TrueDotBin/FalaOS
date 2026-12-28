using System;
using System.Collections.Generic;
using System.Text;

namespace FalaOS.FileSystem
{
    /// <summary>
    /// Paths used by FalaOS when loading certain data.
    /// </summary>
    public static class BasePaths
    {
        /// <summary>
        /// The directory where FalaOS stores its assets.
        /// </summary>
        public static readonly string AssetsPath =
            Path.Combine(Mounts.Root, "assets");

        /// <summary>
        /// The directory where FalaOS stores its icons.
        /// </summary>
        public static readonly string IconsPath =
            Path.Combine(AssetsPath, "icons");

        /// <summary>
        /// The directory where FalaOS stores its category icons.
        /// </summary>
        public static readonly string CategoryIconsPath =
            Path.Combine(IconsPath, "categories");

        /// <summary>
        /// The directory where FalaOS stores its category item icons.
        /// </summary>
        public static readonly string ItemIconsPath =
            Path.Combine(IconsPath, "items");

        /// <summary>
        /// The directory where FalaOS stores its system fonts.
        /// </summary>
        public static readonly string FontsPath =
            Path.Combine(AssetsPath, "fonts");

        /// <summary>
        /// The directory where FalaOS stores its audio.
        /// </summary>
        public static readonly string AudioPath =
            Path.Combine(AssetsPath, "audio");

        /// <summary>
        /// The directory where FalaOS stores its configuration.
        /// </summary>
        public static readonly string EtcPath =
            Path.Combine(Mounts.Root, "etc");

        /// <summary>
        /// The directory where FalaOS stores user files.
        /// </summary>
        public static readonly string UserPath =
            Path.Combine(Mounts.Root, "user");

        /// <summary>
        /// The directory where FalaOS stores the user's photos.
        /// </summary>
        public static readonly string PhotosPath =
            Path.Combine(UserPath, "photos");

        /// <summary>
        /// The directory where FalaOS stores the user's documents.
        /// </summary>
        public static readonly string DocumentsPath =
            Path.Combine(UserPath, "documents");

        /// <summary>
        /// The file where FalaOS stores its user configuration.
        /// </summary>
        public static readonly string ConfigFilePath =
            Path.Combine(EtcPath, "config.cfg");


        /// <summary>
        /// The file where FalaOS stores its system state.
        /// </summary>
        public static readonly string StateFilePath =
            Path.Combine(EtcPath, ".state");

        /// <summary>
        /// Ensures that all the directories exist.
        /// </summary>
        public static void EnsureDirectories()
        {
            if (!FileSystemSetup.Success)
                return;

            Directory.CreateDirectory(AssetsPath);
            Directory.CreateDirectory(IconsPath);
            Directory.CreateDirectory(CategoryIconsPath);
            Directory.CreateDirectory(FontsPath);
            Directory.CreateDirectory(ItemIconsPath);
            Directory.CreateDirectory(EtcPath);
            Directory.CreateDirectory(UserPath);
            Directory.CreateDirectory(PhotosPath);
            Directory.CreateDirectory(AudioPath);
            Directory.CreateDirectory(DocumentsPath);
        }
    }
}
