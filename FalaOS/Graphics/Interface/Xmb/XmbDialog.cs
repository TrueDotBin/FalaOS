using Cosmos.Kernel.System.Input;
using FalaOS.Assets;
using FalaOS.Graphics.Interface.Theming;
using FalaOS.Input;
using FalaOS.Utils;
using System;
using System.Collections.Generic;
using System.Drawing;
using TrueDotBin.CosmosUtils.Graphics;

namespace FalaOS.Graphics.Interface.Xmb
{
    /// <summary>
    /// An XMB-style dialog.
    /// </summary>
    public sealed class XmbDialog(string content)
    {
        /// <summary>
        /// The content of this dialog.
        /// </summary>
        public string Content { get; } = content;

        /// <summary>
        /// Whether the dialog is closing.
        /// </summary>
        public bool IsClosing { get; private set; }

        private readonly List<XmbDialogButton> _buttons = [];
        private int _buttonIndex;

        private bool _isOpen = true;

        /// <summary>
        /// Adds a button to this dialog.
        /// </summary>
        /// <returns>Itself, so multiple calls can be chained.</returns>
        public XmbDialog AddButton(string label, Action? onConfirm)
        {
            _buttons.Add(new(label, onConfirm));
            return this;
        }

        /// <summary>
        /// Updates this dialog.
        /// </summary>
        public void Update(InputAction action)
        {
            if (!_isOpen)
                return;

            switch (action)
            {
                case InputAction.Left:
                    if (_buttonIndex > 0)
                    {
                        _buttonIndex--;
                        XmbAudio.PlaySelectSound();
                    }

                    break;

                case InputAction.Right:
                    if (_buttonIndex < _buttons.Count - 1)
                    {
                        _buttonIndex++;
                        XmbAudio.PlaySelectSound();
                    }

                    break;

                case InputAction.Confirm:
                    if (_buttons.Count > 0)
                        _buttons[_buttonIndex].OnConfirm?.Invoke();

                    Close();
                    break;

                case InputAction.Back:
                    Close();
                    break;
            }
        }

        /// <summary>
        /// Renders this dialog.
        /// </summary>
        public void Render()
        {
            if (!_isOpen)
                return;

            const int FontSize = 16;
            const int LineLeft = 75;
            const int LineRight = 405;
            const int Padding = 10;
            const int TextLeft = 84;

            var screenW = CanvasManager.Canvas!.Width;
            var screenH = CanvasManager.Canvas!.Height;

            CanvasManager.Canvas!.DrawFilledRectangle(ThemeManager.DialogBackground, 0, 0, screenW, screenH);

            var font = AssetLoader.Fonts.InterRegular;

            var centerY = CanvasManager.DesignHeight / 2;

            var textWidth = LineRight - TextLeft;
            var lines = CanvasManager.GetWrappedLines(Content, textWidth, font, FontSize);
            var lineHeight = font.GetLineHeight(FontSize);

            var blockH = lines.Length * lineHeight;

            var buttonRowH = _buttons.Count > 0 ? 24 : 0;
            var totalH = blockH + buttonRowH;
            var topY = centerY - totalH / 2;

            var topLineY = topY - Padding;
            var bottomLineY = topY + blockH + Padding + (buttonRowH > 0 ? buttonRowH : 0);

            CanvasManager.Line(ThemeManager.TextSelected, LineLeft, topLineY, LineRight, topLineY);

            CanvasManager.TextWrappedAligned(Content, ThemeManager.TextSelected,
                new Rectangle(TextLeft, topY, textWidth, blockH), textWidth, blockH,
                HorizontalAlignment.Left, VerticalAlignment.Top, font, FontSize);

            if (_buttons.Count > 0)
                DrawButtons(topY + blockH + Padding);

            CanvasManager.Line(ThemeManager.TextSelected, LineLeft, bottomLineY, LineRight, bottomLineY);

            var hint = _buttons.Count > 0
                ? "Escape - Close | Enter - Confirm | Left Arrow - Previous button | Right Arrow - Next button"
                : "Escape - Close";

            CanvasManager.TextAligned(hint, ThemeManager.TextSelected, CanvasManager.DesignBounds,
                HorizontalAlignment.Center, VerticalAlignment.Bottom, AssetLoader.Fonts.InterRegular, 10);
        }

        private void DrawButtons(int y)
        {
            const int ButtonFontSize = 14;
            const int ButtonGap = 24;
            const int ButtonPadX = 10;
            const int ButtonHeight = 18;

            var buttonFont = AssetLoader.Fonts.InterBold;

            var widths = new int[_buttons.Count];
            var totalW = 0;

            for (int i = 0; i < _buttons.Count; i++)
            {
                widths[i] = buttonFont.MeasureString(_buttons[i].Label, ButtonFontSize) + ButtonPadX * 2;
                totalW += widths[i] + (i > 0 ? ButtonGap : 0);
            }

            var x = (CanvasManager.DesignWidth - totalW) / 2;

            for (int i = 0; i < _buttons.Count; i++)
            {
                var selected = CommonUtils.DetermineSelected(i, _buttonIndex);
                var rect = new Rectangle(x, y, widths[i], ButtonHeight);

                if (selected)
                {
                    CanvasManager.FillRect(ThemeManager.DialogButton,
                        rect.X, rect.Y, rect.Width, rect.Height);
                }

                CanvasManager.TextAligned(_buttons[i].Label,
                    selected ? ThemeManager.TextSelected : ThemeManager.TextDim,
                    rect, HorizontalAlignment.Center, VerticalAlignment.Center,
                    buttonFont, ButtonFontSize);

                x += widths[i] + ButtonGap;
            }
        }

        /// <summary>
        /// Closes this dialog.
        /// </summary>
        public void Close()
        {
            _isOpen = false;
            IsClosing = true;
        }
    }
}