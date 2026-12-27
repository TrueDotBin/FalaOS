using Cosmos.Kernel.System.Graphics;
using FalaOS.Config;
using FalaOS.FileSystem;
using TrueDotBin.CosmosUtils.Logging;

namespace FalaOS.Power
{
    /// <summary>
    /// Safely (i.e., saves configuration to disk) shuts down/reboots the system.
    /// </summary>
    public static class PowerManager
    {
        private static void PrePower()
        {
            Canvas.DisableFullScreen();

            if (!SystemConfig.Save(BasePaths.ConfigFilePath))
                Logger.Global.Log(LogLevel.Error, "Failed to save configuration to file");

            if (!SystemState.Save(BasePaths.StateFilePath))
                Logger.Global.Log(LogLevel.Error, "Failed to save state to file");
        }

        /// <summary>
        /// Turns off the device.
        /// </summary>
        public static void Shutdown()
        {
            PrePower();
            Cosmos.Kernel.System.Power.Shutdown();
        }

        /// <summary>
        /// Turns off the device, and then turns it back on.
        /// </summary>
        public static void Reboot()
        {
            PrePower();
            Cosmos.Kernel.System.Power.Reboot();
        }
    }
}
