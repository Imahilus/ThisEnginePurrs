using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Engine.Camera;
using Engine.Core;
using Engine.Core.Properties;
using Engine.InputHandler;
using Microsoft.Xna.Framework;

namespace Engine.UI.Elements;

public class Element : IEngineObject
{
    public static readonly Regex PositionRegex = new(@"^\d+,\d+$");


    public Element(UIManager uiManager)
    {
        UIManager = uiManager;
    }


    private enum ElementProperties
    {
        CapturesMouse,
        Position, Visible, Width, Height
    }
    
    
    protected UIManager UIManager = null;
    
    public readonly List<Element> Children = [];
    public Element Parent;
    
    public AbsoluteOrRelativeDimension Width;
    public AbsoluteOrRelativeDimension Height;
    public bool CapturesMouse = false;
    public Vector2 Position = Vector2.Zero;
    public bool Visible = true;


    /**
     * Use this method to return a list of Property instances that define the /additional/ properties this class has compared to its parent.
     * Properties from the parent should be "inherited" by calling the base version of the method, and using AddRange to append your additional properties.
     */
    public virtual List<Property> GetPropertyDefinitions()
    {
        return [
            new Property(ElementProperties.Width.ToString(), false, "The '" + ElementProperties.Width + "' property should be either a whole percentile number like \"100%\" or float.", AbsoluteOrRelativeDimension.IsOfThisType, SetWidth, GetWidthGeneric),
            new Property(ElementProperties.Height.ToString(), false, "The '" + ElementProperties.Height + "' property should be either a whole percentile number like \"100%\" or float.", AbsoluteOrRelativeDimension.IsOfThisType, SetHeight, GetHeightGeneric),
            new Property(ElementProperties.CapturesMouse.ToString(), false, "The '" + ElementProperties.CapturesMouse + "' property takes a boolean value.", value => bool.TryParse(value, out _), SetMouseCapture, GetMouseCapture),
            new Property(ElementProperties.Position.ToString(), false, "The '" + ElementProperties.Position + "' property should be 2 comma separated numbers like: \"100,100\".", value => PositionRegex.IsMatch(value), SetPosition, GetPosition),
            new Property(ElementProperties.Visible.ToString(), false, "The '" + ElementProperties.Visible + "' property takes a boolean value.", value => bool.TryParse(value, out _), SetVisible, GetVisible),
        ];
    }


    public List<IEngineObject> GetChildren()
    {
        return Children.Select(IEngineObject (element) => element).ToList();
    }
    
    
    /**
     * <Summary>
     * This is the main method to override to render an Element.
     * Only override the Draw method if you need to change the logic of determining the parent global position and how
     * the Draw method gets propagated to Child Elements.
     * </Summary>
     */
    public virtual void OnDraw(Camera2D camera, Vector2 globalParentPosition)
    {
    }
    
    
    public virtual void OnUpdate(int deltaInMs)
    {
    }


    public virtual void OnHover(bool isOver)
    {
    }


    public virtual void OnPress(bool isPressed)
    {
    }
    
    
    public virtual void OnLoad()
    {
    }
    
    
    public virtual void OnUnload()
    {
    }
    
    
    /******************************
     * Below is base functionality for all Element instances; this is standard for all classes that inherit Element
     ******************************/
    
    
    /**
     * <Summary>
     * Make sure any resources for this element (and all children) are loaded in
     * </Summary>
     */
    public void Load()
    {
        OnLoad();
        foreach(Element child in Children)
        {
            child.Load();
        }
    }
    
    
    /**
     * <Summary>
     * Make sure any resources for this element (and all children) are unloaded
     * </Summary>
     */
    public void Unload()
    {
        ResetHoveredElement();
        OnUnload();
        foreach(Element child in Children)
        {
            child.Unload();
        }
    }


    /*
     * <Summary>
     * This is the main drawing method. Only override this if you need to change the logic of determining the
     * parent global position and how the Draw method gets propagated to Child Elements.
     * </Summary>
     */
    public virtual void Draw(Camera2D camera, Vector2 globalParentPosition)
    {
        if(Visible)
        {
            OnDraw(camera, globalParentPosition);
            Vector2 globalPosition = globalParentPosition + Position;
            for(int i = Children.Count - 1; i >= 0; i--)
            {
                Children[i].Draw(camera, globalPosition);
            }
        }
    }
    

    public virtual bool OnInputEvent(InputEvent inputEvent)
    {
        foreach(Element child in Children)
        {
            if(child.OnInputEvent(inputEvent))
            {
                return true;
            }
        }
        return false;
    }
    

