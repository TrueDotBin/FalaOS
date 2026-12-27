using Cosmos.Kernel.HAL.Devices.Storage;
using Cosmos.Kernel.System.FileSystem;
using Cosmos.Kernel.System.FileSystem.Ext2;
using Cosmos.Kernel.System.Storage;
using FalaOS.Config;
using System;
using System.Collections.Generic;
using System.Text;
using TrueDotBin.CosmosUtils.FileSystem;
using TrueDotBin.CosmosUtils.Logging;

namespace FalaOS.FileSystem
{
    /// <summary>
    /// Boot-time file system driver setup for FalaOS.
    /// </summary>
    public static class FileSystemSetup
    {
        private static readonly Ext2FileSystemType Ext = new();
        
        /// <summary>
        /// Whether the file system has been initalized successfully.
        /// </summary>
        public static bool Success { get; private set; }

        /// <summary>
        /// Registers the ext2 driver and mounts the first writable partition to <see cref="Mounts.Root"/>.
        /// </summary>
        /// <returns><c>true</c> if the partition was mounted, <c>false</c> otherwise.</returns>
        public static bool Initialize()
        {
            if (!VfsManager.RegisterFileSystem("ext", Ext))
            {
                Logger.Global.Log(LogLevel.Error, "ext2 driver failed to register");
                return false;
            }

            var firstWritable = StorageManager.Devices.FirstOrDefault(d =>
            {
                if (d is IRemovableMedia r && r.IsReadOnly)
                    return false;

                return true;
            });

            if (firstWritable is null)
            {
                Logger.Global.Log(LogLevel.Error, "No writable device found");
                return false;
            }

            if (!Gpt.IsGpt(firstWritable) && !Mbr.IsMbr(firstWritable))
            {
                Logger.Global.Log(LogLevel.Info, "No partition table found, creating a GPT partition table");
                Gpt.Create(firstWritable);
            }

            Partition? partition = null;

            var parts = StorageManager.GetPartitions(firstWritable);

            if (parts.Count == 0)
            {
                Logger.Global.Log(LogLevel.Info, "No partitions found, creating new partition");

                if (!PartitionUtility.CreateFull(firstWritable, MbrSystemId.Linux, Gpt.BasicDataPartitionType, out partition))
                {
                    Logger.Global.Log(LogLevel.Error, "Failed to create partition");
                    return false;
                }

                if (partition is null)
                    return false;

                var formatOpts = new Ext2FormatOptions()
                {
                    VolumeLabel = "FalaOS"
                };

                if (!VfsManager.TryFormat("ext", partition, formatOpts))
                {
                    Logger.Global.Log(LogLevel.Error, "Failed to format root partition");
                    return false;
                }
            }
            else
            {
                partition = parts[0];
            }

            if (partition is null)
            {
                Logger.Global.Log(LogLevel.Error, "Root partition not found");
                return false;
            }

            if (!VfsManager.TryMount("ext", partition, MountFlags.None, Mounts.Root, out var _))
            {
                Logger.Global.Log(LogLevel.Error, $"Failed to mount root partition to {Mounts.Root}");
                return false;
            }

            Success = true;

            // create some default files just because
            try
            {
                BasePaths.EnsureDirectories();

                if (!SystemState.Load(BasePaths.StateFilePath))
                {
                    Logger.Global.Log(LogLevel.Error, "State load failed");
                    return true;
                }

                if (SystemState.HasCreatedDefaultFiles)
                    return true;

                var welcomeFilePath = Path.Combine(Mounts.Root, "welcome.txt");
                var assetNoteFilePath = Path.Combine(BasePaths.AssetsPath, "note.txt");

                if (!File.Exists(welcomeFilePath))
                    File.WriteAllText(welcomeFilePath, $"Welcome to FalaOS {FalaInformation.Version}!\n" +
                        "FalaOS is a PSP-like operating system made in Cosmos.\n" +
                        $"FalaOS is developed by {FalaInformation.Developer}.\n\n" +
                        "Features:\n" +
                        "- XrossMediaBar-like UI\n" +
                        "- ext2 filesystem");

                if (!File.Exists(assetNoteFilePath))
                    File.WriteAllText(assetNoteFilePath, "This folder is where FalaOS stores its assets.\n" +
                        "They can be overwritten by users, and if an asset file is not found, FalaOS loads the built-in asset from embedded resources and writes it to disk.\n\n" +
                        "Unless you want to modify system icons or fonts, you don't need to touch this folder.");

                SystemState.HasCreatedDefaultFiles = true;
                SystemState.Save(BasePaths.StateFilePath);

                return true;
            }
            catch (Exception ex)
            {
                Logger.Global.Log(LogLevel.Error, $"Failed to write default files: {ex.Message}");
                return false;
            }
        }
    }
}
