using FalaOS.Assets;
using FalaOS.Audio;
using System;
using System.Collections.Generic;
using System.Text;

namespace FalaOS.Graphics.Interface.Xmb
{
    /// <summary>
    /// Built-in sounds of the XMB interface.
    /// </summary>
    public static class XmbAudio
    {
        /// <summary>
        /// Plays the UI selection sound.
        /// </summary>
        public static void PlaySelectSound()
            => AudioPlayer.TryStartPlayback(AssetLoader.Audio.Select, out var _, true);
    }
}
