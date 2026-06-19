using System.Collections.Generic;
using Engine.Core.Properties;
using Engine.Log;
using Engine.UI;
using Engine.UI.Elements;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Engine.UIElements;

public abstract class TextureBase : Container
{
    private enum ElementProperties
    {
        TexturePath
    }
    
    
    protected Texture2D Texture;
    protected Rectangle TextureRect;
    protected string TexturePath;


    public TextureBase(UIManager uiManager, string elementClass, UIMLElement parent, Dictionary<string, string> propertyOverrides, string value) : base(uiManager, elementClass, parent, propertyOverrides, value)
    {
        if(!string.IsNullOrEmpty(value))
        {
            TexturePath = value;
        }
    }


    protected TextureBase()
    {
    }


    public override List<Property> GetPropertyDefinitions()
    {
        List<Property> propertyDefinitions = base.GetPropertyDefinitions();
        propertyDefinitions.AddRange([
            new Property(ElementProperties.TexturePath.ToString(), true, "The '" + ElementProperties.TexturePath + "' property should contain a path to a valid texture.", IsValidTexturePath, SetTexturePath, GetTexturePath),
        ]);
        return propertyDefinitions;
    }
    
    
    public override void OnLoad()
    {
        if (Texture == null)
        {
            Texture = UIManager.ContentManager.Load<Texture2D>(TexturePath);
            TextureRect = new Rectangle(0, 0, Texture.Width, Texture.Height);
            if (Texture == null)
            {
                Logger.LogStatically(Logger.Level.ERROR, "Failed to load texture: '" + TexturePath + "'.");
            }
        }
    }
    
    
    public override void OnUnload()
    {
        if (Texture != null)
        {
            UIManager.ContentManager.UnloadAsset(TexturePath);
            Texture = null;
        }
    }


    private bool IsValidTexturePath(string path)
    {
        //todo: fix?
        return true;
        // return new FileInfo(ContentManager.RootDirectory + path + ".xnb").Exists;
    }


    private void SetTexturePath(string value)
    {
        TexturePath = value;
    }


    private object GetTexturePath()
    {
        return TexturePath;
    }
}