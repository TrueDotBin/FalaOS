using Cosmos.Kernel.System.FileSystem;
using Cosmos.Kernel.System.Input;
using FalaOS.Assets;
using FalaOS.Config;
using FalaOS.FileSystem;
using FalaOS.Graphics.Interface.Animation;
using FalaOS.Graphics.Interface.Theming;
using FalaOS.Graphics.Interface.Xmb.Screens;
using FalaOS.Input;
using FalaOS.Power;
using FalaOS.Utils;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using TrueDotBin.CosmosUtils.Graphics;

namespace FalaOS.Graphics.Interface.Xmb
{
    /// <summary>
    /// The graphical shell that FalaOS boots into.
    /// </summary>
    public static class XmbShell
    {
        private static readonly List<XmbCategory> _categories =
        [
            new XmbCategory("Settings", AssetLoader.Icons.Categories.Settings,
            [
                new XmbItem("System Settings", AssetLoader.Icons.Items.SystemSettings, () =>
                {
                    var info = new XmbSubmenuScreen(AssetLoader.Icons.Items.SystemSettings,
                    [
                        new XmbSubmenuScreen.Option("Time Format", SystemConfig.Use24HourClock ? "24-Hour" : "12-Hour",
                            onAdjust: (_) =>
                        {
                            SystemConfig.Use24HourClock = !SystemConfig.Use24HourClock;
                            return SystemConfig.Use24HourClock ? "24-Hour" : "12-Hour";
                        }),

                        new XmbSubmenuScreen.Option("Wallpaper Mode", Enum.GetName(WallpaperRenderer.Mode),
                            onAdjust: (right) =>
                        {
                            var values = Enum.GetValues<WallpaperMode>();

                            var index = (int)WallpaperRenderer.Mode;

                            var count = values.Length;
                            var newIndex = right
                                ? (index + 1) % count
                                : (index - 1 + count) % count;

                            var newMode = (WallpaperMode)newIndex;

                            if (newMode == WallpaperMode.Photo && string.IsNullOrEmpty(WallpaperRenderer.WallpaperPath))
                            {
                                XmbDialogManager.Open("There is no wallpaper set. " +
                                    "Go to [Photo], open an image and then " +
                                    "select [Set as Wallpaper] from the control " +
                                    "panel to save the image for use as wallpaper.");

                                return null;
                            }

                            WallpaperRenderer.Mode = newMode;
                            return Enum.GetName(WallpaperRenderer.Mode);
                        }),

                        new XmbSubmenuScreen.Option("Theme", ThemeManager.Current.Name,
                            onAdjust: (right) =>
                        {
                            var index = ThemeManager.Themes.IndexOf(ThemeManager.Current);
                            var count = ThemeManager.Themes.Count;
                            var newIndex = right
                                ? (index + 1) % count
                                : (index - 1 + count) % count;

                            ThemeManager.Current = ThemeManager.Themes[newIndex];
                            return ThemeManager.Current.Name;
                        })
                    ]);

                    SwitchTo(info);
                }),

                new XmbItem("About", AssetLoader.Icons.Items.Info, () =>
                {
                    var canvas = CanvasManager.Canvas!;

                    var info = new XmbSubmenuScreen(AssetLoader.Icons.Items.Info,
                    [
                        new XmbSubmenuScreen.Option("Version", FalaInformation.Version),
                        new XmbSubmenuScreen.Option("Developer", FalaInformation.Developer),
                        new XmbSubmenuScreen.Option("Cosmos Version", Kernel.VersionString),
                        new XmbSubmenuScreen.Option("Mounted At", Mounts.Root),
                        new XmbSubmenuScreen.Option("Mount Count", VfsManager.Mounts.Count.ToString()),
                        new XmbSubmenuScreen.Option("Resolution", $"{canvas.Width}x{canvas.Height}"),
                        new XmbSubmenuScreen.Option("Boot Count", SystemState.BootCount.ToString()),
                        new XmbSubmenuScreen.Option("Uptime", onRefresh: () =>
                        {
                            var uptime = FalaInformation.Uptime;
                            return $"{uptime.Hours:00}h {uptime.Minutes:00}m {uptime.Seconds:00}s";
                        })
                    ]);

                    SwitchTo(info);
                }),

                new XmbItem("Power Off", AssetLoader.Icons.Items.PowerOff, () =>
                {
                    var yesButton = new XmbDialogButton("Yes", () => PowerManager.Shutdown());

                    XmbDialogManager.Open("Power off now?", yesButton, XmbDialogButton.No);
                }),

                new XmbItem("Restart", AssetLoader.Icons.Items.Restart, () =>
                {
                    var yesButton = new XmbDialogButton("Yes", () => PowerManager.Reboot());

                    XmbDialogManager.Open("Restart now?", yesButton, XmbDialogButton.No);
                })
            ]),

            new XmbCategory("Photo", AssetLoader.Icons.Categories.Photo,
            [
                new XmbItem("Memory Stick", AssetLoader.Icons.Items.MemoryStick, () =>
                {
                    var browser = new FileBrowserScreen(AssetLoader.Icons.Items.MemoryStick, BasePaths.PhotosPath, (p) =>
                    {
                        var viewer = new PhotoViewerScreen(p);
                        SwitchTo(viewer);
                    }, ".bmp", ".png");

                    SwitchTo(browser);
                })
            ]),

            new XmbCategory("File", AssetLoader.Icons.Categories.File,
            [
                new XmbItem("Text Viewer", AssetLoader.Icons.Items.MemoryStick, () =>
                {
                    var browser = new FileBrowserScreen(AssetLoader.Icons.Items.MemoryStick, BasePaths.DocumentsPath, (p) =>
                    {
                        var viewer =  new TextViewerScreen(p);
                        SwitchTo(viewer);
                    }, ".txt", ".cfg");

                    SwitchTo(browser);
                })
            ]),
        ];

