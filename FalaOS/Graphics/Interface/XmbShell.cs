using FalaOS.Assets;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using TrueDotBin.CosmosUtils.Graphics;

namespace FalaOS.Graphics.Interface
{
    /// <summary>
    /// The graphical shell that FalaOS boots into.
    /// </summary>
    public static class XmbShell
    {
        /// <summary>
        /// Updates the graphical shell's components.
        /// </summary>
        public static void Update()
        {
            WaveRenderer.Update();
        }

        /// <summary>
        /// Renders the graphical shell onto the currently active graphical canvas.
        /// </summary>
        public static void Render()
        {
            var now = DateTime.Now;
            var nowFormatted = now.ToString("dd/MM HH:mm");

            CanvasManager.Clear(Theme.Background);

            WaveRenderer.Render();

            CanvasManager.TextAligned
            (
                nowFormatted,
                Color.White,
                CanvasManager.DesignBounds,
                HorizontalAlignment.Right,
                VerticalAlignment.Top,
                AssetLoader.Fonts.InterRegular
            );
        }
    }
}
