using System.Drawing;

namespace FalaOS.Graphics.Interface.Theming.Themes
{
    /// <summary>
    /// The gray FalaOS theme.
    /// </summary>
    public sealed class Gray : Theme
    {
        /// <inheritdoc/>
        public override string Name { get; } = "Gray";

        /// <inheritdoc/>
        public override Color Background { get; } = Color.FromArgb(16, 16, 16);

        /// <inheritdoc/>
        public override Color WaveBack { get; } = Color.FromArgb(48, 48, 48);

        /// <inheritdoc/>
        public override Color Wave { get; } = Color.FromArgb(96, 96, 96);

        /// <inheritdoc/>
        public override Color TextSelected { get; } = Color.White;

        /// <inheritdoc/>
        public override Color TextDim { get; } = Color.FromArgb(180, 180, 180);
        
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