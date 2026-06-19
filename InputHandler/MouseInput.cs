namespace Engine.InputHandler;

public class MouseInput: IInput
{
    public readonly MouseKeys Key;


    public MouseInput(MouseKeys key)
    {
        Key = key;
    }
}


public enum MouseKeys
{
    LeftButton, MiddleButton, RightButton, XButton1, XButton2,
    ScrollUp, ScrollDown
}