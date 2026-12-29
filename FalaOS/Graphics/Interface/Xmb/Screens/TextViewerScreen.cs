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
        private int _horizontalOffset;
        private int _maxHorizontalOffset;
        private int _horizontalScrollStep;
        private string[]? _lines;

        private TrueTypeFont _font;
        private int _lineHeight;

        private const int Padding = 2;
        private const int FontSize = 8;

        private int MeasureTextWidth(string text)
        {
            var pixelWidth = _font.MeasureString(text, CanvasManager.S(FontSize));
            return (int)Math.Ceiling(pixelWidth / CanvasManager.ScaleX);
        }

        private void Load(string path)
        {
            try
            {
                _lines = File.ReadAllLines(path, Encodings.Utf8NoBom);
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
            _horizontalOffset = 0;
            _horizontalScrollStep = Math.Max(1, MeasureTextWidth("M"));

            if (_lines is not null)
            {
                var widestLine = 0;
                foreach (var line in _lines)
                    widestLine = Math.Max(widestLine, MeasureTextWidth(line));

                _maxHorizontalOffset = Math.Max(0, widestLine - (CanvasManager.DesignWidth - Padding * 2));
            }
        }

        /// <inheritdoc/>
        public void Update(InputAction action)
        {
            switch (action)
            {
                case InputAction.Back:
                    XmbShell.Exit();
                    break;

                case InputAction.Left:
                    _horizontalOffset = Math.Max(0, _horizontalOffset - _horizontalScrollStep);
                    break;

                case InputAction.Right:
                    _horizontalOffset = Math.Min(_maxHorizontalOffset, _horizontalOffset + _horizontalScrollStep);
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

            const int LineGap = 5;

            CanvasManager.Clear(Color.White);

            var step = _lineHeight + LineGap;
            for (int i = 0; i < _lines.Length; i++)
            {
                var lineY = Padding + (i - _linePos) * step;

                if (lineY + _lineHeight < 0 || lineY > CanvasManager.DesignHeight)
                    continue;

                var line = _lines[i];
                CanvasManager.Text(line, Color.Black, Padding - _horizontalOffset, lineY, _font, FontSize);
            }

            CanvasManager.TextAligned($"{_path} | Escape - Back | Up/Down - Scroll | Left/Right - Pan", Color.FromArgb(120, Color.Black),
                CanvasManager.DesignBounds, HorizontalAlignment.Left, VerticalAlignment.Bottom,
                AssetLoader.Fonts.InterRegular, 8);
        }
    }
}
