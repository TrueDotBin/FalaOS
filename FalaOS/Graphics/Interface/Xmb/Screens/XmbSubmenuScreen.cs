using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;
using Cosmos.Kernel.System.Input;
using FalaOS.Assets;
using FalaOS.Graphics.Animation;
using FalaOS.Graphics.Interface.Animation;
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
    public class XmbSubmenuScreen(Image? icon, List<XmbSubmenuScreen.Option> options) : IXmbScreen
    {
        /// <summary>
        /// A single option row in a submenu.
        /// </summary>
        public sealed class Option(string label, string? value = null, Action? activated = null,
            Func<bool, string?>? onAdjust = null, Func<string>? onRefresh = null, Image? icon = null)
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
        private int _index;
        private float _displayIndex;

        private Tween? _slide;

        private void DrawIcon()
        {
            const int X = 17;
            const int Y = 98;
            const int IconSize = 20;

            if (Icon is null)
                CanvasManager.FillRect(Theme.IconSelected, X, Y, IconSize, IconSize);
            else
                CanvasManager.Image(Icon, X, Y, IconSize, IconSize);
        }
        
        private void UpdateTween()
        {
            if (_slide is not null)
                TweenManager.Complete(_slide);

            _slide = TweenManager.Add(new Tween(_displayIndex, _index, 0.12f, v => _displayIndex = v, Easing.EaseOut));
        }

        /// <inheritdoc/>
        public void Open() { _index = 0; }

        /// <inheritdoc/>
        public void Update()
        {
            WaveRenderer.Update();

            foreach (var opt in _options)
                if (opt.OnRefresh is not null && opt.OnAdjust is null)
                    opt.Value = opt.OnRefresh.Invoke();

            if (!InputRouter.TryPoll(out var action))
                return;

            switch (action)
            {
                case InputAction.Up:
                    if (_index > 0)
                    {
                        _index--;
                        UpdateTween();

                        XmbAudio.PlaySelectSound();
                    }

                    break;

                case InputAction.Down:
                    if (_index < _options.Count - 1)
                    {
                        _index++;
                        UpdateTween();

                        XmbAudio.PlaySelectSound();
                    }

                    break;

                case InputAction.Left:
                    {
                        var option = _options[_index];
                        
                        var newValue = option.OnAdjust?.Invoke(false);
                        if (newValue is not null)
                        {
                            option.Value = newValue;
                            XmbAudio.PlaySelectSound();
                        }

                        break;
                    }

                case InputAction.Right:
                    {
                        var option = _options[_index];

                        var newValue = option.OnAdjust?.Invoke(true);
                        if (newValue is not null)
                        {
                            option.Value = newValue;
                            XmbAudio.PlaySelectSound();
                        }

                        break;
                    }

                case InputAction.Confirm:
                    {
                        var option = _options[_index];
                        option.Activated?.Invoke();

                        break;
                    }

                case InputAction.Back:
                    XmbShell.Exit();
                    break;
            }
        }

        private void DrawOptions()
        {
            const int Gap = 18;
            const int FontSize = 16;
            const int StartY = 100;
            const int X = 60;
            const int Margin = 10;
            const int ArrowOffset = 18;
            const int ArrowSize = 12;
            const int LineMargin = 2;
            const int OptionWidth = CanvasManager.DesignWidth - X - Margin;
            const int IconSize = 14;
            const int IconGap = 4;
            const int TextX = X + IconSize + IconGap;

            for (int i = 0; i < _options.Count; i++)
            {
                var selected = i == _index;
                var option = _options[i];

                var offset = i - _displayIndex;
                var y = (int)(StartY + offset * Gap);

                if (y < 0 || y > CanvasManager.DesignHeight)
                    continue;

                var textX = option.Icon is not null ? TextX : X;
                if (option.Icon is not null)
                    CanvasManager.Image(option.Icon, X, y + (FontSize - IconSize) / 2, IconSize, IconSize);

                var font = selected ? AssetLoader.Fonts.InterBold : AssetLoader.Fonts.InterRegular;
                CanvasManager.Text(option.Label, selected ? Theme.TextSelected : Theme.TextDim, textX, y, font, FontSize);

                if (option.Value is not null)
                {
                    var rect = new Rectangle(X, y, OptionWidth, font.GetLineHeight(FontSize));
                    CanvasManager.TextAligned(option.Value, selected ? Theme.TextSelected : Theme.TextDim, rect,
                        HorizontalAlignment.Right, VerticalAlignment.Center, AssetLoader.Fonts.InterBold, FontSize);
                }

                if (selected)
                {
                    int lineY = y + FontSize + LineMargin;
                    CanvasManager.Line(Theme.TextSelected, X, lineY, X + OptionWidth, lineY);

                    var arrowY = y + (FontSize - ArrowSize) / 2;
                    CanvasManager.Image(AssetLoader.Icons.RightArrow, X - ArrowOffset, arrowY, ArrowSize, ArrowSize);
                }
            }
        }

        /// <inheritdoc/>
        public void Render() 
        {
            WaveRenderer.Render();

            DrawIcon();
            DrawOptions();
        }
    }
}