using FalaOS.Graphics.Interface.Animation;
using FalaOS.Graphics.Interface.Xmb;
using FalaOS.Input;
using FalaOS.Utils;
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
        private List<ListRow> _items = [];
        private int _index;
        private float _displayIndex;
        private Tween? _slide;

        /// <summary>
        /// The height of each item.
        /// </summary>
        public int ItemHeight { get; set; } = 24;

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

            foreach (var item in _items)
                if (item.OnRefresh is not null && item.OnAdjust is null)
                    item.Value = item.OnRefresh.Invoke();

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

                case InputAction.Left:
                    {
                        var item = _items[_index];

                        var val = item.OnAdjust?.Invoke(false);
                        if (val is not null)
                        {
                            item.Value = val;
                            XmbAudio.PlaySelectSound();
                        }

                        break;
                    }

                case InputAction.Right:
                    {
                        var item = _items[_index];

                        var val = item.OnAdjust?.Invoke(true);
                        if (val is not null)
                        {
                            item.Value = val;
                            XmbAudio.PlaySelectSound();
                        }

                        break;
                    }

                case InputAction.Confirm:
                    _items[_index].Activated?.Invoke();
                    break;

                case InputAction.Menu:
                    _items[_index].OnMenu?.Invoke();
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
                var offset = CommonUtils.CalculateOffset(i, _displayIndex);

                item.X = X;
                item.Y = (int)(Y + offset * ItemHeight);
                item.Width = Width;
                item.Height = ItemHeight;
                item.Selected = CommonUtils.DetermineSelected(i, _index);
                item.Alpha = CommonUtils.CalculateAlpha(offset);

                if (item.Visible)
                    item.Render();
            }
        }
    }
}
