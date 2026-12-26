using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace FalaOS.Graphics.Interface.Animation
{
    /// <summary>
    /// Manages the interface animations.
    /// </summary>
    public static class AnimationManager
    {
        private static Stopwatch _clock = Stopwatch.StartNew();
        private static float _lastTime;

        /// <summary>
        /// The seconds since the previous frame.
        /// </summary>
        public static float DeltaTime { get; private set; }

        /// <summary>
        /// The total elapsed seconds since boot.
        /// </summary>
        public static float Time { get; private set; }

        /// <summary>
        /// Call once per frame before updating animations.
        /// </summary>
        public static void Update()
        {
            var now = (float)_clock.Elapsed.TotalSeconds;

            DeltaTime = now - _lastTime;
            _lastTime = now;

            Time = now;
        }
    }
}
