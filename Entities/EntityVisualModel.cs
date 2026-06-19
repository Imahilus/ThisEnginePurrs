using System;

namespace Engine.Entities;

public abstract class EntityVisualModel
{
    private Func<bool> _isVisibleDelegate;


    protected EntityVisualModel(Func<bool> isVisibleDelegate)
    {
        _isVisibleDelegate = isVisibleDelegate;
    }


    public bool ShouldDraw()
    {
        return _isVisibleDelegate();
    }


    public virtual void Update(int deltaInMs)
    {
    }
}