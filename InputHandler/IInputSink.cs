using System.Collections.Immutable;
using Microsoft.Xna.Framework.Input;

namespace Engine.InputHandler;

public interface IInputSink
{
    
    public void UpdateInput(ImmutableArray<Keys> keyboardKeysList, ImmutableArray<MouseKeys> mouseKeysList);
    
    
    public void OnLoseFocus();
}