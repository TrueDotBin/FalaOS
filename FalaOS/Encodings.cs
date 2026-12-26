using System;
using System.Collections.Generic;
using System.Text;

namespace FalaOS
{
    /// <summary>
    /// Glibal encoding instances for writing to or reading from files.
    /// </summary>
    public static class Encodings
    {
        /// <summary>
        /// The UTF-8 encoding, without the byte order mask.
        /// </summary>
        public static readonly UTF8Encoding Utf8NoBom = new(false);
    }
}
