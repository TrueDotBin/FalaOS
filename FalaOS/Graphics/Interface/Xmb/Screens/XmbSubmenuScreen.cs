using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;
using Cosmos.Kernel.System.Input;
using FalaOS.Assets;
using FalaOS.Graphics.Interface.Animation;
using FalaOS.Graphics.Interface.Theming;
using FalaOS.Graphics.Interface.Widgets;
using FalaOS.Input;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using TrueDotBin.CosmosUtils.Graphics;

namespace FalaOS.Graphics.Interface.Xmb.Screens
{
    /// <summary>
    /// A generic XMB submenu screen.
    /// </summary>
    public class XmbSubmenuScreen(Image? icon, List<XmbSubmenuScreen.Option> options) : WidgetScreen
    {
        /// <summary>
        /// A single option row in a submenu.
        /// </summary>
        public sealed class Option(string label, string? value = null, Action? activated = null,
            Func<bool, string?>? onAdjust = null, Func<string>? onRefresh = null, Image? icon = null, Action? onMenu = null)
        {
            /// <summary>
            /// The row label (left side).
            /// </summary>
            public string Label { get; } = label;

            /// <summary>
            /// The current value string (right side), or null if unused.
            /// </summary>
            public string? Value { get; set; } = value;

            /// <summary>
            /// Called when the user confirms the row.
            /// </summary>
            public Action? Activated { get; } = activated;

            /// <summary>
            /// Called when the user presses the Menu action..
            /// </summary>
            public Action? OnMenu { get; } = onMenu;

            /// <summary>
            /// Optional left/right value cycling (returns new value string).
            /// </summary>
            public Func<bool, string?>? OnAdjust { get; } = onAdjust;

            /// <summary>
            /// The function that is called whenever this option reports that its value is dynamic.
            /// </summary>
            public Func<string>? OnRefresh { get; } = onRefresh;

            /// <summary>
            /// The icon drawn to the left of the label.
            /// </summary>
            public Image? Icon { get; } = icon;
        }

        /// <summary>
        /// The screen's icon.
        /// </summary>
        public Image? Icon { get; } = icon;

        private readonly List<Option> _options = options;
        private ListWidget _list;

        private const int IconY = 98;
        private const int IconX = 17;
        private const int IconSize = 20;
        private const int FontSize = 16;
        private const int ArrowOffset = 18;

        private void DrawIcon()
        {
            if (Icon is null)
                CanvasManager.FillRect(ThemeManager.IconSelected, IconX, IconY, IconSize, IconSize);
            else
                CanvasManager.Image(Icon, IconX, IconY, IconSize, IconSize);
        }

        /// <inheritdoc/>
        public override void Open()
        {
            const int Gap = 2;

            _list = new();

            foreach (var item in _options)
            {
                var row = new ListRow()
                {
                    Label = item.Label,
                    Icon = item.Icon,
                    Value = item.Value,
                    OnAdjust = item.OnAdjust,
                    OnRefresh = item.OnRefresh,
                    Activated = item.Activated,
                    OnMenu = item.OnMenu,

                    SelectedTextSettings =
                    {
                        FontSize = FontSize
                    },

                    TextSettings =
                    {
                        FontSize = FontSize
                    }
                };

                _list.Add(row);
            }

            Widgets.Add(_list);

            _list.Y = IconY + IconSize / 2 - _list.ItemHeight / 2;
            _list.X = IconX + IconSize + ArrowOffset + Gap;

            _list.Width = CanvasManager.DesignWidth - _list.X - Gap;
            _list.Height = CanvasManager.DesignHeight - _list.Y;
        }

        /// <inheritdoc/>
        public override void Update(InputAction action)
        {
            WallpaperRenderer.Update();

            if (action == InputAction.Back)
            {
                XmbShell.Exit();
                return;
            }

            base.Update(action);
        }

        /// <inheritdoc/>
        public override void Render()
        {
            WallpaperRenderer.Render();

            DrawIcon();
            base.Render();
        }
    }
}