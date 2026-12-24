using FalaOS.FileSystem;
using System;
using TrueDotBin.CosmosUtils.Logging;
using Sys = Cosmos.Kernel.System;

namespace FalaOS
{
    /// <summary>
    /// Main kernel class.
    /// </summary>
    public class Kernel : Sys.Kernel
    {
        protected override void BeforeRun()
        {
            if (!FileSystemSetup.Initialize())
            {
                Logger.Global.Log(LogLevel.Error, "File system initialization failed");
                return;
            }

            Console.WriteLine("FalaOS booted successfully");
        }

        protected override void Run()
        {
            
        }
    }
}
