using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;
using FalaOS.Extensions;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using TrueDotBin.CosmosUtils.Graphics;

namespace FalaOS.Graphics
{
    /// <summary>
    /// Owns the current active graphics canvas and provides methods for drawing content at design-space coordinates.
    /// </summary>
    public static class CanvasManager
    {
        /// <summary>
        /// The currently active canvas.
        /// </summary>
        public static Canvas? Canvas { get; private set; }

        /// <summary>
        /// The logical width all UI code is written against (PSP native).
        /// </summary>
        public const int DesignWidth = 480;

        /// <summary>
        /// The logical height all UI code is written against (PSP native).
        /// </summary>
        public const int DesignHeight = 272;

        /// <summary>
        /// The horizontal scale factor from design space to framebuffer pixels.
        /// </summary>
        public static float ScaleX => _canvasWidth / (float)DesignWidth;

        /// <summary>
        /// The vertical scale factor from design space to framebuffer pixels.
        /// </summary>
        public static float ScaleY => _canvasHeight / (float)DesignHeight;

        /// <summary>
        /// The uniform scale factor.
        /// </summary>
        public static float Scale => Math.Min(ScaleX, ScaleY);

        /// <summary>
        /// The logical bounds all UI code is written against (PSP native).
        /// </summary>
        public static Rectangle DesignBounds { get; } = new(0, 0, DesignWidth, DesignHeight);

        private static int _canvasWidth => Canvas!.Mode.Width;
        private static int _canvasHeight => Canvas!.Mode.Height;

        /// <summary>
        /// Sets the canvas used for all subsequent drawing.
        /// </summary>
        public static void Initialize(Canvas canvas)
        {
            Canvas = canvas ?? throw new ArgumentNullException(nameof(canvas));
        }

        /// <summary>
        /// Maps a design-space X position to a screen-space X position.
        /// </summary>
        public static int X(int designX)
            => (int)(designX * ScaleX);

        /// <summary>
        /// Maps a design-space Y position to a screen-space Y position.
        /// </summary>
        public static int Y(int designY)
            => (int)(designY * ScaleY);

        /// <summary>
        /// Maps a design-space scale to a screen-space scale.
        /// </summary>
        public static int S(int scale)
            => (int)(scale * Scale);

        /// <summary>
        /// Maps a screen-space X position to a design-space X position.
        /// </summary>
        public static int DesignX(int x)
            => (int)(x / ScaleX);

        /// <summary>
        /// Maps a screen-space Y position to a design-space Y position.
        /// </summary>
        public static int DesignY(int y)
            => (int)(y / ScaleY);

        /// <summary>
        /// Maps a screen-space scale to a design-space scale.
        /// </summary>
        public static int DesignScale(int scale)
            => (int)(scale / Scale);

        /// <summary>
        /// Clears the entire framebuffer to the provided color (defaults to black).
        /// </summary>
        public static void Clear(Color? color = null)
            => Canvas!.Clear(color ?? Color.Black);

        /// <summary>
        /// Draws a point (design-space coordinates).
        /// </summary>
        public static void Point(Color color, int x, int y)
            => Canvas!.DrawPoint(color, X(x), Y(y));

        /// <summary>
        /// Draws a rectangle (design-space coordinates).
        /// </summary>
        public static void Rect(Color color, int x, int y, int width, int height)
            => Canvas!.DrawBlendedRectangle(color, X(x), Y(y), S(width), S(height));

        /// <summary>
        /// Draws a rectangle with a solid color fill (design-space coordinates).
        /// </summary>
        public static void FillRect(Color color, int x, int y, int width, int height)
            => Canvas!.DrawBlendedFilledRectangle(color, X(x), Y(y), S(width), S(height));

        /// <summary>
        /// Draws a string with the provided TrueType font (design-space coordinates).
        /// </summary>
        public static void Text(string text, Color color, int x, int y, TrueTypeFont font, int size = 16)
            => Canvas!.DrawString(text, font, S(size), color, X(x), Y(y));

        /// <summary>
        /// Draws a string wrapped to fit within the provided design-space bounds.
        /// </summary>
        public static void TextWrapped(string text, Color color, int x, int y, int maxWidth, int maxHeight,
            TrueTypeFont font, int size = 16)
        {
            var lines = GetVisibleWrappedLines(text, maxWidth, maxHeight, font, size);
            var lineHeight = Math.Max(1, font.GetLineHeight(size));

            for (int i = 0; i < lines.Length; i++)
                Text(lines[i], color, x, y + i * lineHeight, font, size);
        }

        /// <summary>
        /// Draws a string with the provided TrueType font, and aligns it to the provided horizontal and vertical alignment (design-space coordinates).
        /// </summary>
        public static void TextAligned(string text, Color color, int boundsX, int boundsY, int boundsWidth, int boundsHeight,
            HorizontalAlignment horizontal, VerticalAlignment vertical, TrueTypeFont font, int size = 16, int offsetX = 0, int offsetY = 0)
        {
            var rect = new Rectangle(boundsX + offsetX, boundsY + offsetY, boundsWidth, boundsHeight);
            TextAligned(text, color, rect, horizontal, vertical, font, size);
        }

