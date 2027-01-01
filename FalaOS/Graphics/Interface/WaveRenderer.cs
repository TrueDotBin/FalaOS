
using FalaOS.Graphics.Interface.Animation;
using FalaOS.Graphics.Interface.Theming;
using System;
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

        private static float _time;

        private static float[] _crestBuffer = [];
        private static int[] _solidStartBuffer = [];
        private static byte[] _edgeAlphaBuffer = [];

        /// <summary>
        /// Advances the wave clock.
        /// </summary>
        public static void Update()
        {
            _time += AnimationManager.DeltaTime * TimeScale;
        }

        /// <summary>
        /// Draws the wave background across the full design area.
        /// </summary>
        public static void Render()
        {
            DrawBand(ThemeManager.WaveBack, BackBaseY, BackAmp, BackFreq, _time * BackSpeed);
            DrawBand(ThemeManager.Wave, FrontBaseY, FrontAmp, FrontFreq, _time * FrontSpeed);
        }

        private static void DrawBand(Color color, float baseY, float amp, float freq, float phase)
        {
            var canvas = CanvasManager.Canvas;
            var screenW = canvas!.Width;
            var screenH = canvas.Height;

            if (_crestBuffer.Length != screenW)
            {
                _crestBuffer = new float[screenW];
                _solidStartBuffer = new int[screenW];
                _edgeAlphaBuffer = new byte[screenW];
            }

            var minY = screenH;

            for (int px = 0; px < screenW; px++)
            {
                var designX = px / CanvasManager.ScaleX;
                var designY = baseY + amp * MathF.Sin(freq * designX + phase);
                var edgeY = designY * CanvasManager.ScaleY;

                _crestBuffer[px] = edgeY;

                if (edgeY < 0f)
                {
                    _solidStartBuffer[px] = 0;
                    _edgeAlphaBuffer[px] = 0;
                    minY = 0;
                    continue;
                }

                if (edgeY >= screenH)
                {
                    _solidStartBuffer[px] = screenH;
                    _edgeAlphaBuffer[px] = 0;
                    continue;
                }

                var edgeRow = (int)MathF.Floor(edgeY);
                var coverage = 1f - (edgeY - edgeRow);

                if (coverage >= 0.9999f)
                {
                    _solidStartBuffer[px] = edgeRow;
                    _edgeAlphaBuffer[px] = 0;
                }
                else
                {
                    var alpha = (int)MathF.Round(color.A * coverage);
                    _edgeAlphaBuffer[px] = (byte)Math.Clamp(alpha, 0, 255);
                    _solidStartBuffer[px] = edgeRow + 1;

                    if (alpha > 0)
                        minY = Math.Min(minY, edgeRow);
                }

                minY = Math.Min(minY, _solidStartBuffer[px]);
            }

            // Draw partially covered edge pixels.
            for (int px = 0; px < screenW; px++)
            {
                var alpha = _edgeAlphaBuffer[px];

                if (alpha == 0)
                    continue;

                var edgeColor = Color.FromArgb(alpha, color.R, color.G, color.B);
                var edgeRow = (int)MathF.Floor(_crestBuffer[px]);

                canvas.DrawFilledRectangle(edgeColor, px, edgeRow, 1, 1);
            }

            // Draw the opaque wave interior using horizontal spans.
            for (int py = minY; py < screenH; py++)
            {
                var runStart = -1;

                for (int px = 0; px < screenW; px++)
                {
                    var filled = py >= _solidStartBuffer[px];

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
