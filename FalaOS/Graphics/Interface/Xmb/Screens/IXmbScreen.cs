using FalaOS.Input;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace FalaOS.Graphics.Interface.Xmb.Screens
{
    /// <summary>
    /// A contract for an XMB screen.
    /// </summary>
    public interface IXmbScreen
    {
        /// <summary>
        /// Releases all resources used by this screen.
        /// </summary>
        public void Exit() { }

        /// <summary>
        /// Updates this screen.
        /// </summary>
        public void Update(InputAction action) { }

        /// <summary>
        /// Renders this screen onto the display.
        /// </summary>
        public void Render();

        /// <summary>
        /// Override to perform a task when this screen is opened.
        /// </summary>
        public void Open() { }
    }
}
