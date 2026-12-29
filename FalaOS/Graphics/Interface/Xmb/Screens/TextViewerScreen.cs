using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;
using Cosmos.Kernel.System.Input;
using FalaOS.Assets;
using FalaOS.Input;
using FalaOS.Utils;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using TrueDotBin.CosmosUtils.Graphics;
using static System.Net.Mime.MediaTypeNames;

namespace FalaOS.Graphics.Interface.Xmb.Screens
{
    /// <summary>
    /// Displays a text document.
    /// </summary>
    public sealed class TextViewerScreen(string path) : IXmbScreen
    {
        private string _path = path;
        private int _linePos;
        private string[]? _lines;

        private TrueTypeFont _font;
        private int _lineHeight;

        private const int FontSize = 8;

        private void Load(string path)
        {
            try
            {
                var content = File.ReadAllText(path, Encodings.Utf8NoBom);
                _lines = CommonUtils.GetLines(content);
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

            _font = AssetLoader.Fonts.JBMRegular;
            _lineHeight = _font.GetLineHeight(FontSize);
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
                    if (_linePos < _lines?.Length - 1)
                        _linePos++;

                    break;

                case InputAction.Up:
                    if (_linePos > 0)
                        _linePos--;

                    break;
            }
        }

        /// <inheritdoc/>
        public void Render()
        {
            if (_lines is null)
                return;

            const int Padding = 2;
            const int LineGap = 5;

            CanvasManager.Clear(Color.White);

            var step = _lineHeight + LineGap;
            for (int i = 0; i < _lines.Length; i++)
            {
                var lineY = Padding + (i - _linePos) * step;

                if (lineY + _lineHeight < 0 || lineY > CanvasManager.DesignHeight)
                    continue;

                var line = _lines[i];
                CanvasManager.Text(line, Color.Black, Padding, lineY, _font, FontSize);
            }

            CanvasManager.TextAligned($"{_path} | Escape - Back | Up/Down - Scroll", Color.FromArgb(120, Color.Black),
                CanvasManager.DesignBounds, HorizontalAlignment.Left, VerticalAlignment.Bottom,
                AssetLoader.Fonts.InterRegular, 8);
        }
    }
}
