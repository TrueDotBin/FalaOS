using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace FalaOS
{
    /// <summary>
    /// Information about FalaOS.
    /// </summary>
    public static class FalaInformation
    {
        /// <summary>
        /// The current version of FalaOS.
        /// </summary>
        public const string Version = "1.0.0";

        /// <summary>
        /// The developer of FalaOS.
        /// </summary>
        public const string Developer = "true.bin";

        private static Stopwatch _sw = Stopwatch.StartNew();

        /// <summary>
        /// The uptime in a <see cref="TimeSpan"/> since the system started.
        /// </summary>
        public static TimeSpan Uptime => _sw.Elapsed;
    }
}
