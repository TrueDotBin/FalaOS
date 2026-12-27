using Cosmos.Kernel.System.Input;
using FalaOS.Assets;
using FalaOS.Extensions;
using FalaOS.Graphics.Interface.Xmb.Screens;
using FalaOS.Input;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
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

        private bool _isOpen = true;

        /// <summary>
        /// Updates this dialog.
        /// </summary>
        public void Update()
        {
            if (!_isOpen)
                return;

            if (!InputRouter.TryPoll(out var action))
                return;

            switch (action)
            {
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
            const int LineGap = 2;
            const int TextLeft = 84;

            var screenW = CanvasManager.Canvas!.Width;
            var screenH = CanvasManager.Canvas!.Height;

            CanvasManager.Canvas!.DrawBlendedFilledRectangle(Theme.DialogBackground, 0, 0, screenW, screenH);

            var font = AssetLoader.Fonts.InterRegular;

            var centerY = CanvasManager.DesignHeight / 2;

            var lines = Content.Replace("\r\n", "\n").Split('\n');
            var width = font.MeasureString(Content, FontSize);
            var lineHeight = font.GetLineHeight(FontSize);
            var height = lineHeight * lines.Length;
            var topY = centerY - height / 2;

            var step = lineHeight + LineGap;
            var blockH = lines.Length * step - LineGap;

            var topLineY = topY - Padding;
            var bottomLineY = topY + blockH + Padding;

            CanvasManager.Line(Theme.TextSelected, LineLeft, topLineY, LineRight, topLineY);

            for (int i = 0; i < lines.Length; i++)
            {
                CanvasManager.Text(lines[i], Theme.TextSelected, TextLeft, topY + i * step,
                    AssetLoader.Fonts.InterRegular, FontSize);
            }

            CanvasManager.Line(Theme.TextSelected, LineLeft, bottomLineY, LineRight, bottomLineY);

            CanvasManager.TextAligned("Escape - Close", Theme.TextSelected, CanvasManager.DesignBounds,
                HorizontalAlignment.Center, VerticalAlignment.Bottom, AssetLoader.Fonts.InterRegular, 10);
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
