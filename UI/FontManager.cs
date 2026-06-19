using System;
using System.Collections.Generic;
using Engine.Log;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Engine.UI;

public class FontManager
{
    private static FontManager _instance;
    
    
    private readonly Logger _logger = new Logger();
    private readonly ContentManager _contentManager;
    private readonly Dictionary<Font, SpriteFont> _fonts = new Dictionary<Font, SpriteFont>();
    
    
    public enum Font
    {
        DefaultFont
    }
    
    
    public FontManager(ContentManager contentManager)
    {
        _logger.PushContext("FontManager");
        _contentManager = contentManager;
        _instance = this;
    }

    
    public void LoadFonts()
    {
        _logger.PushContext("LoadFonts");
        foreach(Font font in Enum.GetValues(typeof(Font)))
        {
            try
            {
                SpriteFont loadedFont = _contentManager.Load<SpriteFont>(font.ToString());
                _fonts.Add(font, loadedFont);
            } catch(Exception e)
            {
                _logger.Log(Logger.Level.ERROR, "Could not load font '" + font + "', exception: " + e);
            }
        }
        _logger.PopContext();
    }
    
    
    public static SpriteFont GetFont(Font font)
    {
        return _instance?._fonts[font];
    }
}