using System.Collections.Generic;
using Engine.Camera;
using Engine.Core.Properties;
using Engine.InputHandler;
using Microsoft.Xna.Framework;

namespace Engine.Core;

public interface IEngineObject
{
    public List<Property> GetPropertyDefinitions();
    
    public List<IEngineObject> GetChildren();


    public void OnDraw(Camera2D camera, Vector2 globalParentPosition)
    {
    }
    
    
    public void Draw(Camera2D camera, Vector2 globalParentPosition)
    {
        OnDraw(camera, globalParentPosition);
        foreach (IEngineObject child in GetChildren())
        {
            child.Draw(camera, globalParentPosition);
        }
    }
    
    
    public void OnUpdate(int deltaInMs);


    public void Update(int deltaInMs)
    {
        OnUpdate(deltaInMs);
        foreach (IEngineObject child in GetChildren())
        {
            child.Update(deltaInMs);
        }
    }


    public bool OnInputEvent(InputEvent inputEvent);


    public bool ProcessInputEvent(InputEvent inputEvent)
    {
        if (OnInputEvent(inputEvent))
        {
            return true;
        }
        foreach (IEngineObject child in GetChildren())
        {
            if (child.ProcessInputEvent(inputEvent))
            {
                return true;
            }
        }

        return false;
    }
}