using Cosmos.Kernel.System.Graphics;
using FalaOS.Assets;
using FalaOS.Graphics.Interface.Theming;
using FalaOS.Graphics.Interface.Widgets.Models;
using FalaOS.Input;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using TrueDotBin.CosmosUtils.Graphics;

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

        /// <summary>
        /// The row's optional <b>dynamic</b> value.
        /// </summary>
        public Func<string?>? OnRefresh { get; set; }

        /// <summary>
        /// The row's optional adjust callback.
        /// </summary>
        public Func<bool, string?>? OnAdjust { get; set; }

        /// <summary>
        /// Called when the user confirms the row.
        /// </summary>
        public Action? Activated { get; set; }

        /// <summary>
        /// Called when the user presses the Menu action.
        /// </summary>
        public Action? OnMenu { get; set; }

        /// <inheritdoc/>
        public override void Render()
        {
            const int ArrowSize = 12;
            const int ArrowOffset = 18;
            const int IconGap = 4;
            const int IconSize = 14;
            const int LineMargin = 2;

            var settings = Selected ? SelectedTextSettings : TextSettings;
            var color = Color.FromArgb(Alpha, settings.Color);
            var centerY = Y + Height / 2;

            var textX = Icon is not null ? X + IconSize + IconGap : X;
            var textRect = new Rectangle(textX, Y, Width - (textX - X), Height);

            CanvasManager.TextAligned(Label, color, textRect,
                HorizontalAlignment.Left, VerticalAlignment.Center,
                settings.Font, settings.FontSize);

            if (Icon is not null)
            {
                var iconY = centerY - IconSize / 2;
                CanvasManager.Image(Icon, X, iconY, IconSize, IconSize, (byte)Alpha);
            }

            if (Value is not null)
            {
                var valueRect = new Rectangle(X, Y, Width, Height);

                CanvasManager.TextAligned(Value, color, valueRect,
                    HorizontalAlignment.Right, VerticalAlignment.Center,
                    settings.Font, settings.FontSize);
            }

            if (Selected)
            {
                var lineY = centerY + settings.FontSize / 2 + LineMargin;
                CanvasManager.Line(ThemeManager.TextSelected, X, lineY, X + Width, lineY);

                var arrowY = centerY - ArrowSize / 2;
                CanvasManager.Image(AssetLoader.Icons.LeftArrow, X - ArrowOffset, arrowY, ArrowSize, ArrowSize);
            }
        }
    }
}
