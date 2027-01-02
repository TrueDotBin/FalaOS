using FalaOS.Graphics.Interface.Theming.Themes;
using System.Drawing;
using System.Collections.Generic;

namespace FalaOS.Graphics.Interface.Theming
{
    /// <summary>
    /// Owns the current color palette.
    /// </summary>
    public static class ThemeManager
    {
        /// <summary>
        /// The list of themes that FalaOS has registered.
        /// </summary>
        public static readonly Dictionary<string, Theme> Themes = new()
        {
            ["Blue"] = new Blue(),
            ["Gray"] = new Gray()
        };

        /// <summary>
        /// The current theme.
        /// </summary>
        public static Theme Current { get; set; } = Themes["Blue"];

        /// <summary>
        /// The screen background behind the wave.
        /// </summary>
        public static Color Background => Current.Background;

        /// <summary>
        /// The back layer of the wave.
        /// </summary>
        public static Color WaveBack => Current.WaveBack;

        /// <summary>
        /// The dominant body color of the wave gradient.
        /// </summary>
        public static Color Wave => Current.Wave;

        /// <summary>
        /// The fill of the currently selected option or category.
        /// </summary>
        public static Color TextSelected => Current.TextSelected;

        /// <summary>
        /// The fill of non-selected options or categories.
        /// </summary>
        public static Color TextDim => Current.TextDim;

        /// <summary>
        /// The fill of the currently selected category icon.
        /// </summary>
        public static Color IconSelected => Current.IconSelected;

        /// <summary>
        /// The background of a dialog.
        /// </summary>
        public static Color DialogBackground => Current.DialogBackground;

        /// <summary>
        /// The color of a dialog's button.
        /// </summary>
        public static Color DialogButton => Current.DialogButton;
    }
}