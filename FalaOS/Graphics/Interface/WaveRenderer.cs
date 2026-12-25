using System;
using System.Diagnostics;
using System.Drawing;

namespace FalaOS.Graphics.Interface
{
    /// <summary>
    /// Renders a PSP-style layered wave background in design space.
    /// </summary>
    public static class WaveRenderer
    {
        private const float BackFreq = 0.012f;
        private const float MidFreq = 0.018f;
        private const float FrontFreq = 0.025f;

        private const float BackAmp = 10f;
        private const float MidAmp = 16f;
        private const float FrontAmp = 22f;

        private const float BackBaseY = 120f;
        private const float MidBaseY = 135f;
        private const float FrontBaseY = 175f;

        private const float BackSpeed = 5f;
        private const float MidSpeed = 15f;
        private const float FrontSpeed = 30f;

        private const float TimeScale = 0.025f;

        private static readonly Stopwatch _clock = Stopwatch.StartNew();
        private static float _time;

        /// <summary>
        /// Advances the wave clock.
        /// </summary>
        public static void Update()
        {
            _time = (float)_clock.Elapsed.TotalSeconds * TimeScale;
        }

        /// <summary>
        /// Draws the wave background across the full design area.
        /// </summary>
        public static void Render()
        {
            DrawBand(Theme.WaveBack, BackBaseY, BackAmp, BackFreq, _time * BackSpeed);
            DrawBand(Theme.Wave, MidBaseY, MidAmp, MidFreq, _time * MidSpeed);
            DrawBand(Theme.WaveAccent, FrontBaseY, FrontAmp, FrontFreq, _time * FrontSpeed);
        }

        /// <summary>
        /// Fills a single sine band from its crest down to the bottom of the
        /// design-space screen.
        /// </summary>
        private static void DrawBand(Color color, float baseY, float amp, float freq, float phase)
        {
            for (int x = 0; x < CanvasManager.DesignWidth; x++)
            {
                var y = baseY + amp * MathF.Sin(freq * x + phase);
                var iy = (int)y;
                CanvasManager.FillRect(color, x, iy, 2, CanvasManager.DesignHeight - iy);
            }
        }
    }
}