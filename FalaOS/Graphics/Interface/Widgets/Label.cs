using FalaOS.Assets;
using FalaOS.Graphics.Interface.Widgets.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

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
        /// The text of this label.
        /// </summary>
        public string? Text { get; set; }

        /// <inheritdoc/>
        public override void Render()
        {
            if (string.IsNullOrEmpty(Text))
                return;

            var rect = new Rectangle(X, Y, Width, Height);
            
            CanvasManager.TextAligned(Text, TextSettings.Color, rect, TextSettings.HAlign, TextSettings.VAlign,
                TextSettings.Font, TextSettings.FontSize);
        }
    }
}
