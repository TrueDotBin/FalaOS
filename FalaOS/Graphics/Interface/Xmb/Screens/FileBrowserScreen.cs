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

        private string _path;
        private string[] _filters;

        public FileBrowserScreen(Image? icon, string path, Action<string>? onFile, params string[] filters) :
            base(icon, GenerateOptionsFromDirEntry(icon, path, onFile, filters))
        {
            OnFile = onFile;
            _path = path;
            _filters = filters;
        }
        
        private static void DeleteEntry(Image? icon, FileSystemInfo info, Action<string>? onFile, string path, string[] filters)
        {
            var yesButton = new XmbDialogButton("Yes", () =>
            {
                try
                {
                    info.Delete();
                    XmbDialogManager.Open($"Successfully deleted '{info.Name}'");

                    XmbShell.SwitchTo(new FileBrowserScreen(icon, path, onFile, filters));
                }
                catch (Exception ex)
                {
                    XmbDialogManager.Open($"Failed to delete: {ex.Message}");
                }
            });

            XmbDialogManager.Open
            (
                $"Are you sure you want to delete '{info.Name}'?",
                XmbDialogButton.No,
                yesButton
            );
        }

        private static List<Option> GenerateOptionsFromDirEntry(Image? icon, string path, Action<string>? onFile, string[] filters)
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
                    var deleteButton = new XmbDialogButton("Delete", () => DeleteEntry(icon, info, onFile, path, filters));

                    XmbDialogManager.Open
                    (
                        $"Directory Name: {info.Name}\n" +
                        $"Last Modified: {info.LastWriteTime:dd/MM/yy HH:mm:ss}",
                        XmbDialogButton.Ok,
                        deleteButton
                    );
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
                    var deleteButton = new XmbDialogButton("Delete", () => DeleteEntry(icon, info, onFile, path, filters));

                    XmbDialogManager.Open
                    (
                        $"File Name: {info.Name}\n" +
                        $"Size: {info.Length} bytes\n" +
                        $"Last Modified: {info.LastWriteTime:dd/MM/yy HH:mm:ss}",
                        XmbDialogButton.Ok,
                        deleteButton
                    );
                });

                options.Add(opt);
            }

            return options;
        }
    }
}
