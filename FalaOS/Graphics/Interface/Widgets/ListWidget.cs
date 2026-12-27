using FalaOS.Graphics.Interface.Animation;
using FalaOS.Graphics.Interface.Xmb;
using FalaOS.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace FalaOS.Graphics.Interface.Widgets
{
    /// <summary>
    /// Allows the user to select a <see cref="ListRow"/>.
    /// </summary>
    public sealed class ListWidget : Widget
    {
        /// <summary>
        /// Fired when the user selects an item.
        /// </summary>
        public event Action<int>? OnActivated;

        private List<ListRow> _items = [];
        private int _index;
        private float _displayIndex;
        private Tween? _slide;

        private const int ItemHeight = 15;

        private void UpdateTween()
        {
            if (_slide is not null)
                TweenManager.Complete(_slide);

            _slide = TweenManager.Add(new(_displayIndex, _index, 0.15f, v => _displayIndex = v, Easing.EaseOut));
        }

        /// <summary>
        /// Adds a new item to this widget.
        /// </summary>
        public void Add(ListRow item)
        {
            _items.Add(item);
            Height = _items.Count * ItemHeight;
        }

        /// <inheritdoc/>
        public override void Update(InputAction action)
        {
            if (_items.Count == 0)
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
                    if (_index < _items.Count - 1)
                    {
                        _index++;
                        UpdateTween();

                        XmbAudio.PlaySelectSound();
                    }

                    break;

                case InputAction.Confirm:
                    OnActivated?.Invoke(_index);
                    break;
            }
        }

        /// <inheritdoc/>
        public override void Render()
        {
            if (_items.Count == 0)
                return;

            for (int i = 0; i < _items.Count; i++)
            {
                var item = _items[i];
                var offset = i - _displayIndex;

                item.X = X;
                item.Y = (int)(Y + offset * ItemHeight);
                item.Width = Width;
                item.Height = ItemHeight;
                item.Selected = i == _index;

                var distance = Math.Abs(offset);
                var alpha = (int)Math.Clamp(255 - distance * 80, 0, 255);
                item.Alpha = alpha;

                if (item.Visible)
                    item.Render();
            }
        }
    }
}
