// SPDX-License-Identifier: BSD-2-Clause
// MobileUO: ported from TazUO

using System.Collections.Generic;
using ClassicUO.Game.Scenes;
using ClassicUO.Game.UI.Controls;
using ClassicUO.Game.UI.Gumps;
using ClassicUO.Input;
using ClassicUO.Utility.Logging;

namespace ClassicUO.Network.Helpers
{
    internal static class GumpHelpers
    {
        /// <summary>
        /// Validates the fields the Button list constructor reads before constructing it, so a
        /// malformed server gump button cannot throw due to missing or invalid numeric fields.
        /// The graphic fields are lenient (see UInt16Converter.Parse) and only need to be present.
        /// </summary>
        public static bool TryCreateButton(List<string> parts, out Button button)
        {
            button = null;

            if (parts.Count < 5
                || !int.TryParse(parts[1], out _)
                || !int.TryParse(parts[2], out _)
                || (parts.Count >= 6 && !int.TryParse(parts[5], out _))
                || (parts.Count >= 7 && !int.TryParse(parts[6], out _))
                || (parts.Count >= 8 && !int.TryParse(parts[7], out _)))
            {
                Log.Warn($"Invalid gump button command: \"{parts[0]}\"");

                return false;
            }

            button = new Button(parts);

            return true;
        }

        private static ButtonAction ToButtonAction(int action) =>
            action == 0 ? ButtonAction.SwitchPage : ButtonAction.Activate;

        /// <summary>
        /// Builds a HitBoxButton from a {hitbox x y width height action param buttonID} command.
        /// </summary>
        public static bool TryCreateHitBoxButton(List<string> parts, out HitBoxButton hitBox)
        {
            hitBox = null;

            if (parts.Count < 8
                || !int.TryParse(parts[1], out int x)
                || !int.TryParse(parts[2], out int y)
                || !int.TryParse(parts[3], out int width)
                || !int.TryParse(parts[4], out int height)
                || !int.TryParse(parts[5], out int action)
                || !int.TryParse(parts[6], out int param)
                || !int.TryParse(parts[7], out int buttonID))
            {
                Log.Warn($"Invalid gump hitbox command: \"{parts[0]}\"");

                return false;
            }

            hitBox = new HitBoxButton(x, y, width, height, buttonID, ToButtonAction(action), param);

            return true;
        }

        /// <summary>
        /// Parses an {onclick buttonID type param} command.
        /// </summary>
        private static bool TryParseOnClick(
            List<string> parts,
            out int buttonID,
            out ButtonAction action,
            out int param
        )
        {
            buttonID = 0;
            action = ButtonAction.Activate;
            param = 0;

            if (parts.Count < 4
                || !int.TryParse(parts[1], out buttonID)
                || !int.TryParse(parts[2], out int type)
                || !int.TryParse(parts[3], out param))
            {
                Log.Warn($"Invalid gump onclick command: \"{parts[0]}\"");

                return false;
            }

            action = ToButtonAction(type);

            return true;
        }

        public static void ApplyOnClick(Gump gump, List<string> parts)
        {
            // MobileUO: Skip the injected close button and disposed controls from a previous layout.
            for (int i = gump.Children.Count - 1; i >= 0; i--)
            {
                Control target = gump.Children[i];

                if (!target.IsDisposed && !target.IsMobileCloseButton())
                {
                    if (TryParseOnClick(parts, out int buttonID, out ButtonAction action, out int param))
                    {
                        ApplyOnClick(gump, target, buttonID, action, param);
                    }

                    break;
                }
            }
        }

        /// <summary>
        /// Makes a control behave as a button, on top of whatever the control already does.
        /// </summary>
        private static void ApplyOnClick(Gump gump, Control target, int buttonID, ButtonAction action, int param)
        {
            target.AcceptMouseInput = true;
            RaiseClickPriority(target);

            target.MouseUp += (_, e) =>
            {
                // Ignore a press released away from the control, just like Button.
                if (e.Button != MouseButtonType.Left || !target.MouseIsOver || gump.IsDisposed)
                {
                    return;
                }

                if (!(Client.Game.Scene is GameScene))
                {
                    return;
                }

                switch (action)
                {
                    case ButtonAction.SwitchPage:
                        gump.ChangePage(param);

                        break;

                    case ButtonAction.Activate:
                        gump.OnButtonClick(buttonID);

                        break;
                }

                Mouse.LastLeftButtonClickTime = 0;
                Mouse.CancelDoubleClick = true;
            };
        }

        /// <summary>
        /// Raises a control and its interactive descendants to high click priority so interactive
        /// children, such as an HTML control's scrollbar, still win over their parent.
        /// </summary>
        private static void RaiseClickPriority(Control control)
        {
            control.Priority = ClickPriority.High;

            for (int i = 0; i < control.Children.Count; i++)
            {
                Control child = control.Children[i];

                if (child.AcceptMouseInput)
                {
                    RaiseClickPriority(child);
                }
            }
        }
    }
}
