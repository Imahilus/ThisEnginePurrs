using System;
using System.Collections.Generic;
using Engine.Camera;
using Engine.Core.Properties;
using Engine.UI;
using Engine.UI.Elements;
using Microsoft.Xna.Framework;

namespace Engine.UIElements;

/***
 * A container that displays multiple children in a horizontal or vertical sequence
 */
public class ListContainer: Container
{
    private enum ElementProperties
    {
        ListRenderDirection,
    }
    
    public enum ListRenderDirections
    {
        Horizontal, Vertical
    }


    public ListRenderDirections ListRenderDirection = ListRenderDirections.Vertical;
    
    
    public ListContainer(UIManager uiManager, string elementClass, UIMLElement parent, Dictionary<string, string> propertyOverrides, string value) : base(uiManager, elementClass, parent, propertyOverrides, value)
    {
    }


    public ListContainer()
    {
    }


    public override List<Property> GetPropertyDefinitions()
    {
        List<Property> propertyDefinitions = base.GetPropertyDefinitions();
        propertyDefinitions.AddRange([
            new Property(ElementProperties.ListRenderDirection.ToString(), false, "The 'SequenceRenderDirection' property is supplied as either 'Horizontal' or 'Vertical', defaulting to 'Vertical' if absent.", value => Enum.TryParse<ListRenderDirections>(value, out _), SetListRenderDirection, GetListRenderDirection),
        ]);
        return propertyDefinitions;
    }


    public override UIMLElement Duplicate()
    {
        ListContainer copy = new ListContainer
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
            
            ListRenderDirection = ListRenderDirection,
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
        OnDraw(camera, globalParentPosition);
        Vector2 elementPosition = globalParentPosition + Position;
        Vector2 childPosition = new Vector2(elementPosition.X + Padding.X, elementPosition.Y + Padding.Y);
        
        float innerWidthAvailable = GetInnerWidth(this);
        float innerHeightAvailable = GetInnerHeight(this);
        
        if(ListRenderDirection == ListRenderDirections.Horizontal)
        {
            foreach (Element child in Children)
            {
                float childWidth = child.GetOuterWidth();
                float childHeight = child.GetOuterHeight();
                switch(VerticalAlignment)
                {
                    case VerticalElementAlignment.Top:
                        break;
                    case VerticalElementAlignment.Middle:
                        childPosition.Y += (innerHeightAvailable - childHeight) / 2;
                        break;
                    case VerticalElementAlignment.Bottom:
                        childPosition.Y += innerHeightAvailable - childHeight;
                        break;
                }
                child.Draw(camera, childPosition);
                innerWidthAvailable -= childWidth;
                childPosition.X += childWidth;
                if(innerWidthAvailable <= 0)
                {
                    break;
                }
            }
        }
        else
        {
            foreach (Element child in Children)
            {
                float childWidth = child.GetOuterWidth();
                float childHeight = child.GetOuterHeight();
                switch(HorizontalAlignment)
                {
                    case HorizontalElementAlignment.Left:
                        break;
                    case HorizontalElementAlignment.Center:
                        childPosition.X += (innerWidthAvailable - childWidth) / 2;
                        break;
                    case HorizontalElementAlignment.Right:
                        childPosition.X += innerWidthAvailable - childWidth;
                        break;
                }
                child.Draw(camera, childPosition);
                innerHeightAvailable -= childHeight;
                childPosition.Y += childHeight;
                if(innerHeightAvailable <= 0)
                {
                    break;
                }
            }
        }
    }


    public override Element GetElementMouseIsOver(Vector2 globalParentPosition, Camera2D cameraUsedToRender, Vector2 mousePosition)
    {
        if(!Visible)
        {
            return null;
        }
        Vector2 elementPosition = globalParentPosition + Position;
        Vector2 childPosition = new Vector2(elementPosition.X + Padding.X, elementPosition.Y + Padding.Y);
        
        float innerWidthAvailable = GetInnerWidth(this);
        float innerHeightAvailable = GetInnerHeight(this);
        
        if(ListRenderDirection == ListRenderDirections.Horizontal)
        {
            foreach (Element child in Children)
            {
                childPosition.Y = elementPosition.Y + Padding.Y;
                float childWidth = child.GetOuterWidth();
                float childHeight = child.GetOuterHeight();
                switch(VerticalAlignment)
                {
                    case VerticalElementAlignment.Top:
                        break;
                    case VerticalElementAlignment.Middle:
                        childPosition.Y += (innerHeightAvailable - childHeight) / 2;
                        break;
                    case VerticalElementAlignment.Bottom:
                        childPosition.Y += innerHeightAvailable - childHeight;
                        break;
                }
                Element element = child.GetElementMouseIsOver(childPosition, cameraUsedToRender, mousePosition);
                if (element != null)
                {
                    return element;
                }
                innerWidthAvailable -= childWidth;
                childPosition.X += childWidth;
                if(innerWidthAvailable <= 0)
                {
                    break;
                }
            }
        }
        else
        {
            foreach (Element child in Children)
            {
                childPosition.X = elementPosition.X + Padding.X;
                float childWidth = child.GetOuterWidth();
                float childHeight = child.GetOuterHeight();
                switch(HorizontalAlignment)
                {
                    case HorizontalElementAlignment.Left:
                        break;
                    case HorizontalElementAlignment.Center:
                        childPosition.X += (innerWidthAvailable - childWidth) / 2;
                        break;
                    case HorizontalElementAlignment.Right:
                        childPosition.X += innerWidthAvailable - childWidth;
                        break;
                }
                Element element = child.GetElementMouseIsOver(childPosition, cameraUsedToRender, mousePosition);
                if (element != null)
                {
                    return element;
                }
                innerHeightAvailable -= childHeight;
                childPosition.Y += childHeight;
                if(innerHeightAvailable <= 0)
                {
                    break;
                }
            }
        }

        return CapturesMouse && Visible &&
               mousePosition.X >= elementPosition.X && mousePosition.X <= elementPosition.X + GetOuterWidth() &&
               mousePosition.Y >= elementPosition.Y && mousePosition.Y <= elementPosition.Y + GetOuterHeight()
            ? this : null;
    }


    public override float GetInnerWidth(Element uimlElementAsking)
    {
        if(Children.Contains(uimlElementAsking))
        {
            float widthAvailable = base.GetInnerWidth(this);
            foreach(Element child in Children)
            {
                if(child != uimlElementAsking && child.Width?.IsRelative == false)
                {
                    widthAvailable -= child.Width.Value;
                }
            }
            return widthAvailable;
        }
        return base.GetInnerWidth(uimlElementAsking);
    }

    
    public override float GetInnerHeight(Element uimlElementAsking)
    {
        if(Children.Contains(uimlElementAsking))
        {
            float heightAvailable = base.GetInnerHeight(this);
            foreach(Element child in Children)
            {
                if(child != uimlElementAsking && child.Height?.IsRelative == false)
                {
                    heightAvailable -= child.Height.Value;
                }
            }
            return heightAvailable;
        }
        return base.GetInnerHeight(uimlElementAsking);
    }


    protected void SetListRenderDirection(string value)
    {
        if(Enum.TryParse(value, out ListRenderDirections renderDirection))
        {
            ListRenderDirection = renderDirection;
        }
    }
    
    
    protected object GetListRenderDirection()
    {
        return ListRenderDirection;
    }
}