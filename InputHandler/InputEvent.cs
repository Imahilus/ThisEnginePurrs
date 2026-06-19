using Microsoft.Xna.Framework;

namespace Engine.InputHandler;

public class InputEvent
{
    public enum StandardInputEvents
    {
        EXIT
    }
    
    public readonly string Action;
    public readonly bool Pressed;


    public InputEvent(string action, bool pressed)
    {
        Action = action;
        Pressed = pressed;
    }
}