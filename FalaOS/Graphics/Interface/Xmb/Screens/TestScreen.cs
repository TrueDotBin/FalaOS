using Cosmos.Kernel.System.Graphics.Fonts;
using Cosmos.Kernel.System.Input;
using FalaOS.Assets;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace FalaOS.Graphics.Interface.Xmb.Screens
{
    public class TestScreen : IXmbScreen
    {
        public void Update()
        {
            if (!KeyboardManager.TryReadKey(out var key))
                return;

            switch (key.Key)
            {
                case Key.Escape:
                    XmbShell.Exit();
                    break;
            }
        }

        public void Render()
        {
            CanvasManager.Text("Hello, FalaOS!", Color.White, 10, 10, AssetLoader.Fonts.InterRegular, 8);
        }
    }
}
