using System;
using Engine.Camera;
using Engine.UI.Elements;
using Microsoft.Xna.Framework;

namespace Engine.Entities;

public class Entity2DVisualModel : EntityVisualModel
{
    public readonly UIMLElement UIMLElement;
    private readonly Func<Vector2> _getPosition; 


    public Entity2DVisualModel(UIMLElement uimlElement, Func<bool> isVisibleDelegate, Func<Vector2> getPosition) : base(isVisibleDelegate)
    {
        UIMLElement = uimlElement;
        _getPosition = getPosition;
    }


    public void OnDraw(Camera2D camera, Vector2 globalParentPosition)
    {
        UIMLElement.Draw(camera, globalParentPosition + _getPosition());
    }
}