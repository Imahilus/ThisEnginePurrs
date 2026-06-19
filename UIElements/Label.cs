using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Engine.Camera;
using Engine.Core.Properties;
using Engine.UI;
using Engine.UI.Elements;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Engine.UIElements;

public class Label: UIMLElement
{
    const string REGEX_COLOUR_PATTERN = "^#[0-9A-F]{6}$";
    private static readonly Regex COLOUR_PATTERN_REGEX = new Regex(REGEX_COLOUR_PATTERN);
    
    
    private enum ElementProperties
    {
        Text, FontSize, FontColour, Font
    }
    
    
    public string Text = "";
    public int FontSize = 10;
    public Color FontColour = Color.White;
    public SpriteFont Font;
    protected FontManager.Font FontName = FontManager.Font.DefaultFont;
    
    
    public Label(UIManager uiManager, string elementClass, UIMLElement parent, Dictionary<string, string> propertyOverrides, string value) : base(uiManager, elementClass, parent, propertyOverrides, value)
    {
        Text = value ?? string.Empty;
    }


    public Label()
    {
    }


    public override List<Property> GetPropertyDefinitions()
    {
        List<Property> propertyDefinitions = base.GetPropertyDefinitions();
        propertyDefinitions.AddRange([
            new Property(ElementProperties.Text.ToString(), false, "The 'text' property must be a valid string (can be empty).", value => true, SetText, GetText),
            new Property(ElementProperties.FontSize.ToString(), false, "The 'FontSize' property must be a valid integer >= 1.", value => int.TryParse(value, out int intValue) && intValue >= 1, SetFontSize, GetFontSize),
            new Property(ElementProperties.FontColour.ToString(), false, "The 'FontColour' property only accepts hex colour values (#112233 where 11 is red, 22 is blue and 33 green).", value => COLOUR_PATTERN_REGEX.IsMatch(value), SetFontColour, GetFontColour),
            new Property(ElementProperties.Font.ToString(), false, "The 'Font' property only accepts font names as defined in FontManager.Font.", value => Enum.TryParse(typeof(FontManager.Font), value, false, out _), SetFont, GetFont),
        ]);
        return propertyDefinitions;
    }


    public override UIMLElement Duplicate()
    {
        Label copy = new Label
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
            
            Text = Text,
            FontSize = FontSize,
            FontColour = FontColour,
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
        camera.DrawString(Font, Text, globalParentPosition + Position, FontColour, FontSize / 10f);
    }


    public void SetText(string textValue)
    {
        Text = textValue ?? "";
    }
    
    
    public string GetText()
    {
        return Text;
    }
    
    
    public void SetFontSize(string fontSizeValue)
    {
        FontSize = int.Parse(fontSizeValue);
    }
    
    
    public string GetFontSize()
    {
        return FontSize.ToString();
    }
    
    
    public void SetFontColour(string fontColourValue)
    {
        int r = Convert.ToInt32(fontColourValue.Substring(1, 2), 16);
        int g = Convert.ToInt32(fontColourValue.Substring(3, 2), 16);
        int b = Convert.ToInt32(fontColourValue.Substring(5, 2), 16);
        FontColour = new Color(r, g, b);
    }
    
    
    public string GetFontColour()
    {
        return "#" + FontColour.R.ToString("X2") + FontColour.G.ToString("X2") + FontColour.B.ToString("X2");
    }
    
    
    public void SetFont(string font)
    {
        FontName = (FontManager.Font) Enum.Parse(typeof(FontManager.Font), font);
        Font = FontManager.GetFont(FontName);
    }


    public override void OnLoad()
    {
        if(Font == null)
        {
            SetFont(FontName.ToString());
        }
    }


    public string GetFont()
    {
        return FontName.ToString();
    }
}