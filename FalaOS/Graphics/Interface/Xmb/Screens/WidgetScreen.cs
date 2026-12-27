using FalaOS.Graphics.Interface.Widgets;
using FalaOS.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace FalaOS.Graphics.Interface.Xmb.Screens
{
    /// <summary>
    /// A screen that holds widgets.
    /// </summary>
    public abstract class WidgetScreen : IXmbScreen
    {
        /// <summary>
        /// The list of widget that this screen is holding.
        /// </summary>
        protected readonly List<Widget> Widgets = [];

        /// <inheritdoc/>
        public virtual void Open() { }

        /// <inheritdoc/>
        public virtual void Exit() { }

        /// <inheritdoc/>
        public virtual void Update()
        {
            if (!InputRouter.TryPoll(out var action))
                return;

            foreach (var w in Widgets)
                if (w.Enabled)
                    w.Update(action);
        }

        /// <inheritdoc/>
        public virtual void Render()
        {
            foreach (var w in Widgets)
                if (w.Visible)
                    w.Render();
        }
    }
}
