using System.Collections.Generic;
using Engine.InputHandler;
using Engine.UI;
using Engine.UI.Elements;

namespace Engine.UIElements;

public class ToggleButton: Button
{
    public bool IsToggled = false;
    
    
    public ToggleButton(UIManager uiManager, string elementClass, UIMLElement parent, Dictionary<string, string> propertyOverrides, string value) : base(uiManager, elementClass, parent, propertyOverrides, value)
    {
    }

    
    public ToggleButton()
    {
    }


    public override UIMLElement Duplicate()
    {
        ToggleButton copy = new ToggleButton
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

    
    public override void OnPress(bool isPressedNow)
    {
        string elementEventName = GetUIEventElementName();
        if (!IsPressed && isPressedNow)
        {
            IsPressed = true;
        }
        else if (IsPressed && !isPressedNow)
        {
            IsPressed = false;
            IsToggled = !IsToggled;
            SetStylesheetClass(IsToggled ? PressedClass : DefaultClass);
            ApplyProperties();
            SetStylesheetClass(HoverClass);
            ApplyProperties();
            UIManager.SendInputEvent(new InputEvent(elementEventName, IsToggled));
        }
    }


    public override void OnHover(bool isOver)
    {
        IsHovered = isOver;
        if(isOver)
        {
            SetStylesheetClass(HoverClass);
            ApplyProperties();
            return;
        }
        SetStylesheetClass(IsToggled ? PressedClass : DefaultClass);
        ApplyProperties();
    }
}