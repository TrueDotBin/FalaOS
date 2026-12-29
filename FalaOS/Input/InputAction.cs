using System;
using System.Collections.Generic;
using System.Text;

namespace FalaOS.Input
{
    /// <summary>
    /// An action that was created from a keyboard key.
    /// </summary>
    public enum InputAction
    {
        Up,
        Down,
        Left,
        Right,

        /// <summary>
        /// The user confirmed a selection.
        /// </summary>
        Confirm,

        /// <summary>
        /// The user is returning from a screen.
        /// </summary>
        Back,

        /// <summary>
        /// The user is showing the control panel/information.
        /// </summary>
        Menu,

        /// <summary>
        /// No action was pressed on the current frame.
        /// </summary>
        None
    }
}
