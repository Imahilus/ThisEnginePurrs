using System.Collections.Generic;

namespace Engine.InputHandler;

public class InputMapping
{
    public readonly List<IInput> Inputs;
    public readonly string Action;


    public InputMapping(List<IInput> inputs, string action)
    {
        Inputs = inputs;
        Action = action;
    }
}