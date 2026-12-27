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

        private static int[] _crestBuffer = [];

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

        private static void DrawBand(Color color, float baseY, float amp, float freq, float phase)
        {
            var canvas = CanvasManager.Canvas;
            var screenW = canvas!.Width;
            var screenH = canvas!.Height;

            if (_crestBuffer.Length != screenW)
                _crestBuffer = new int[screenW];

            for (int px = 0; px < screenW; px++)
            {
                var designX = CanvasManager.DesignX(px);
                var y = (int)(baseY + amp * MathF.Sin(freq * designX + phase));

                _crestBuffer[px] = CanvasManager.Y(y);
            }

            var minY = _crestBuffer[0];
            for (int i = 0; i < _crestBuffer.Length; i++)
            {
                if (minY > _crestBuffer[i])
                    minY = _crestBuffer[i];
            }

            for (int py = minY; py < screenH - 1; py++)
            {
                var runStart = -1;

                for (int px = 0; px < screenW - 1; px++)
                {
                    var filled = py >= _crestBuffer[px];

                    if (filled && runStart < 0)
                        runStart = px;
                    else if (!filled && runStart >= 0)
                    {
                        canvas.DrawFilledRectangle(color, runStart, py, px - runStart, 1);
                        runStart = -1;
                    }
                }

                if (runStart >= 0)
                    canvas.DrawFilledRectangle(color, runStart, py, screenW - runStart, 1);
            }
        }
    }
}