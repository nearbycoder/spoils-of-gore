using UnityEngine; using UnityEngine.InputSystem;
namespace Spoils
{
    /// <summary>One place that knows about keyboards, mice, pads and thumbs.</summary>
    public static class Inputs
    {
        public static Vector2 Move, Look; public static bool Dig, DigDown, DigUp, Jump, Use, Sprint, Lift, Chart, Shop, Pause, Back; public static int ToolStep, ToolPick = -1; public static bool Pad, Touching;
        // written by the on-screen controls
        public static Vector2 TouchMove, TouchLook; public static bool TouchDig, TouchJump, TouchUse, TouchLift; static bool wasDig;
        public static bool Mobile => Application.isMobilePlatform || Touching;
        // written by the QA autopilot
        public static bool Fake; public static Vector2 FakeMove; public static bool FakeDig;
        public static float Sens = 1; public static bool InvertY;
        public static void Read(bool playing)
        {
            Move = Look = Vector2.zero; Jump = Use = Sprint = Lift = Chart = Shop = Pause = Back = false; ToolStep = 0; ToolPick = -1; bool dig = false; var k = Keyboard.current; var m = Mouse.current; var g = Gamepad.current;
            if (k != null)
            {
                Move = new Vector2((k.dKey.isPressed || k.rightArrowKey.isPressed ? 1 : 0) - (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1 : 0), (k.wKey.isPressed || k.upArrowKey.isPressed ? 1 : 0) - (k.sKey.isPressed || k.downArrowKey.isPressed ? 1 : 0));
                Jump = k.spaceKey.wasPressedThisFrame; Use = k.eKey.wasPressedThisFrame; Sprint = k.leftShiftKey.isPressed; Lift = k.qKey.wasPressedThisFrame; Chart = k.tabKey.wasPressedThisFrame || k.cKey.wasPressedThisFrame; Shop = k.bKey.wasPressedThisFrame; Pause = k.escapeKey.wasPressedThisFrame || k.pKey.wasPressedThisFrame; Back = k.escapeKey.wasPressedThisFrame;
                for (int i = 0; i < 9; i++) if (k[Key.Digit1 + i].wasPressedThisFrame) ToolPick = i; if (k.anyKey.wasPressedThisFrame) Pad = false; if (k.fKey.isPressed) dig = true;
            }
            if (m != null && playing && Cursor.lockState == CursorLockMode.Locked)
            {
                Look = m.delta.ReadValue() * .085f * Sens; dig |= m.leftButton.isPressed; float w = m.scroll.ReadValue().y; if (w > .1f) ToolStep = -1; else if (w < -.1f) ToolStep = 1; if (Look.sqrMagnitude > 0) Pad = false;
            }
            if (g != null)
            {
                var l = g.leftStick.ReadValue(); var r = g.rightStick.ReadValue(); if (l.magnitude > .15f || r.magnitude > .15f || g.buttonSouth.isPressed || g.rightTrigger.isPressed) Pad = true;
                if (l.magnitude > .15f) Move += l; if (r.magnitude > .12f) Look += r * r.magnitude * 170 * Time.unscaledDeltaTime * Sens; dig |= g.rightTrigger.ReadValue() > .35f; Jump |= g.buttonSouth.wasPressedThisFrame; Use |= g.buttonWest.wasPressedThisFrame; Lift |= g.buttonNorth.wasPressedThisFrame; Back |= g.buttonEast.wasPressedThisFrame;
                Sprint |= g.leftStickButton.isPressed || g.leftTrigger.ReadValue() > .4f; Chart |= g.selectButton.wasPressedThisFrame || g.dpad.up.wasPressedThisFrame; Shop |= g.dpad.down.wasPressedThisFrame; Pause |= g.startButton.wasPressedThisFrame; if (g.leftShoulder.wasPressedThisFrame) ToolStep = -1; if (g.rightShoulder.wasPressedThisFrame) ToolStep = 1;
            }
            Move += TouchMove; Look += TouchLook * Sens; TouchLook = Vector2.zero; dig |= TouchDig; Jump |= TouchJump; Use |= TouchUse; Lift |= TouchLift; TouchJump = TouchUse = TouchLift = false;
            if (Fake) { Move += FakeMove; dig |= FakeDig; }
            if (InvertY) Look.y = -Look.y; Move = Vector2.ClampMagnitude(Move, 1); if (!playing) dig = false; Dig = dig; DigDown = dig && !wasDig; DigUp = !dig && wasDig; wasDig = dig;
        }
        public static string Hint(string kb, string pad, string touch = "") => Mobile ? touch : Pad ? pad : kb;
    }
}
