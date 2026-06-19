using System.Collections.Generic;
using Engine.Camera;
using Engine.Core.Properties;
using Engine.UI;
using Engine.UI.Elements;
using Microsoft.Xna.Framework;

namespace Engine.UIElements;

public class AtlasTexture : TextureBase
{
    private enum ElementProperties
    {
        CellWidth, CellHeight, CellMargin,
        OffsetX, OffsetY,
        CellX, CellY
    }
    
    public int Columns;
    public int Rows;
    public int CellWidth;
    public int CellHeight;
    public int CellMargin = 0;
    public int OffsetX = 0;
    public int OffsetY = 0;
    public int CellX = 0;
    public int CellY = 0;
    
    
    public AtlasTexture(UIManager uiManager, string elementClass, UIMLElement parent, Dictionary<string, string> propertyOverrides, string value) : base(uiManager, elementClass, parent, propertyOverrides, value)
    {
    }

    
    public AtlasTexture()
    {
    }


    public override List<Property> GetPropertyDefinitions()
    {
        List<Property> propertyDefinitions = base.GetPropertyDefinitions();
        propertyDefinitions.AddRange([
            new Property(ElementProperties.CellWidth.ToString(), true, "The '" + ElementProperties.CellWidth + "' property should contain a positive integer value.", IsValidDimensionValue, SetCellWidth, GetCellWidth),
            new Property(ElementProperties.CellHeight.ToString(), true, "The '" + ElementProperties.CellHeight + "' property should contain a positive integer value.", IsValidDimensionValue, SetCellHeight, GetCellHeight),
            new Property(ElementProperties.CellMargin.ToString(), false, "The '" + ElementProperties.CellMargin + "' property should contain a positive integer value.", IsValidDimensionValue, SetCellMargin, GetCellMargin),
            new Property(ElementProperties.OffsetX.ToString(), false, "The '" + ElementProperties.OffsetX + "' property should contain a positive integer value.", IsValidDimensionValue, SetOffsetX, GetOffsetX),
            new Property(ElementProperties.OffsetY.ToString(), false, "The '" + ElementProperties.OffsetY + "' property should contain a positive integer value.", IsValidDimensionValue, SetOffsetY, GetOffsetY),
            new Property(ElementProperties.CellX.ToString(), false, "The '" + ElementProperties.CellX + "' property should contain a positive integer value.", IsValidDimensionValue, SetCellX, GetCellX),
            new Property(ElementProperties.CellY.ToString(), false, "The '" + ElementProperties.CellY + "' property should contain a positive integer value.", IsValidDimensionValue, SetCellY, GetCellY),
        ]);
        return propertyDefinitions;
    }

    
    public override UIMLElement Duplicate()
    {
        UIMLElement copy = new AtlasTexture
        {
            Id = Id,
            UIManager = UIManager,
            PropertyOverrides = PropertyOverrides,
            StylesheetClass = StylesheetClass,
            TexturePath = TexturePath,
            CapturesMouse = CapturesMouse,
            Position = Position,
            Visible = Visible,
            Width = Width,
            Height = Height,
            Padding = Padding,
            Columns = Columns,
            Rows = Rows,
            CellWidth = CellWidth,
            CellHeight = CellHeight,
            CellMargin = CellMargin,
            OffsetX = OffsetX,
            OffsetY = OffsetY,
            CellX = CellX,
            CellY = CellY,
            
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


    public override void OnLoad()
    {
        base.OnLoad();
        if(Texture != null)
        {
            Columns = (Texture.Width - OffsetX) / CellWidth;
            Rows = (Texture.Height - OffsetY) / CellHeight;
        }
    }


    public override void OnDraw(Camera2D camera, Vector2 globalParentPosition)
    {
        if (Texture == null || CellX >= Columns || CellY >= Rows)
        {
            return;
        }
        
        Rectangle destinationRectangle = new Rectangle((int)(Position.X + globalParentPosition.X), (int)(Position.Y + globalParentPosition.Y), CellWidth, CellHeight);
        Rectangle sourceRectangle = new Rectangle(CellX * CellWidth + ((CellX + 1) * CellMargin) + OffsetX, CellY * CellHeight + ((CellY + 1) * CellMargin) + OffsetY, CellWidth, CellHeight);
        camera.Draw(Texture, destinationRectangle, sourceRectangle, Color.White);
    }


    private bool IsValidDimensionValue(string value)
    {
        if (int.TryParse(value, out int intValue))
        {
            return intValue >= 0;
        }

        return false;
    }


    private void SetCellWidth(string value)
    {
        CellWidth = int.Parse(value);
    }


    private object GetCellWidth()
    {
        return CellWidth;
    }


    private void SetCellHeight(string value)
    {
        CellHeight = int.Parse(value);
    }


    private object GetCellHeight()
    {
        return CellHeight;
    }


    private void SetCellMargin(string value)
    {
        CellMargin = int.Parse(value);
    }


    private object GetCellMargin()
    {
        return CellMargin;
    }


    private void SetCellX(string value)
    {
        CellX = int.Parse(value);
    }
    
    
    private void SetOffsetX(string value)
    {
        OffsetX = int.Parse(value);
    }
    
    
    private string GetOffsetX()
    {
        return OffsetX.ToString();
    }
    
    
    private void SetOffsetY(string value)
    {
        OffsetY = int.Parse(value);
    }
    
    
    private string GetOffsetY()
    {
        return OffsetY.ToString();
    }


    private object GetCellX()
    {
        return CellX;
    }


    private void SetCellY(string value)
    {
        CellY = int.Parse(value);
    }


    private object GetCellY()
    {
        return CellY;
    }
}