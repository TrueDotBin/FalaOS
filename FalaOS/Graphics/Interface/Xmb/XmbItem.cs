using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;
using Cosmos.Kernel.System.Graphics;

namespace FalaOS.Graphics.Interface.Xmb
{
    /// <summary>
    /// A single option inside an <see cref="XmbCategory"/>'s vertical column.
    /// </summary>
    public sealed class XmbItem(string label, Image? icon = null, Action? activated = null)
    {
        /// <summary>
        /// The text shown next to the icon.
        /// </summary>
        public string Label { get; } = label;

        /// <summary>
        /// The icon drawn in the column.
        /// </summary>
        public Image? Icon { get; } = icon;

        /// <summary>
        /// Fired when this item is activated.
        /// </summary>
        public Action? Activated { get; set; } = activated;
    }
}
