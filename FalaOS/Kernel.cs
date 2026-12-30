using Cosmos.Kernel.System.Graphics;
using FalaOS.Assets;
using FalaOS.Audio;
using FalaOS.Config;
using FalaOS.FileSystem;
using FalaOS.Graphics;
using FalaOS.Graphics.Interface;
using FalaOS.Graphics.Interface.Animation;
using FalaOS.Graphics.Interface.Xmb;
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

                Stop();
                return;
            }

            if (!AssetLoader.Load())
            {
                Logger.Global.Log(LogLevel.Error, "Asset initialization failed");

                Stop();
                return;
            }

            if (!SystemConfig.Load(BasePaths.ConfigFilePath))
            {
                Logger.Global.Log(LogLevel.Error, "Config load failed");

                Stop();
                return;
            }

            SystemState.BootCount++;

            var canvas = Canvas.GetFullScreen();
            CanvasManager.Initialize(canvas);

            AudioPlayer.TryStartPlayback(AssetLoader.Audio.Startup, out var _, true);
        }

        protected override void Run()
        {
            AnimationManager.Update();
            TweenManager.Update();
            WallpaperRenderer.Update();

            if (StartupScreen.Finished)
            {
                XmbShell.Update();
                XmbShell.Render();
            }
            else
            {
                StartupScreen.Update();
                StartupScreen.Render();
            }

            CanvasManager.Display();
        }

        protected override void AfterRun()
        {
            if (!SystemConfig.Save(BasePaths.ConfigFilePath))
                Logger.Global.Log(LogLevel.Error, "Failed to save config to file");

            if (!SystemState.Save(BasePaths.StateFilePath))
                Logger.Global.Log(LogLevel.Error, "Failed to save state to file");
        }
    }
}
