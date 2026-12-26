using System;
using System.Collections.Generic;
using System.Text;

namespace FalaOS.Graphics.Interface.Animation
{
    /// <summary>
    /// Easing functions that map normalized progress (0..1) to eased progress (0..1).
    /// </summary>
    public static class Easing
    {
        /// <summary>
        /// Linear interpolation — no easing.
        /// </summary>
        public static float Linear(float t)
            => t;

        /// <summary>
        /// Slow start, accelerating towards the end.
        /// </summary>
        public static float EaseIn(float t)
            => t * t;

        /// <summary>
        /// Fast start, decelerating towards the end.
        /// </summary>
        public static float EaseOut(float t)
            => 1f - (1f - t) * (1f - t);

        /// <summary>
        /// Slow start, fast middle, slow end.
        /// </summary>
        public static float EaseInOut(float t)
            => t < 0.5f ? 2f * t * t : 1f - 2f * (1f - t) * (1f - t);
    }
}