        private static int _categoryIndex = 0;
        private static int _itemIndex = 0;

        private static float _categoryDisplayIndex;
        private static float _itemDisplayIndex;

        private static Tween? _categorySlide;
        private static Tween? _itemSlide;

        private static IXmbScreen? _currentScreen;

        private static void DrawCategoryRow()
        {
            const int IconSize = 28;
            const int Gap = 18;
            const int Margin = 30;
            const int FontSize = 8;
            const int LabelMargin = 5;

            for (int i = 0; i < _categories.Count; i++)
            {
                var offset = CommonUtils.CalculateOffset(i, _categoryDisplayIndex);
                var cx = Margin + offset * (IconSize + Gap);
                var x = (int)(cx - (IconSize / 2));

                var selected = CommonUtils.DetermineSelected(i, _categoryIndex);
                var category = _categories[i];

                if (x + IconSize < 0 || x > CanvasManager.DesignWidth)
                    continue;

                var size = selected ? IconSize + 10 : IconSize;

                if (category.Icon is null)
                    CanvasManager.FillRect(selected ? ThemeManager.IconSelected : Color.Black, x, Margin, size, size);
                else
                    CanvasManager.Image(category.Icon, x, Margin, size, size);

                if (selected)
                {
                    var font = AssetLoader.Fonts.InterBold;
                    var textRect = new Rectangle(x, Margin, size, size + LabelMargin + font.GetLineHeight(FontSize));

                    CanvasManager.TextAligned(category.Label, selected ? ThemeManager.TextSelected : ThemeManager.TextDim, textRect, HorizontalAlignment.Center,
                        VerticalAlignment.Bottom, font, FontSize);
                }
            }
        }

        private static void UpdateTween()
        {
            if (_categorySlide is not null)
                TweenManager.Complete(_categorySlide);

            if (_itemSlide is not null)
                TweenManager.Complete(_itemSlide);

            _categorySlide = TweenManager.Add(new(_categoryDisplayIndex, _categoryIndex, 0.15f, v => _categoryDisplayIndex = v, Easing.EaseOut));
            _itemSlide = TweenManager.Add(new(_itemDisplayIndex, _itemIndex, 0.15f, v => _itemDisplayIndex = v, Easing.EaseOut));
        }

        private static void DrawOptionColumn()
        {
            const int X = 25;
            const int StartY = 110;
            const int StepY = 26;
            const int IconSize = 24;
            const int LabelMargin = 10;
            const int FontSize = 14;
            const int ItemHeight = 24;

            var items = _categories[_categoryIndex].Items;

            for (int i = 0; i < items.Count; i++)
            {
                var item = items[i];

                var offset = CommonUtils.CalculateOffset(i, _itemDisplayIndex);
                var y = (int)(StartY + offset * StepY - ItemHeight / 2);
                var selected = CommonUtils.DetermineSelected(i, _itemIndex);

                var alpha = CommonUtils.CalculateAlpha(offset);

                if (item.Icon is null)
                    CanvasManager.FillRect(selected ? ThemeManager.IconSelected : Color.FromArgb(alpha, Color.Black),
                        X, y, IconSize, IconSize);
                else
                    CanvasManager.Image(item.Icon, X, y, IconSize, IconSize, (byte)alpha);

                if (selected)
                {
                    var font = AssetLoader.Fonts.InterBold;
                    var textRect = new Rectangle(X + IconSize + LabelMargin, y, IconSize, IconSize);

                    CanvasManager.TextAligned(item.Label, selected ? ThemeManager.TextSelected : Color.FromArgb(alpha, ThemeManager.TextDim),
                        textRect, HorizontalAlignment.Left,
                        VerticalAlignment.Center, font, FontSize);
                }
            }
        }

