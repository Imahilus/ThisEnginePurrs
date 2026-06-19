using System;
using System.Collections.Generic;
using Engine.Camera;
using Engine.Core.Properties;
using Engine.UI;
using Microsoft.Xna.Framework;
using Engine.UI.Elements;

namespace Engine.UIElements;

public class Texture : TextureBase
{
    private enum ElementProperties
    {
        Mode,
    }
    
    
    public enum DrawMode
    {
        Stretch, Tiled
    }

    public DrawMode Mode = DrawMode.Stretch;


    public Texture(UIManager uiManager, string elementClass, UIMLElement parent, Dictionary<string, string> propertyOverrides, string value) : base(uiManager, elementClass, parent, propertyOverrides, value)
    {
    }

    public Texture()
    {
    }


    public override List<Property> GetPropertyDefinitions()
    {
        List<Property> propertyDefinitions = base.GetPropertyDefinitions();
        propertyDefinitions.AddRange([
            new Property(ElementProperties.Mode.ToString(), false, "The '" + ElementProperties.Mode + "' property should be either 'Stretch' (this is the default value) or 'Tile'.", value => Enum.TryParse<DrawMode>(value, out _), SetDrawMode, GetDrawMode)
        ]);
        return propertyDefinitions;
    }

    public override UIMLElement Duplicate()
    {
        UIMLElement copy = new Texture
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
            TexturePath = TexturePath,
            Mode = Mode,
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


    public override void OnDraw(Camera2D camera, Vector2 globalParentPosition)
    {
        if (Texture == null)
        {
            return;
        }
        if (Mode == DrawMode.Stretch)
        {
            camera.Draw(Texture, new Rectangle((int) Position.X, (int) Position.Y, (int) GetOuterWidth(), (int) GetOuterHeight()), TextureRect, Color.White);
        }
        else
        if (Mode == DrawMode.Tiled)
        {
            int destinationWidth = (int) GetOuterWidth();
            int destinationHeight = (int) GetOuterHeight();
            for (int x = 0; x < destinationWidth; x += Texture.Width)
            {
                for (int y = 0; y < destinationHeight; y += Texture.Height)
                {
                    int destinationWidthToUse = int.Min(Texture.Width, destinationWidth - x * Texture.Width);
                    int destinationHeightToUse = int.Min(Texture.Height, destinationHeight - Texture.Height);
                    Rectangle destinationRectangle = new Rectangle((int)globalParentPosition.X + x, (int)globalParentPosition.Y + y, destinationWidthToUse, destinationHeightToUse);
                    Rectangle sourceRectangle = new Rectangle(0, 0, destinationWidthToUse / Texture.Width * Texture.Width, destinationHeightToUse / Texture.Height * Texture.Height);
                    camera.Draw(Texture, destinationRectangle, sourceRectangle, Color.White);
                }
            }
        }
    }


    private void SetDrawMode(string value)
    {
        Mode = Enum.Parse<DrawMode>(value);
    }


    private object GetDrawMode()
    {
        return Mode;
    }
}