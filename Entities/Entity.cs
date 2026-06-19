using System.Collections.Generic;
using Engine.Camera;
using Microsoft.Xna.Framework;

namespace Engine.Entities;

public abstract class Entity
{
    public readonly List<EntityVisualModel> VisualModels = [];
    public readonly List<Entity> Children = [];


    public Entity(EntityVisualModel visualModel = null)
    {
        if (visualModel != null)
        {
            VisualModels.Add(visualModel);
        }
    }


    public Entity(IEnumerable<EntityVisualModel> visualModels)
    {
        if (visualModels != null)
        {
            VisualModels.AddRange(visualModels);
        }
    }
    
    
    public virtual void OnDraw(Camera2D camera, Vector2 globalParentPosition)
    {
    }
    
    
    public void Draw(Camera2D camera, Vector2 globalParentPosition)
    {
        OnDraw(camera, globalParentPosition);
        foreach (Entity child in Children)
        {
            child.Draw(camera, globalParentPosition);
        }
    }


    public virtual void OnUpdate(int deltaInMs)
    {
    }


    public void Update(int deltaInMs)
    {
        OnUpdate(deltaInMs);
        foreach (Entity child in Children)
        {
            child.Update(deltaInMs);
        }
    }
}