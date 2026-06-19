using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using Engine.Animations;
using Engine.Audio;
using Engine.InputHandler;
using Engine.Log;
using Engine.UI.Elements;
using Engine.UI.Parsers;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Engine.UI;

public class UIManager
{
    private static readonly ImmutableDictionary<string, string> EMPTY_DICTIONARY = new Dictionary<string, string>().ToImmutableDictionary();
    
    private readonly UISSParser _uissParser;
    private readonly UIMLParser _uimlParser;
    private readonly Viewport _viewport;
    public readonly ContentManager ContentManager;
    public readonly InputMapper InputMapper;
    public readonly AnimationsManager AnimationsManager;
    public readonly SoundManager SoundManager;

    private readonly Action<InputEvent> _inputEventHandler;
    

    public UIManager(ContentManager contentManager, InputMapper inputMapper, AnimationsManager animationsManager, Viewport viewport, Action<InputEvent> inputEventHandler)
    {
        Logger logger = new Logger();
        _viewport = viewport;
        _inputEventHandler = inputEventHandler;
        ContentManager = contentManager;
        InputMapper = inputMapper;
        AnimationsManager = animationsManager;
        SoundManager = null;
        _uissParser = new UISSParser(logger, contentManager);
        _uimlParser = new UIMLParser(logger, contentManager, this);
        
        _uissParser.ParseUISS();
        _uimlParser.ParseUIML();
    }


    public UIMLElement GetTemplate(string name)
    {
        return _uimlParser.GetTemplate(name)?.Duplicate();
    }
    
    
    public void SendInputEvent(InputEvent inputEvent)
    {
        _inputEventHandler?.Invoke(inputEvent);
    }


    internal ImmutableDictionary<string, string> GetPropertiesForElement(UIMLElement uimlElement)
    {
        if(uimlElement == null)
        {
            return EMPTY_DICTIONARY;
        }
        
        string elementClass = uimlElement.GetStylesheetClass();
        string elementName = uimlElement.GetType().ToString();
        elementName = elementName.Substring(elementName.LastIndexOf('.') + 1);
        Dictionary<string, string> elementProperties = new Dictionary<string, string>();
        List<ElementStackRecord> stack = GetElementStackForElement(uimlElement);
        for (int i = 0; i < stack.Count; i++)
        {
            ElementStackRecord stackRecord = stack[i];
            if(!String.IsNullOrEmpty(stackRecord.Class))
            {
                StyleSheetProperties stylesheet = _uissParser.GetStyleSheet(stackRecord.Class);
                string initialClassElementName = stack[i].Name;
                if(stylesheet != null)
                {
                    foreach(StyleSheetProperties childStylesheet in stylesheet.ChildElements)
                    {
                        if(childStylesheet.ElementName == initialClassElementName)
                        {
                            ApplyStyleSheetToProperties(stack, i, childStylesheet, elementProperties, elementClass, elementName);
                        }
                    }
                }
            }
        }
        return elementProperties.ToImmutableDictionary();
    }

    
    private void ApplyStyleSheetToProperties(List<ElementStackRecord> stack, int stackIndex, StyleSheetProperties stylesheet, Dictionary<string,string> elementProperties, string elementClass, string elementName)
    {
        if(stackIndex == stack.Count - 1)
        {
            if(stylesheet.ElementName == elementName && (String.IsNullOrEmpty(elementClass) || elementClass == stylesheet.ElementClass))
            {
                foreach(KeyValuePair<string, string> keyValue in stylesheet.Properties)
                {
                    elementProperties[keyValue.Key] = keyValue.Value;
                }
            }
            return;
        }
        string nextElementName = stack[stackIndex + 1].Name;
        foreach(StyleSheetProperties childStylesheet in stylesheet.ChildElements)
        {
            if(childStylesheet.ElementName == nextElementName)
            {
                ApplyStyleSheetToProperties(stack, stackIndex + 1, childStylesheet, elementProperties, elementClass, elementName);
            }
        }
    }


    private List<ElementStackRecord> GetElementStackForElement(UIMLElement uimlElement)
    {
        List<ElementStackRecord> elementStack = new List<ElementStackRecord>();
        string elementName = uimlElement.GetType().ToString();
        elementName = elementName.Substring(elementName.LastIndexOf('.') + 1);
        elementStack.Add(new ElementStackRecord(elementName, uimlElement.GetStylesheetClass()));
        Element parent = uimlElement.Parent;
        while(parent != null && parent is UIMLElement uimlParent)
        {
            string parentName = uimlParent.GetType().ToString();
            parentName = parentName.Substring(parentName.LastIndexOf('.') + 1);
            elementStack.Add(new ElementStackRecord(parentName, uimlParent.GetStylesheetClass()));
            parent = parent.Parent;
        }
        elementStack.Reverse();
        return elementStack;
    }
    

    public int GetScreenWidth()
    {
        return _viewport.Width;
    }
    

    public int GetScreenHeight()
    {
        return _viewport.Height;
    }
    
    
    private struct ElementStackRecord
    {
        public readonly string Name;
        public readonly string Class;

        public ElementStackRecord(string name, string elementClass)
        {
            Name = name;
            Class = elementClass;
        }
    }
}