        /// <summary>
        /// Draws a string with the provided TrueType font, and aligns it to the provided horizontal and vertical alignment (design-space coordinates).
        /// </summary>
        public static void TextAligned(string text, Color color, Rectangle bounds, HorizontalAlignment horizontal,
            VerticalAlignment vertical, TrueTypeFont font, int size = 16, int offsetX = 0, int offsetY = 0)
        {
            bounds.X = X(bounds.X + offsetX);
            bounds.Y = Y(bounds.Y + offsetY);
            bounds.Width = S(bounds.Width);
            bounds.Height = S(bounds.Height);

            Canvas!.DrawStringAligned(text, font, S(size), color, bounds, horizontal, vertical);
        }

        /// <summary>
        /// Draws wrapped text aligned within the provided design-space bounds.
        /// </summary>
        public static void TextWrappedAligned(string text, Color color, int boundsX, int boundsY, int boundsWidth, int boundsHeight,
            int maxWidth, int maxHeight, HorizontalAlignment horizontal, VerticalAlignment vertical, TrueTypeFont font,
            int size = 16, int offsetX = 0, int offsetY = 0)
        {
            TextWrappedAligned(text, color, new Rectangle(boundsX, boundsY, boundsWidth, boundsHeight),
                maxWidth, maxHeight, horizontal, vertical, font, size, offsetX, offsetY);
        }

        /// <summary>
        /// Draws wrapped text aligned within the provided design-space bounds.
        /// </summary>
        public static void TextWrappedAligned(string text, Color color, Rectangle bounds, int maxWidth, int maxHeight,
            HorizontalAlignment horizontal, VerticalAlignment vertical, TrueTypeFont font, int size = 16,
            int offsetX = 0, int offsetY = 0)
        {
            bounds.X += offsetX;
            bounds.Y += offsetY;

            var lines = GetVisibleWrappedLines(text, Math.Min(maxWidth, bounds.Width),
                Math.Min(maxHeight, bounds.Height), font, size);
            if (lines.Length == 0)
                return;

            var lineHeight = Math.Max(1, font.GetLineHeight(size));
            var textHeight = lines.Length * lineHeight;
            var y = bounds.Y;

            if (vertical == VerticalAlignment.Center)
                y += (bounds.Height - textHeight) / 2;
            else if (vertical == VerticalAlignment.Bottom)
                y += bounds.Height - textHeight;

            for (int i = 0; i < lines.Length; i++)
            {
                TextAligned(lines[i], color, new Rectangle(bounds.X, y + i * lineHeight, bounds.Width, lineHeight),
                    horizontal, VerticalAlignment.Center, font, size);
            }
        }

        internal static string[] GetWrappedLines(string text, int maxWidth, TrueTypeFont font, int size)
        {
            ArgumentNullException.ThrowIfNull(text);
            if (text.Length == 0 || maxWidth <= 0)
                return [];

            var lines = new List<string>();
            var line = string.Empty;
            var paragraphs = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');

            foreach (var paragraph in paragraphs)
            {
                var words = paragraph.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                foreach (var word in words)
                {
                    var candidate = line.Length == 0 ? word : $"{line} {word}";
                    if (font.MeasureString(candidate, size) <= maxWidth)
                    {
                        line = candidate;
                        continue;
                    }

                    if (line.Length > 0)
                    {
                        lines.Add(line);
                        line = string.Empty;
                    }

                    var wordLine = string.Empty;
                    foreach (var character in word)
                    {
                        var characterCandidate = wordLine + character;
                        if (wordLine.Length > 0 && font.MeasureString(characterCandidate, size) > maxWidth)
                        {
                            lines.Add(wordLine);
                            wordLine = character.ToString();
                        }
                        else
                        {
                            wordLine = characterCandidate;
                        }
                    }

                    line = wordLine;
                }

                if (line.Length > 0)
                {
                    lines.Add(line);
                    line = string.Empty;
                }
                else if (words.Length == 0)
                {
                    lines.Add(string.Empty);
                }
            }

            return lines.ToArray();
        }

        private static string[] GetVisibleWrappedLines(string text, int maxWidth, int maxHeight, TrueTypeFont font, int size)
        {
            if (maxHeight <= 0)
                return [];

            var lineHeight = Math.Max(1, font.GetLineHeight(size));
            var visibleLineCount = maxHeight / lineHeight;
            if (visibleLineCount == 0)
                return [];

            var lines = GetWrappedLines(text, maxWidth, font, size);
            if (lines.Length <= visibleLineCount)
                return lines;

            Array.Resize(ref lines, visibleLineCount);
            return lines;
        }

        /// <summary>
        /// Draws a line between two design-space points.
        /// </summary>
        public static void Line(Color color, int x1, int y1, int x2, int y2)
            => Canvas!.DrawLine(color, X(x1), Y(y1), X(x2), Y(y2));

        /// <summary>
        /// Draws an image (design-space coordinates).
        /// </summary>
        public static void Image(Image image, int x, int y, byte opacity = 255)
            => Canvas!.DrawImage(image, X(x), Y(y), opacity);

        /// <summary>
        /// Draws an image (design-space coordinates).
        /// </summary>
        public static void Image(Image image, int x, int y, int width, int height, byte opacity = 255)
            => Canvas!.DrawImage(image, X(x), Y(y), S(width), S(height), opacity);

        /// <summary>
        /// Displays the backbuffer onto the framebuffer.
        /// </summary>
        public static void Display()
            => Canvas!.Display();
    }
}
