using Cosmos.Kernel.System.Graphics;
using FalaOS.Assets;
using System;
using System.Collections.Generic;
using System.Text;

namespace FalaOS.Graphics.Interface.Xmb.Screens
{
    /// <summary>
    /// A file browser screen that displays files, and optionally directories.
    /// </summary>
    public sealed class FileBrowserScreen : XmbSubmenuScreen
    {
        /// <summary>
        /// Called when the user selects a file.
        /// </summary>
        public Action<string>? OnFile { get; }

        public FileBrowserScreen(Image? icon, string path, Action<string>? onFile, params string[] filters) :
            base(icon, GenerateOptionsFromDirEntry(path, onFile, filters))
        {
            OnFile = onFile;
        }

        private static List<Option> GenerateOptionsFromDirEntry(string path, Action<string>? onFile, string[] filters)
        {
            var options = new List<Option>();

            var dirs = Directory.GetDirectories(path);

            var files = Directory.GetFiles(path)
                .Where(f => filters.Length == 0 || filters.Contains(Path.GetExtension(f), StringComparer.OrdinalIgnoreCase))
                .ToList();

            var parent = Directory.GetParent(path);

            if (parent is not null)
            {
                var backOpt = new Option("..", null, () =>
                {
                    XmbShell.SwitchTo(new FileBrowserScreen(AssetLoader.Icons.Items.Folder, parent.FullName, onFile, filters));
                }, icon: AssetLoader.Icons.Items.Folder);

                options.Add(backOpt);
            }

            foreach (var dir in dirs)
            {
                var info = new DirectoryInfo(dir);
                var opt = new Option(info.Name, info.CreationTime.ToString("dd/MM/yy"), () =>
                {
                    XmbShell.SwitchTo(new FileBrowserScreen(AssetLoader.Icons.Items.Folder, info.FullName, onFile, filters));
                }, icon: AssetLoader.Icons.Items.Folder, onMenu: () =>
                {
                    XmbDialogManager.Open($"Directory Name: {info.Name}\nLast Modified: {info.LastWriteTime:dd/MM/yy HH:mm:ss}");
                });

                options.Add(opt);
            }

            foreach (var file in files)
            {
                var info = new FileInfo(file);
                var opt = new Option(info.Name, info.CreationTime.ToString("dd/MM/yy"), () =>
                {
                    if (onFile is not null)
                        onFile(info.FullName);
                    else
                        XmbDialogManager.Open($"No handler found for {info.Name}");
                }, icon: AssetLoader.Icons.Items.File, onMenu: () =>
                {
                    XmbDialogManager.Open($"File Name: {info.Name}\nSize: {info.Length} bytes\nLast Modified: {info.LastWriteTime:dd/MM/yy HH:mm:ss}");
                });

                options.Add(opt);
            }

            return options;
        }
    }
}
