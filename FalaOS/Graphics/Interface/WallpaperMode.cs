using System;
using System.Collections.Generic;
using System.Text;

namespace FalaOS.Graphics.Interface
{
    /// <summary>
    /// Which wallpaper the <see cref="WallpaperRenderer"/> uses.
    /// </summary>
    public enum WallpaperMode
    {
        /// <summary>
        /// The background is a wave, rendered via the <see cref="WaveRenderer"/>.
        /// </summary>
        Wave,

        /// <summary>
        /// The background is a photo, specified by the user.
        /// </summary>
        Photo,

        /// <summary>
        /// The background is blank.
        /// </summary>
        None
    }
}
