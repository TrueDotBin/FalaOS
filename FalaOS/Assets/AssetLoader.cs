using Cosmos.Kernel.System.Graphics.Fonts;
using System;
using System.Collections.Generic;
using System.Text;
using TrueDotBin.CosmosUtils.Logging;
using TrueDotBin.CosmosUtils.Resources;

namespace FalaOS.Assets
{
    /// <summary>
    /// Loads all of the assets required by FalaOS.
    /// </summary>
    public static class AssetLoader
    {
        /// <summary>
        /// Each font used in the UI.
        /// </summary>
        public static class Fonts
        {
            /// <summary>
            /// The regular variant of the Inter font.
            /// </summary>
            public static TrueTypeFont InterRegular { get; internal set; }

            /// <summary>
            /// The bold variant of the Inter font.
            /// </summary>
            public static TrueTypeFont InterBold { get; internal set; }
        }

        /// <summary>
        /// Loads all of the assets.
        /// </summary>
        public static bool Load()
        {
            var asm = typeof(AssetLoader).Assembly;

            if (!EmbeddedResourceLoader.TryLoadResource("FalaOS.Resources.Fonts.InterRegular.ttf", asm, out var interRegBytes))
            {
                Logger.Global.Log(LogLevel.Error, $"Failed to load Inter Regular font");
                return false;
            }

            if (!EmbeddedResourceLoader.TryLoadResource("FalaOS.Resources.Fonts.InterBold.ttf", asm, out var interBoldBytes))
            {
                Logger.Global.Log(LogLevel.Error, $"Failed to load Inter Bold font");
                return false;
            }

            Fonts.InterRegular = new(interRegBytes);
            Fonts.InterBold = new(interBoldBytes);

            return true;
        }
    }
}
