using UnityEngine.InputSystem;

internal enum MenuCommand { None, Back, Previous, Next, Submit, FirstCard, SecondCard, ThirdCard }

// Read one command per frame. The presenter decides what a command means on this screen.
internal static class MoonlitNavigation
{
    public static MenuCommand Read(string screen)
    {
        var key = Keyboard.current;
        var pad = Gamepad.current;
        if (key?.escapeKey.wasPressedThisFrame == true || pad?.buttonEast.wasPressedThisFrame == true ||
            pad?.startButton.wasPressedThisFrame == true) return MenuCommand.Back;
        if (screen == "playing") return MenuCommand.None;
        if (screen == "upgrade" && key != null)
        {
            if (key.digit1Key.wasPressedThisFrame) return MenuCommand.FirstCard;
            if (key.digit2Key.wasPressedThisFrame) return MenuCommand.SecondCard;
            if (key.digit3Key.wasPressedThisFrame) return MenuCommand.ThirdCard;
        }
        if (key?.enterKey.wasPressedThisFrame == true || key?.spaceKey.wasPressedThisFrame == true ||
            pad?.buttonSouth.wasPressedThisFrame == true) return MenuCommand.Submit;
        if (key?.tabKey.wasPressedThisFrame == true)
            return key.shiftKey.isPressed ? MenuCommand.Previous : MenuCommand.Next;
        if (key?.leftArrowKey.wasPressedThisFrame == true || key?.upArrowKey.wasPressedThisFrame == true ||
            pad?.dpad.up.wasPressedThisFrame == true || pad?.dpad.left.wasPressedThisFrame == true)
            return MenuCommand.Previous;
        if (key?.rightArrowKey.wasPressedThisFrame == true || key?.downArrowKey.wasPressedThisFrame == true ||
            pad?.dpad.down.wasPressedThisFrame == true || pad?.dpad.right.wasPressedThisFrame == true)
            return MenuCommand.Next;
        return MenuCommand.None;
    }
}
