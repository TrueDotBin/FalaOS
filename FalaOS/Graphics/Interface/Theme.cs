using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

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
        public static readonly Color Background = Color.FromArgb(0x24, 0x54, 0xA6);

        /// <summary>
        /// The dominant body color of the wave gradient.
        /// </summary>
        public static readonly Color Wave = Color.FromArgb(0x4B, 0x83, 0xC3);

        /// <summary>
        /// The highlight of the wave gradient.
        /// </summary>
        public static readonly Color WaveAccent = Color.FromArgb(0xA9, 0xD5, 0xFF);

        /// <summary>
        /// The fill of the currently selected option or category.
        /// </summary>
        public static readonly Color TextSelected = Color.White;

        /// <summary>
        /// The fill of the currently selected category icon.
        /// </summary>
        public static readonly Color IconSelected = Color.White;

        /// <summary>
        /// The backing bar behind the option row.
        /// </summary>
        public static readonly Color SelectionBar = Color.FromArgb(0x0D, 0x23, 0x45);
    }
}