    private Element _hoveredElement;
    public void Update(int deltaInMs, Camera2D cameraUsedToRender)
    {
        OnUpdate(deltaInMs);
        foreach (IEngineObject child in GetChildren())
        {
            child.Update(deltaInMs);
        }
        
        Vector2 mousePosition = UIManager.InputMapper.GetMousePosition() / cameraUsedToRender.GetZoom();
        mousePosition.X -= cameraUsedToRender.Position.X;
        mousePosition.Y -= cameraUsedToRender.Position.Y;
        Element hoveredElement = GetElementMouseIsOver(Vector2.Zero, cameraUsedToRender, mousePosition);
        
        if (_hoveredElement != hoveredElement)
        {
            _hoveredElement?.OnHover(false);
            hoveredElement?.OnHover(true);
        }
        _hoveredElement = hoveredElement;
    }
    
    
    public void SetUIManager(UIManager uiManager)
    {
        UIManager = uiManager;
    }


    public virtual void AddChild(Element child)
    {
        child.Parent = this;
        Children.Add(child);
    }


    public void RemoveChild(Element child)
    {
        if (Children.Contains(child))
        {
            child.Parent = null;
            Children.Remove(child);
        }
    }


    public virtual Element GetElementMouseIsOver(Vector2 globalParentPosition, Camera2D cameraUsedToRender, Vector2 mousePosition)
    {
        if(!Visible)
        {
            return null;
        }
        Vector2 elementPosition = globalParentPosition + Position;
        foreach (Element child in Children)
        {
            Element element = child.GetElementMouseIsOver(elementPosition, cameraUsedToRender, mousePosition);
            if (element != null)
            {
                return element;
            }
        }
        
        return CapturesMouse && Visible &&
               mousePosition.X >= elementPosition.X && mousePosition.X <= elementPosition.X + GetOuterWidth() &&
               mousePosition.Y >= elementPosition.Y && mousePosition.Y <= elementPosition.Y + GetOuterHeight()
            ? this : null;
    }


    private void SetWidth(string value)
    {
        Width = new AbsoluteOrRelativeDimension(value);
    }


    private object GetWidthGeneric()
    {
        return Width;
    }


    public virtual float GetInnerWidth(Element elementAsking)
    {
        return GetOuterWidth();
    }


    private bool _widthRecursionPrevention = false;
    public virtual float GetOuterWidth()
    {
        if(Width == null)
        {
            if(_widthRecursionPrevention)
            {
                return 0;
            }
            if(Children.Count > 0)
            {
                _widthRecursionPrevention = true;
                float maxChildWidth = 0;
                foreach (Element child in Children)
                {
                    maxChildWidth = Math.Max(maxChildWidth, child.GetOuterWidth());
                }
                _widthRecursionPrevention = false;
            }
            return 0;
        }
        if (Width.IsRelative)
        {
            if (Parent == null)
            {
                return UIManager.GetScreenWidth() * (Width.Value / (float) 100.0);
            }
            return Parent.GetInnerWidth(this) * (Width.Value / (float) 100.0);
        }
        return Width.Value;
    }


    private void SetHeight(string value)
    {
        Height = new AbsoluteOrRelativeDimension(value);
    }


    private object GetHeightGeneric()
    {
        return Height;
    }


    public virtual float GetInnerHeight(Element elementAsking)
    {
        return GetOuterHeight();
    }


    private bool _heightRecursionPrevention = false;
    public virtual float GetOuterHeight()
    {
        if(Height == null)
        {
            if(_heightRecursionPrevention)
            {
                return 0;
            }
            if(Children.Count > 0)
            {
                _heightRecursionPrevention = true;
                float maxChildHeight = 0;
                foreach (Element child in Children)
                {
                    maxChildHeight = Math.Max(maxChildHeight, child.GetOuterHeight());
                }
                _heightRecursionPrevention = false;
                return maxChildHeight;
            }
            return 0;
        }
        if (Height.IsRelative)
        {
            if (Parent == null)
            {
                return UIManager.GetScreenHeight() * (Height.Value / (float) 100.0);
            }

            return Parent.GetInnerHeight(this) * (Height.Value / (float) 100.0);
        }
        return Height.Value;
    }
    
    
    private void ResetHoveredElement()
    {
        _hoveredElement?.OnHover(false);
        _hoveredElement = null;
    }


    private void SetMouseCapture(string value)
    {
        CapturesMouse = bool.Parse(value);
    }


    private object GetMouseCapture()
    {
        return CapturesMouse;
    }


    private void SetPosition(string value)
    {
        string[] positionSplit = value.Split(",");
        Position = new Vector2(float.Parse(positionSplit[0]), float.Parse(positionSplit[1]));
    }


    private object GetPosition()
    {
        return Position.X + "," + Position.Y;
    }


    private void SetVisible(string value)
    {
        Visible = bool.Parse(value);
    }


    private object GetVisible()
    {
        return Visible;
    }
}