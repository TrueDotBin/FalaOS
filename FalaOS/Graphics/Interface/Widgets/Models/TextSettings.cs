using Cosmos.Kernel.System.Graphics.Fonts;
using FalaOS.Graphics.Interface.Theming;
using System.Drawing;
using TrueDotBin.CosmosUtils.Graphics;

namespace FalaOS.Graphics.Interface.Widgets.Models
{
    /// <summary>
    /// Settings for a widget's text.
    /// </summary>
    public sealed class TextSettings(TrueTypeFont font, int size = 16)
    {
        /// <summary>
        /// The font to use for this text.
        /// </summary>
        public TrueTypeFont Font { get; set; } = font;

        /// <summary>
        /// The size of this text's font.
        /// </summary>
        public int FontSize { get; set; } = size;

        /// <summary>
        /// The color of this text.
        /// </summary>
        public Color Color { get; set; } = ThemeManager.TextSelected;
    }
}
