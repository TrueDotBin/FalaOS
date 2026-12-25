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
        private const float BackFreq = 0.0235f;
        private const float FrontFreq = 0.0275f;

        private const float BackAmp = 5.5f;
        private const float FrontAmp = 4f;

        private const float BackBaseY = 120f;
        private const float FrontBaseY = 130f;

        private const float BackSpeed = 5f;
        private const float FrontSpeed = 7.5f;

        private const float TimeScale = 0.05f;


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
            DrawBand(Theme.Wave, FrontBaseY, FrontAmp, FrontFreq, _time * FrontSpeed);
        }

        /// <summary>
        /// Fills a single sine band from its crest down to the bottom of the
        /// design-space screen.
        /// </summary>
        private static void DrawBand(Color color, float baseY, float amp, float freq, float phase)
        {
            var canvas = CanvasManager.Canvas;

            for (int x = 0; x < canvas!.Width; x++)
            {
                var designX = CanvasManager.DesignX(x);
                var y = baseY + amp * MathF.Sin(freq * designX + phase);
                var iy = CanvasManager.Y((int)y);
                
                canvas!.DrawFilledRectangle(color, x, iy, 1, canvas!.Height);
            }
        }
    }
}