using System;
using System.Collections.Generic;
using System.Text;

namespace FalaOS.Utils
{
    /// <summary>
    /// A utility that determines or calculates stuff.
    /// </summary>
    public static class CommonUtils
    {
        /// <summary>
        /// Calculates the design-space unit offset from the provided <paramref name="index"/> and <paramref name="displayIndex"/>.
        /// </summary>
        /// <param name="index">The index of the item.</param>
        /// <param name="displayIndex">The current <b>display</b> index (i.e., one that is tweened, for example)</param>
        public static float CalculateOffset(int index, float displayIndex)
            => index - displayIndex;

        /// <summary>
        /// Determines whether <paramref name="index"/> is selected (i.e., equals to <paramref name="selectedIndex"/>).
        /// </summary>
        /// <param name="index">The index of the item.</param>
        /// <param name="selectedIndex">The index of the selected item.</param>
        public static bool DetermineSelected(int index, int selectedIndex)
            => index == selectedIndex;

        /// <summary>
        /// Calculates the alpha from the provided <paramref name="offset"/>.
        /// </summary>
        /// <param name="offset">The offset, usually obtained via <see cref="CalculateOffset(int, float)"/></param>
        public static int CalculateAlpha(float offset)
            => (int)Math.Clamp(255 - Math.Abs(offset) * 80, 0, 255);

        /// <summary>
        /// Gets the lines of the specified string.
        /// </summary>
        public static string[] GetLines(string text)
            => text.Replace("\r\n", "\r").Split('\n');
    }
}
