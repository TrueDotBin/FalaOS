using FalaOS.Graphics.Interface.Animation;
using System.Collections.Generic;

namespace FalaOS.Graphics.Animation
{
    /// <summary>
    /// Owns and updates all active tweens.
    /// </summary>
    public static class TweenManager
    {
        private static readonly List<Tween> _active = [];

        /// <summary>
        /// Registers a tween to be updated each frame.
        /// </summary>
        public static Tween Add(Tween tween)
        {
            _active.Add(tween);
            return tween;
        }

        /// <summary>
        /// Updates all tweens and removes finished ones.
        /// </summary>
        public static void Update()
        {
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                var t = _active[i];
                t.Update();

                if (t.Done)
                    _active.RemoveAt(i);
            }
        }

        /// <summary>
        /// Marks a specific tween as complete.
        /// </summary>
        public static void Complete(Tween tween)
        {
            tween.Complete();
            _active.Remove(tween);
        }

        /// <summary>
        /// Cancels a specific tween.
        /// </summary>
        public static void Cancel(Tween tween)
        {
            _active.Remove(tween);
        }

        /// <summary>
        /// Cancels all active tweens.
        /// </summary>
        public static void Clear()
            => _active.Clear();
    }
}