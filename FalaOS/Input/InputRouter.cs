using Cosmos.Kernel.System.Input;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace FalaOS.Input
{
    public static class InputRouter
    {
        private static readonly Dictionary<Key, InputAction> _map = new()
        {
            [Key.UpArrow] = InputAction.Up,
            [Key.DownArrow] = InputAction.Down,
            [Key.LeftArrow] = InputAction.Left,
            [Key.RightArrow] = InputAction.Right,
            [Key.Enter] = InputAction.Confirm,
            [Key.Spacebar] = InputAction.Confirm,
            [Key.Escape] = InputAction.Back,
            [Key.Tab] = InputAction.Menu
        };

        /// <summary>
        /// Polls one key and maps it to an action, or false if unmapped.
        /// </summary>
        public static bool TryPoll(out InputAction action)
        {
            if (!KeyboardManager.TryReadKey(out var key))
            {
                action = InputAction.None;
                return false;
            }

            var result = _map.TryGetValue(key.Key, out var a);
            action = result ? a : InputAction.None;

            return result;
        }
    }
}