        private static void UpdateXmb(InputAction action)
        {
            switch (action)
            {
                case InputAction.Left:
                    if (_categoryIndex > 0)
                    {
                        _categoryIndex--;
                        _itemIndex = 0;
                        UpdateTween();

                        XmbAudio.PlaySelectSound();
                    }

                    break;

                case InputAction.Right:
                    if (_categoryIndex < _categories.Count - 1)
                    {
                        _categoryIndex++;
                        _itemIndex = 0;
                        UpdateTween();

                        XmbAudio.PlaySelectSound();
                    }

                    break;

                case InputAction.Up:
                    if (_itemIndex > 0)
                    {
                        _itemIndex--;
                        UpdateTween();

                        XmbAudio.PlaySelectSound();
                    }

                    break;

                case InputAction.Down:
                    if (_itemIndex < _categories[_categoryIndex].Items.Count - 1)
                    {
                        _itemIndex++;
                        UpdateTween();

                        XmbAudio.PlaySelectSound();
                    }

                    break;

                case InputAction.Confirm:
                    _categories[_categoryIndex].Items[_itemIndex].Activated?.Invoke();
                    break;
            }
        }

        private static void RenderXmb()
        {
            var now = DateTime.Now;
            var nowFormatted = SystemConfig.Use24HourClock ? now.ToString("dd/MM HH:mm") : now.ToString("dd/MM hh:mm tt");

            CanvasManager.Clear(ThemeManager.Background);

            WallpaperRenderer.Render();

            CanvasManager.TextAligned
            (
                nowFormatted,
                Color.White,
                CanvasManager.DesignBounds,
                HorizontalAlignment.Right,
                VerticalAlignment.Top,
                AssetLoader.Fonts.InterRegular
            );

            CanvasManager.TextAligned
            (
                "Left/Right - Change category selection | Up/Down - Change item selection | " +
                "Enter - Open | Esc - Close current screen",
                Color.FromArgb(128, Color.White),
                CanvasManager.DesignBounds,
                HorizontalAlignment.Left,
                VerticalAlignment.Bottom,
                AssetLoader.Fonts.InterRegular,
                8
            );

            DrawOptionColumn();
            DrawCategoryRow();
        }

        /// <summary>
        /// Updates the graphical shell's components, or the current <see cref="IXmbScreen"/>.
        /// </summary>
        public static void Update()
        {
            if (!InputRouter.TryPoll(out var action))
            {
                UpdateXmb(InputAction.None);
                _currentScreen?.Update(InputAction.None);

                return;
            }

            if (!XmbDialogManager.IsAnyDialogOpen)
                if (_currentScreen is null)
                    UpdateXmb(action);
                else
                    _currentScreen.Update(action);
            else
                XmbDialogManager.Update(action);
        }

        /// <summary>
        /// Renders the graphical shell (or the current <see cref="IXmbScreen"/>) onto the currently active graphical canvas.
        /// </summary>
        public static void Render()
        {
            if (_currentScreen is null)
                RenderXmb();
            else
            {
                CanvasManager.Clear(ThemeManager.Background);
                _currentScreen.Render();
            }

            if (XmbDialogManager.IsAnyDialogOpen)
                XmbDialogManager.Render();
        }

        /// <summary>
        /// Switches the current <see cref="IXmbScreen"/> to the provided <paramref name="screen"/>.
        /// </summary>
        /// <param name="screen">The screen to switch to.</param>
        public static void SwitchTo(IXmbScreen screen)
        {
            _currentScreen = screen;
            screen.Open();
        }

        /// <summary>
        /// Closes the current <see cref="IXmbScreen"/> and goes back to XMB.
        /// </summary>
        public static void Exit()
        {
            _currentScreen?.Exit();
            _currentScreen = null;
        }
    }
}
