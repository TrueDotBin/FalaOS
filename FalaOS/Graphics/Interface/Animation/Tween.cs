using System;
using System.Collections.Generic;
using System.Text;

namespace FalaOS.Graphics.Interface.Animation
{
    /// <summary>
    /// A smooth animation between two values.
    /// </summary>
    public sealed class Tween(float from, float to, float duration = 0.5f, Action<float>? onUpdate = null, Func<float, float>? easing = null)
    {
        private float _elapsed;
        private readonly Func<float, float> _easing = easing ?? Easing.EaseInOut;

        /// <summary>
        /// The starting value.
        /// </summary>
        public float From { get; } = from;

        /// <summary>
        /// The ending value.
        /// </summary>
        public float To { get; } = to;

        /// <summary>
        /// How long this animation lasts in seconds.
        /// </summary>
        public float Duration { get; } = duration;

        /// <summary>
        /// Called every update with the tween's current value.
        /// </summary>
        public Action<float>? OnUpdate { get; } = onUpdate;

        /// <summary>
        /// The tween's current value.
        /// </summary>
        public float Value
        {
            get
            {
                if (Duration <= 0)
                    return To;

                var t = _elapsed / Duration;

                if (t > 1)
                    t = 1;

                var eased = _easing(t);
                return From + (To - from) * eased;
            }
        }

        /// <summary>
        /// Whether this tween has finished.
        /// </summary>
        public bool Done => _elapsed >= Duration;

        /// <summary>
        /// Advances through the animation.
        /// </summary>
        public void Update()
        {
            _elapsed += AnimationManager.DeltaTime;
            if (Done)
                return;

            OnUpdate?.Invoke(Value);
        }

        /// <summary>
        /// Marks this tween as completed.
        /// </summary>
        public void Complete()
        {
            OnUpdate?.Invoke(To);
            _elapsed = Duration;
        }
    }
}
