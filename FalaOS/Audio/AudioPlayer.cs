using Cosmos.Kernel.System.Audio;
using System;
using System.Collections.Generic;
using System.Text;

namespace FalaOS.Audio
{
    /// <summary>
    /// Plays an audio file.
    /// </summary>
    public static class AudioPlayer
    {
        private static AudioPlayback? _current;

        /// <summary>
        /// Plays a sound from raw bytes in the background.
        /// </summary>
        /// <param name="audio">The raw bytes of the sound.</param>
        /// <param name="playback">The playback object.</param>
        /// <param name="stopPrevious">Whether the previous playback should be stopped.</param>
        /// <returns>Whether the playback has started successfully.</returns>
        public static bool TryStartPlayback(byte[] audio, out AudioPlayback? playback, bool stopPrevious = false)
        {
            if (stopPrevious && _current is { State: AudioPlaybackState.Playing })
                _current.Stop();
            
            var stream = MemoryAudioStream.FromWave(audio);
            var playbackResult = AudioManager.TryStartPlayback(stream, null, out playback);

            _current = playback;
            return playbackResult;
        }

        /// <summary>
        /// Plays a sound from raw bytes.
        /// </summary>
        /// <param name="audio">The raw bytes of the sound.</param>
        /// <param name="stopPrevious">Whether the previous playback should be stopped.</param>
        /// <returns>Whether the playback has started successfully.</returns>
        public static bool Play(byte[] audio, bool stopPrevious = false)
        {
            if (stopPrevious && _current is { State: AudioPlaybackState.Playing })
                _current.Stop();

            var stream = MemoryAudioStream.FromWave(audio);
            return AudioManager.Play(stream);
        }

        /// <summary>
        /// Plays an audio file in the background.
        /// </summary>
        /// <param name="path">The path of the audio file.</param>
        /// <param name="playback">The playback object.</param>
        /// <param name="stopPrevious">Whether the previous playback should be stopped.</param>
        /// <returns>Whether the playback has started successfully.</returns>
        public static bool TryStartPlayback(string path, out AudioPlayback? playback, bool stopPrevious = false)
            => TryStartPlayback(File.ReadAllBytes(path), out playback, stopPrevious);

        /// <summary>
        /// Plays an audio file.
        /// </summary>
        /// <param name="path">The path of the audio file.</param>
        /// <param name="stopPrevious">Whether the previous playback should be stopped.</param>
        /// <returns>Whether the playback has started successfully.</returns>
        public static bool Playback(string path, bool stopPrevious = false)
            => Play(File.ReadAllBytes(path), stopPrevious);
    }
}
