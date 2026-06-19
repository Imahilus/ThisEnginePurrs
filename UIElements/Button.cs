using System.Collections.Generic;
using Engine.Camera;
using Engine.Core.Properties;
using Engine.InputHandler;
using Engine.Log;
using Engine.UI;
using Engine.UI.Elements;
using Microsoft.Xna.Framework;

namespace Engine.UIElements;

public class Button: Container
{
    private enum ElementProperties
    {
        HoverClass, PressedClass, DisabledClass,
        IsDisabled,
    }


    public string DefaultClass = "";
    public string HoverClass = "";
    public string PressedClass = "";
    public string DisabledClass = "";
    public bool IsDisabled = false;
    protected bool IsHovered = false;
    protected bool IsPressed = false;
    
    
    public Button(UIManager uiManager, string elementClass, UIMLElement parent, Dictionary<string, string> propertyOverrides, string value) : base(uiManager, elementClass, parent, propertyOverrides, value)
    {
        StylesheetClass = elementClass;
        DefaultClass = elementClass;
        CapturesMouse = true;
    }

    
    public Button()
    {
    }
    
    
    public string GetUIEventElementName()
    {
        return Id;
    }


    public override List<Property> GetPropertyDefinitions()
    {
        List<Property> propertyDefinitions = base.GetPropertyDefinitions();
        propertyDefinitions.AddRange([
            new Property(ElementProperties.HoverClass.ToString(), false, "The 'HoverClass' value takes a string value of a stylesheet class.", _ => true, SetHoverClass, GetHoverClass),
            new Property(ElementProperties.PressedClass.ToString(), false, "The 'PressedClass' value takes a string value of a stylesheet class.", _ => true, SetPressedClass, GetPressedClass),
            new Property(ElementProperties.DisabledClass.ToString(), false, "The 'DisabledClass' value takes a string value of a stylesheet class.", _ => true, SetDisabledClass, GetPressedClass),
            new Property(ElementProperties.IsDisabled.ToString(), false, "The 'IsDisabled' property takes a boolean value.", value => bool.TryParse(value, out _), SetIsDisabled, GetIsDisabled),
        ]);
        return propertyDefinitions;
    }


    public override UIMLElement Duplicate()
    {
        Button copy = new Button
        {
            Id = Id,
            UIManager = UIManager,
            StylesheetClass = StylesheetClass,
            PropertyOverrides = PropertyOverrides,
            CapturesMouse = CapturesMouse,
            Position = Position,
            Visible = Visible,
            Width = Width,
            Height = Height,
            Padding = Padding,
            HorizontalAlignment = HorizontalAlignment,
            VerticalAlignment = VerticalAlignment,
            
            DefaultClass = DefaultClass,
            HoverClass = HoverClass,
            PressedClass = PressedClass,
            DisabledClass = DisabledClass,
            IsDisabled = IsDisabled,
        };
        Children.ForEach(child =>
        {
            if (child is UIMLElement uimlChild)
            {
                UIMLElement childCopy = uimlChild.Duplicate();
                childCopy.Parent = copy;
                copy.Children.Add(childCopy);
            }
        });
        
        return copy;
    }


    public override void OnHover(bool isOver)
    {
        // Logger.LogStatically(Logger.Level.DEBUG, "Button hover (" + isOver + "): " + GetUIEventElementName());
        IsHovered = isOver;
        SetStylesheetClass(isOver ? HoverClass : DefaultClass);
        ApplyProperties();
    }

    
    public override void OnPress(bool isPressed)
    {
        // Logger.LogStatically(Logger.Level.DEBUG, "Button pressed (" + isPressed + "): " + GetUIEventElementName());
        if(!isPressed)
        {
            string classToFallBackTo = DefaultClass;
            if(IsHovered)
            {
                classToFallBackTo = HoverClass;
            }
            SetStylesheetClass(classToFallBackTo);
        }
        else
        {
            SetStylesheetClass(PressedClass);
        }
        
        ApplyProperties();
        string elementEventName = GetUIEventElementName();
        if (!IsPressed && isPressed)
        {
            IsPressed = true;
            UIManager.SendInputEvent(new InputEvent(elementEventName, true));
        }
        else if (IsPressed && !isPressed)
        {
            IsPressed = false;
            UIManager.SendInputEvent(new InputEvent(elementEventName, false));
        }
    }
    
    
    public override Element GetElementMouseIsOver(Vector2 globalParentPosition, Camera2D cameraUsedToRender, Vector2 mousePosition)
    {
        if(!Visible || IsDisabled)
        {
            return null;
        }
        Vector2 elementPosition = globalParentPosition + Position;
        Vector2 childPosition = new Vector2(elementPosition.X + Padding.X, elementPosition.Y + Padding.Y);
        
        foreach (Element child in Children)
        {
            Element element = child.GetElementMouseIsOver(childPosition, cameraUsedToRender, mousePosition);
            if (element != null)
            {
                return element;
            }
        }

        return !IsDisabled && CapturesMouse && Visible &&
               mousePosition.X >= elementPosition.X && mousePosition.X <= elementPosition.X + GetOuterWidth() &&
               mousePosition.Y >= elementPosition.Y && mousePosition.Y <= elementPosition.Y + GetOuterHeight()
            ? this : null;
    }


    public override bool OnInputEvent(InputEvent inputEvent)
    {
        if (IsPressed && inputEvent.Action == InputSettingsManager.GenericInputActions.UIClick.ToString() && !inputEvent.Pressed)
        {
            OnPress(false);
        }
        else if (IsHovered && inputEvent.Action == InputSettingsManager.GenericInputActions.UIClick.ToString())
        {
            OnPress(true);
            return true;
        }
        return base.OnInputEvent(inputEvent);
    }
    
    
    public bool GetIsHovered()
    {
        return IsHovered;
    }
    
    
    public bool GetIsPressed()
    {
        return IsPressed;
    }


    private void SetHoverClass(string value)
    {
        HoverClass = value;
    }


    private object GetHoverClass()
    {
        return HoverClass;
    }


    private void SetPressedClass(string value)
    {
        PressedClass = value;
    }


    private object GetPressedClass()
    {
        return PressedClass;
    }


    private void SetDisabledClass(string value)
    {
        DisabledClass = value;
    }


    private object GetDisabledClass()
    {
        return DisabledClass;
    }


    private void SetIsDisabled(string value)
    {
        IsDisabled = bool.Parse(value);
    }


    public void SetIsDisabled(bool value)
    {
        IsDisabled = value;
    }


    private object GetIsDisabled()
    {
        return IsDisabled;
    }
}