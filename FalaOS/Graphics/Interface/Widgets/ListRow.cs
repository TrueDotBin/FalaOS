using Cosmos.Kernel.System.Graphics;
using FalaOS.Assets;
using FalaOS.Graphics.Interface.Widgets.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using TrueDotBin.CosmosUtils.Graphics;
using static FalaOS.Graphics.Interface.Xmb.Screens.XmbSubmenuScreen;

namespace FalaOS.Graphics.Interface.Widgets
{
    /// <summary>
    /// A row contained inside a list.
    /// </summary>
    public sealed class ListRow : Widget
    {
        /// <summary>
        /// The settings of this row's text when it is unselected.
        /// </summary>
        public TextSettings TextSettings { get; set; } = new(AssetLoader.Fonts.InterRegular);

        /// <summary>
        /// The settings of this row's text when it is selected.
        /// </summary>
        public TextSettings SelectedTextSettings { get; set; } = new(AssetLoader.Fonts.InterBold);

        /// <summary>
        /// The icon of this row.
        /// </summary>
        public Image? Icon { get; set; }

        /// <summary>
        /// The row's label.
        /// </summary>
        public string Label { get; set; } = "";

        /// <summary>
        /// The row's optional value.
        /// </summary>
        public string? Value { get; set; }

        /// <summary>
        /// Whether this row is selected.
        /// </summary>
        public bool Selected { get; set; }

        /// <summary>
        /// How visible this row is.
        /// </summary>
        public int Alpha { get; set; } = 255;

        /// <inheritdoc/>
        public override void Render()
        {
            const int IconGap = 4;
            const int IconSize = 14;
            const int LineMargin = 2;
            const int TextOffset = IconSize + IconGap;

            var textX = Icon is not null ? X + TextOffset : X;
            var settings = Selected ? SelectedTextSettings : TextSettings;

            CanvasManager.Text(Label, Color.FromArgb(Alpha, settings.Color), textX, Y, settings.Font, settings.FontSize);

            if (Icon is not null)
                CanvasManager.Image(Icon, X, Y + (settings.FontSize - IconSize) / 2, IconSize, IconSize, (byte)Alpha);

            if (Value is not null)
            {
                var rect = new Rectangle(X, Y, Width, Height);

                CanvasManager.TextAligned(Value, Color.FromArgb(Alpha, settings.Color), rect,
                    HorizontalAlignment.Right, VerticalAlignment.Center, settings.Font, settings.FontSize);
            }

            if (Selected)
            {
                var lineY = Y + settings.FontSize + LineMargin;
                CanvasManager.Line(Theme.TextSelected, X, lineY, X + Width, lineY);
            }
        }
    }
}
