using System.Drawing;

namespace FalaOS.Graphics.Interface.Theming.Themes
{
    /// <summary>
    /// The default blue FalaOS theme.
    /// </summary>
    public sealed class Blue : Theme
    {
        /// <inheritdoc/>
        public override string Name { get; } = "Blue";

        /// <inheritdoc/>
        public override Color Background { get; } = Color.FromArgb(13, 35, 69);

        /// <inheritdoc/>
        public override Color WaveBack { get; } = Color.FromArgb(36, 84, 166);

        /// <inheritdoc/>
        public override Color Wave { get; } = Color.FromArgb(75, 131, 195);

        /// <inheritdoc/>
        public override Color TextSelected { get; } = Color.White;

        /// <inheritdoc/>
        public override Color TextDim { get; } = Color.FromArgb(170, 190, 215);
        
        /// <inheritdoc/>
        public override Color IconSelected { get; } = Color.White;

        /// <inheritdoc/>
        public override Color DialogBackground { get; } =
            Color.FromArgb(180, 128, 128, 128);

        /// <inheritdoc/>
        public override Color DialogButton { get; } =
            Color.FromArgb(180, 200, 200, 200);
    }
}