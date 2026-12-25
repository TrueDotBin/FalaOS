using Cosmos.Kernel.System.Graphics.Fonts;
using FalaOS.Assets;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace FalaOS.Graphics.Interface.Xmb.Screens
{
    public class TestScreen : IXmbScreen
    {
        public void Render()
        {
            CanvasManager.Clear(Color.Black);
            CanvasManager.Text("Hello, FalaOS!", Color.White, 10, 10, AssetLoader.Fonts.InterRegular, 8);
        }
    }
}
