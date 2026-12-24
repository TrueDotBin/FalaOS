using System.Drawing;

namespace FalaOS.Graphics.Interface
{
    /// <summary>
    /// FalaOS' color palette.
    /// </summary>
    public static class Theme
    {
        /// <summary>
        /// The screen background behind the wave.
        /// </summary>
        public static readonly Color Background = Color.FromArgb(13, 35, 69);

        /// <summary>
        /// The back layer of the wave.
        /// </summary>
        public static readonly Color WaveBack = Color.FromArgb(36, 84, 166);

        /// <summary>
        /// The dominant body color of the wave gradient.
        /// </summary>
        public static readonly Color Wave = Color.FromArgb(75, 131, 195);

        /// <summary>
        /// The highlight of the wave gradient.
        /// </summary>
        public static readonly Color WaveAccent = Color.FromArgb(110, 165, 220);

        /// <summary>
        /// The fill of the currently selected option or category.
        /// </summary>
        public static readonly Color TextSelected = Color.White;

        /// <summary>
        /// The fill of non-selected options or categories.
        /// </summary>
        public static readonly Color TextDim = Color.FromArgb(170, 190, 215);

        /// <summary>
        /// The fill of the currently selected category icon.
        /// </summary>
        public static readonly Color IconSelected = Color.White;

        /// <summary>
        /// The backing bar behind the option row.
        /// </summary>
        public static readonly Color SelectionBar = Color.FromArgb(13, 35, 69);
    }
}