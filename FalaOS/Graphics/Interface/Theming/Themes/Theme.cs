using System.Drawing;

namespace FalaOS.Graphics.Interface.Theming.Themes
{
    /// <summary>
    /// Defines a color palette for the interface.
    /// </summary>
    public abstract class Theme
    {
        /// <summary>
        /// The name of this theme.
        /// </summary>
        public abstract string Name { get; }

        /// <summary>
        /// The screen background behind the wave.
        /// </summary>
        public abstract Color Background { get; }

        /// <summary>
        /// The back layer of the wave.
        /// </summary>
        public abstract Color WaveBack { get; }

        /// <summary>
        /// The dominant body color of the wave gradient.
        /// </summary>
        public abstract Color Wave { get; }

        /// <summary>
        /// The fill of the currently selected option or category.
        /// </summary>
        public abstract Color TextSelected { get; }

        /// <summary>
        /// The fill of non-selected options or categories.
        /// </summary>
        public abstract Color TextDim { get; }

        /// <summary>
        /// The fill of the currently selected category icon.
        /// </summary>
        public abstract Color IconSelected { get; }

        /// <summary>
        /// The background of a dialog.
        /// </summary>
        public abstract Color DialogBackground { get; }

        /// <summary>
        /// The color of a dialog's button.
        /// </summary>
        public abstract Color DialogButton { get; }
    }
}