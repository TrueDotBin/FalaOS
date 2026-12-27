using FalaOS.Assets;
using FalaOS.Graphics.Interface.Widgets.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using TrueDotBin.CosmosUtils.Graphics;

namespace FalaOS.Graphics.Interface.Widgets
{
    /// <summary>
    /// A widget that displays text.
    /// </summary>
    public sealed class Label : Widget
    {
        /// <summary>
        /// The settings of this label's text.
        /// </summary>
        public TextSettings TextSettings { get; set; } = new(AssetLoader.Fonts.InterRegular);

        /// <summary>
        /// The content of this label.
        /// </summary>
        public string? Text { get; set; }

        /// <summary>
        /// The horizontal alignment of this label's content.
        /// </summary>
        public HorizontalAlignment HAlign { get; set; } = HorizontalAlignment.Center;

        /// <summary>
        /// The vertical alignment of this label's content.
        /// </summary>
        public VerticalAlignment VAlign { get; set; } = VerticalAlignment.Center;

        /// <inheritdoc/>
        public override void Render()
        {
            if (string.IsNullOrEmpty(Text))
                return;

            var rect = new Rectangle(X, Y, Width, Height);
            
            CanvasManager.TextAligned(Text, TextSettings.Color, rect, HAlign, VAlign,
                TextSettings.Font, TextSettings.FontSize);
        }
    }
}
