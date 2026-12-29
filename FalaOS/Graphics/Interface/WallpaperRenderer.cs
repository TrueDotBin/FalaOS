using Cosmos.Kernel.System.Graphics;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace FalaOS.Graphics.Interface
{
    /// <summary>
    /// Renders the wallpaper: Wave (uses <see cref="WaveRenderer"/>) or Photo.
    /// </summary>
    public static class WallpaperRenderer
    {
        private static string? _path;
        private static Image? _image;

        /// <summary>
        /// The file path of the wallpaper.
        /// </summary>
        public static string? WallpaperPath
        {
            get => _path;
            set
            {
                if (string.IsNullOrEmpty(value) || !File.Exists(value))
                    return;

                _path = value;

                var ext = Path.GetExtension(_path);

                if (ext.Equals(".png", StringComparison.OrdinalIgnoreCase))
                    _image = new Png(_path);
                else if (ext.Equals(".bmp", StringComparison.OrdinalIgnoreCase))
                    _image = new Bitmap(_path);
            }
        }

        /// <summary>
        /// Which wallpaper type should be used.
        /// </summary>
        public static WallpaperMode Mode { get; set; } = WallpaperMode.Wave;

        /// <summary>
        /// Updates the wallpaper.
        /// </summary>
        public static void Update()
        {
            if (Mode == WallpaperMode.Wave)
                WaveRenderer.Update();
        }

        /// <summary>
        /// Renders the wallpaper.
        /// </summary>
        public static void Render()
        {
            switch (Mode)
            {
                case WallpaperMode.Wave:
                    WaveRenderer.Render();
                    break;

                case WallpaperMode.Photo:
                    if (_image is null)
                        return;

                    CanvasManager.Image(_image, 0, 0, CanvasManager.DesignWidth, CanvasManager.DesignHeight);
                    break;

                case WallpaperMode.None:
                    CanvasManager.Clear(Color.Black);
                    break;
            }
        }
    }
}
