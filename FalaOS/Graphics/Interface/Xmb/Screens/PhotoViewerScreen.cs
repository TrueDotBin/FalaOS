using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Input;
using FalaOS.Input;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace FalaOS.Graphics.Interface.Xmb.Screens
{
    /// <summary>
    /// Displays an image.
    /// </summary>
    public sealed class PhotoViewerScreen(string path) : IXmbScreen
    {
        private string _path = path;
        private Image? _image;
  
        private static Image? Load(string path)
        {
            try
            {
                var ext = Path.GetExtension(path);

                if (ext.Equals(".bmp", StringComparison.OrdinalIgnoreCase))
                    return new Bitmap(path);

                if (ext.Equals(".png", StringComparison.OrdinalIgnoreCase))
                    return new Png(path);

                XmbDialogManager.Open("The data is unsupported.");
                XmbShell.Exit();

                return null;
            }
            catch (Exception ex)
            {
                XmbDialogManager.Open(ex.Message);
                XmbShell.Exit();

                return null;
            }
        }

        /// <inheritdoc/>
        public void Open()
        {
            _image = Load(_path);
        }

        /// <inheritdoc/>
        public void Update(InputAction action)
        {
            switch (action)
            {
                case InputAction.Back:
                    XmbShell.Exit();
                    break;
            }
        }

        /// <inheritdoc/>
        public void Render()
        {
            if (_image is null)
                return;

            CanvasManager.Clear(Color.Black);

            var imgW = _image.Width;
            var imgH = _image.Height;
            var scale = Math.Min(
                CanvasManager.DesignWidth / (float)imgW,
                CanvasManager.DesignHeight / (float)imgH);

            var drawW = (int)(imgW * scale);
            var drawH = (int)(imgH * scale);
            var drawX = (CanvasManager.DesignWidth - drawW) / 2;
            var drawY = (CanvasManager.DesignHeight - drawH) / 2;

            CanvasManager.Image(_image, drawX, drawY, drawW, drawH);
        }
    }
}
