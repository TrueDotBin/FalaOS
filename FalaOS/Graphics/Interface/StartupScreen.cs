using FalaOS.Assets;
using FalaOS.Graphics.Interface.Animation;
using System;
using System.Drawing;
using TrueDotBin.CosmosUtils.Graphics;

namespace FalaOS.Graphics.Interface
{
    /// <summary>
    /// A screen that is displayed before the main UI is.
    /// </summary>
    public static class StartupScreen
    {
        private readonly struct Dot
        {
            public float X { get; init; }
            public float Y { get; init; }
            public float Phase { get; init; }
            public float SpeedMultiplier { get; init; }
        }

        private const int DotCount = 40;
        private const float BaseSpeed = 5f;
        private const float EndTime = 3.2f;
        private const float LogoFadeInTime = 1.2f;
        private const float FadeOutTime = 0.4f;
        private const int DotSize = 2;

        private static readonly Dot[] _dots = new Dot[DotCount];
        private static float _time;

        /// <summary>
        /// Whether the startup screen is finished.
        /// </summary>
        public static bool Finished { get; private set; }

        static StartupScreen()
        {
            for (int i = 0; i < DotCount; i++)
            {
                _dots[i] = new Dot
                {
                    X = Random.Shared.Next(0, CanvasManager.DesignWidth),
                    Y = Random.Shared.Next(0, CanvasManager.DesignHeight),
                    Phase = Random.Shared.NextSingle() * MathF.Tau,
                    SpeedMultiplier = 0.5f + Random.Shared.NextSingle()
                };
            }
        }

        /// <summary>
        /// Updates the startup screen.
        /// </summary>
        public static void Update()
        {
            if (Finished)
                return;

            var deltaTime = AnimationManager.DeltaTime;

            for (int i = 0; i < _dots.Length; i++)
            {
                var dot = _dots[i];
                var x = Wrap(dot.X + deltaTime * BaseSpeed * dot.SpeedMultiplier, CanvasManager.DesignWidth);
                var y = Wrap(dot.Y + deltaTime * BaseSpeed * dot.SpeedMultiplier, CanvasManager.DesignHeight);

                _dots[i] = new Dot
                {
                    X = x,
                    Y = y,
                    Phase = dot.Phase,
                    SpeedMultiplier = dot.SpeedMultiplier
                };
            }

            _time += deltaTime;
            Finished = _time >= EndTime;
        }

        /// <summary>
        /// Renders the startup screen.
        /// </summary>
        public static void Render()
        {
            if (Finished)
                return;

            var fadeOut = Math.Clamp((EndTime - _time) / FadeOutTime, 0f, 1f);
            var logoProgress = Math.Clamp(_time / LogoFadeInTime, 0f, 1f);
            var logoAlpha = (int)(logoProgress * fadeOut * 255);

            CanvasManager.Clear(Color.Black);

            RenderDots(fadeOut);
            RenderLogo(logoAlpha);
            RenderSubtitle(logoAlpha);
        }

        private static void RenderDots(float fadeOut)
        {
            foreach (var dot in _dots)
            {
                var twinkle = 0.5f + 0.5f * MathF.Sin(_time * 3f + dot.Phase);
                var alpha = (int)((0.25f + 0.75f * twinkle) * fadeOut * 255);

                CanvasManager.FillRect(
                    Color.FromArgb(alpha, Color.White),
                    (int)dot.X,
                    (int)dot.Y,
                    DotSize,
                    DotSize);
            }
        }

        private static void RenderLogo(int logoAlpha)
        {
            CanvasManager.TextAligned(
                "FalaOS",
                Color.FromArgb(logoAlpha, Color.White),
                CanvasManager.DesignBounds,
                HorizontalAlignment.Center,
                VerticalAlignment.Center,
                AssetLoader.Fonts.InterBold,
                24);
        }

        private static void RenderSubtitle(int logoAlpha)
        {
            var subtitleAlpha = (int)(logoAlpha * 0.6f);

            CanvasManager.TextAligned(
                $"Version {FalaInformation.Version}",
                Color.FromArgb(subtitleAlpha, Color.White),
                CanvasManager.DesignBounds,
                HorizontalAlignment.Center,
                VerticalAlignment.Center,
                AssetLoader.Fonts.InterBold,
                10, 0, 20);
        }

        private static float Wrap(float value, float max)
        {
            if (value < 0)
                return value + max;

            if (value >= max)
                return value - max;

            return value;
        }
    }
}