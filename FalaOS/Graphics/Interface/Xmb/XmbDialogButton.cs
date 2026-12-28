using System;
using System.Collections.Generic;
using System.Text;

namespace FalaOS.Graphics.Interface.Xmb
{
    /// <summary>
    /// A button placed inside an <see cref="XmbDialog"/>.
    /// </summary>
    public sealed class XmbDialogButton(string label, Action? onConfirm = null)
    {
        /// <summary>
        /// The text of this button.
        /// </summary>
        public string Label { get; } = label;

        /// <summary>
        /// Called when this button is pressed..
        /// </summary>
        public Action? OnConfirm { get; } = onConfirm;
    }
}
