using FalaOS.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace FalaOS.Graphics.Interface.Xmb
{
    /// <summary>
    /// Holds all current dialogs.
    /// </summary>
    public static class XmbDialogManager
    {
        private static List<XmbDialog> _dialogs = [];

        /// <summary>
        /// Whether a dialog is open.
        /// </summary>
        public static bool IsAnyDialogOpen => _dialogs.Count > 0;

        /// <summary>
        /// Opens a new dialog.
        /// </summary>
        public static void Open(string content, params XmbDialogButton[] buttons)
        {
            var dialog = new XmbDialog(content);

            foreach (var button in buttons)
                dialog.AddButton(button.Label, button.OnConfirm);

            _dialogs.Add(dialog);
        }

        /// <summary>
        /// Calls <see cref="XmbDialog.Update"/> on every dialog.
        /// </summary>
        public static void Update(InputAction action)
        {
            foreach (var dialog in _dialogs.ToList())
            {
                dialog.Update(action);

                if (dialog.IsClosing)
                    _dialogs.Remove(dialog);
            }
        }

        /// <summary>
        /// Calls <see cref="XmbDialog.Render"/> on every dialog.
        /// </summary>
        public static void Render()
        {
            foreach (var dialog in _dialogs.ToList())
            {
                dialog.Render();
            }
        }
    }
}
