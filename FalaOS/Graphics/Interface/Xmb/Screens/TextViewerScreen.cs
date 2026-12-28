using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Input;
using FalaOS.Assets;
using FalaOS.Input;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using TrueDotBin.CosmosUtils.Graphics;

namespace FalaOS.Graphics.Interface.Xmb.Screens
{
    /// <summary>
    /// Displays a text document.
    /// </summary>
    public sealed class TextViewerScreen(string path) : IXmbScreen
    {
        private string _path = path;
        private string _content;
        private int _linePos;
        private string[] _lines;
  
        private void Load(string path)
        {
            try
            {
                _content = File.ReadAllText(path, Encodings.Utf8NoBom);
                _lines = _content.Replace("\r\n", "\n").Split('\n');
            }
            catch (Exception ex)
            {
                XmbDialogManager.Open(ex.Message);
                XmbShell.Exit();
            }
        }

        /// <inheritdoc/>
        public void Open()
        {
            Load(_path);
        }

        /// <inheritdoc/>
        public void Update(InputAction action)
        {
            switch (action)
            {
                case InputAction.Back:
                    XmbShell.Exit();
                    break;

                case InputAction.Down:
                    if (_linePos > _lines.Length - 1)
                        _linePos++;

                    break;

                case InputAction.Up:
                    if (_linePos < 0)
                        _linePos--;

                    break;
            }
        }

        /// <inheritdoc/>
        public void Render()
        {
            const int Padding = 2;
            const int LineGap = 5;
            const int FontSize = 8;

            var font = AssetLoader.Fonts.InterRegular;
            var lineHeight = font.GetLineHeight(FontSize);

            CanvasManager.Clear(Color.White);

            var step = lineHeight + LineGap;
            for (int i = 0; i < _lines.Length; i++)
            {
                var lineY = Padding + (i - _linePos) * step;

                if (lineY + lineHeight < 0 || lineY > CanvasManager.DesignHeight)
                    continue;

                var line = _lines[i];
                CanvasManager.Text(line, Color.Black, Padding, lineY, font, FontSize);
            }

            CanvasManager.TextAligned($"{_path} | Escape - Back | Up/Down - Scroll", Color.FromArgb(120, Color.Black),
                CanvasManager.DesignBounds, HorizontalAlignment.Left, VerticalAlignment.Bottom,
                AssetLoader.Fonts.InterRegular, 8);
        }
    }
}
