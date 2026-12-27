using FalaOS.Graphics.Interface.Xmb.Screens;
using FalaOS.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace FalaOS.Graphics.Interface.Widgets
{
    /// <summary>
    /// A widget that is placed on an <see cref="IXmbScreen"/> that supports them.
    /// </summary>
    public abstract class Widget
    {
        /// <summary>
        /// The X position of this widget.
        /// </summary>
        public int X { get; set; }

        /// <summary>
        /// The Y position of this widget.
        /// </summary>
        public int Y { get; set; }

        /// <summary>
        /// The width of this widget.
        /// </summary>
        public int Width { get; set; }

        /// <summary>
        /// The height of this widget.
        /// </summary>
        public int Height { get; set; }

        /// <summary>
        /// Whether this widget should be rendered.
        /// </summary>
        public bool Visible { get; set; } = false;

        /// <summary>
        /// Whether this widget should be updated.
        /// </summary>
        public bool Enabled { get; set; } = false;

        /// <summary>
        /// Use this for handling input logic.
        /// </summary>
        public virtual void Update(InputAction action) { }

        /// <summary>
        /// Renders this control on the current graphics canvas.
        /// </summary>
        public abstract void Render();
    }
}
