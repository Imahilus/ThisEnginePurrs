using System;
using System.Collections.Generic;
using System.Linq;
using Engine.Camera;
using Engine.Core.Properties;
using Engine.UI;
using Engine.UI.Elements;
using Microsoft.Xna.Framework;

namespace Engine.UIElements;

/***
 * Basic element that contains other Elements.
 * Children are drawn on top of each other.
 * If you want to render them in a horizontal or vertical list, use ListContainer.
 * If you want to render them in a table, use TableContainer.
 */
public class Container: UIMLElement
{
    private enum ElementProperties
    {
        Padding, HorizontalAlignment, VerticalAlignment
    }
    
    public enum HorizontalElementAlignment { Left, Center, Right }
    public enum VerticalElementAlignment { Top, Middle, Bottom }


    public Vector4 Padding;
    // public Vector4 Margin;
    public HorizontalElementAlignment HorizontalAlignment;
    public VerticalElementAlignment VerticalAlignment;
    
    
    public Container(UIManager uiManager, string elementClass, UIMLElement parent, Dictionary<string, string> propertyOverrides, string value) : base(uiManager, elementClass, parent, propertyOverrides, value)
    {
    }


    public Container()
    {
    }


    public override List<Property> GetPropertyDefinitions()
    {
        List<Property> propertyDefinitions = base.GetPropertyDefinitions();
        propertyDefinitions.AddRange([
            new Property(ElementProperties.Padding.ToString(), false, "The 'Padding' property is supplied as either a single value for all 4 sides, or with all 4 elements declared (left, top, right and bottom).", IsValidDistanceString, SetPadding, GetPadding),
            new Property(ElementProperties.HorizontalAlignment.ToString(), false, "The 'HorizontalAlignment' property only accepts values 'Left', 'Center' or 'Right'.", value => Enum.TryParse<HorizontalElementAlignment>(value, out _), SetHorizontalAlignment, GetHorizontalAlignment),
            new Property(ElementProperties.VerticalAlignment.ToString(), false, "The 'VerticalAlignment' property only accepts values 'Top', 'Middle' or 'Bottom'.", value => Enum.TryParse<VerticalElementAlignment>(value, out _), SetVerticalAlignment, GetVerticalAlignment),
        ]);
        return propertyDefinitions;
    }


    public override UIMLElement Duplicate()
    {
        Container copy = new Container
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
            VerticalAlignment = VerticalAlignment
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


    public override void Draw(Camera2D camera, Vector2 globalParentPosition)
    {
        if(Visible)
        {
            OnDraw(camera, globalParentPosition);
            Vector2 globalPosition = globalParentPosition + Position;
            globalPosition.X += Padding.X;
            globalPosition.Y += Padding.Y;
            float innerWidth = GetInnerWidth(this);
            float innerHeight = GetInnerHeight(this);
            foreach (Element child in Children)
            {
                Vector2 childPosition = new Vector2(globalPosition.X, globalPosition.Y);
                switch(HorizontalAlignment)
                {
                    case HorizontalElementAlignment.Left:
                        break;
                    case HorizontalElementAlignment.Center:
                        childPosition.X += (innerWidth - child.GetOuterWidth()) / 2;
                        break;
                    case HorizontalElementAlignment.Right:
                        childPosition.X += innerWidth - child.GetOuterWidth();
                        break;
                }
                switch(VerticalAlignment)
                {
                    case VerticalElementAlignment.Top:
                        break;
                    case VerticalElementAlignment.Middle:
                        childPosition.Y += (innerHeight - child.GetOuterHeight()) / 2;
                        break;
                    case VerticalElementAlignment.Bottom:
                        childPosition.Y += innerHeight - child.GetOuterHeight();
                        break;
                }
                child.Draw(camera, childPosition);
            }
        }
    }


    public override float GetInnerWidth(Element uimlElementAsking)
    {
        return GetOuterWidth() - Padding.X - Padding.Z;
    }

    
    public override float GetInnerHeight(Element uimlElementAsking)
    {
        return GetOuterHeight() - Padding.Y - Padding.W;
    }


    public override Element GetElementMouseIsOver(Vector2 globalParentPosition, Camera2D cameraUsedToRender, Vector2 mousePosition)
    {
        if(!Visible)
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

        return CapturesMouse && Visible &&
               mousePosition.X >= elementPosition.X && mousePosition.X <= elementPosition.X + GetOuterWidth() &&
               mousePosition.Y >= elementPosition.Y && mousePosition.Y <= elementPosition.Y + GetOuterHeight()
            ? this : null;
    }


    private void SetPadding(string value)
    {
        Padding = GetVector4FromDistanceString(value);
    }


    private object GetPadding()
    {
        return Padding;
    }


    private void SetHorizontalAlignment(string value)
    {
        HorizontalElementAlignment.TryParse(value, out HorizontalAlignment);
    }


    private object GetHorizontalAlignment()
    {
        return HorizontalAlignment;
    }


    protected void SetVerticalAlignment(string value)
    {
        VerticalElementAlignment.TryParse(value, out VerticalAlignment);
    }


    private object GetVerticalAlignment()
    {
        return VerticalAlignment;
    }


    protected bool IsValidDistanceString(string value)
    {
        if(string.IsNullOrEmpty(value))
        {
            return false;
        }
        string[] values = value.Split(",");
        if(values.Length == 1)
        {
            return float.TryParse(values[0], out _);
        }
        return values.Length == 4 && values.All(distanceValue => float.TryParse(distanceValue, out _));
    }


    protected Vector4 GetVector4FromDistanceString(string value)
    {
        Vector4 result = new Vector4();
        string[] values = value.Split(",");
        if(values.Length == 1)
        {
            float floatValue = float.Parse(values[0]);
            result.X = floatValue;
            result.Y = floatValue;
            result.Z = floatValue;
            result.W = floatValue;
        }
        else
        {
            result.X = float.Parse(values[0]);
            result.Y = float.Parse(values[1]);
            result.Z = float.Parse(values[2]);
            result.W = float.Parse(values[3]);
        }
        return result;
    }
}