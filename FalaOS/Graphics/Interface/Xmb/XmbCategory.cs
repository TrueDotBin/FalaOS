using Cosmos.Kernel.System.Graphics;
using System;
using System.Collections.Generic;
using System.Text;

namespace FalaOS.Graphics.Interface.Xmb
{
    /// <summary>
    /// A single column of the XrossMediaBar.
    /// </summary>
    public sealed class XmbCategory(string label, Image? icon = null)
    {
        /// <summary>
        /// The text shown under the icon.
        /// </summary>
        public string Label { get; } = label;

        /// <summary>
        /// The icon drawn in the horizontal category row.
        /// </summary>
        public Image? Icon { get; } = icon;
    }
}
