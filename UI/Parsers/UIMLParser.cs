using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml;
using Engine.Log;
using Engine.UI.Elements;
using Microsoft.Xna.Framework.Content;

namespace Engine.UI.Parsers;


public class UIMLParser
{
    private static readonly Regex CSVRegex = new Regex("(?:(\\w+?=(?:(?:'.*?')|(?:\\S+?)))(?:,|$))+?");
    
    private readonly Logger _logger;
    private readonly ContentManager _contentManager;
    private readonly UIManager _uiManager;

    private readonly Dictionary<string, ConstructorInfo> _elementTypes = new();
    private readonly Dictionary<string, UIMLElement> _elements = new();


    public UIMLParser(Logger logger, ContentManager contentManager, UIManager uiManager)
    {
        _logger = logger;
        _contentManager = contentManager;
        _uiManager = uiManager;
    }


    public void ParseUIML()
    {
        _logger.PushContext("UIMLParser");
        LoadUIMLElementTypes();
        DirectoryInfo directory = new DirectoryInfo("./");
        if (directory.Exists)
        {
            ParseDirectory(directory);
        }
        _logger.PopContext();
    }


    private void ParseDirectory(DirectoryInfo directory)
    {
        foreach (DirectoryInfo subdirectory in directory.GetDirectories())
        {
            ParseDirectory(subdirectory);
        }
        FileInfo[] files = directory.GetFiles("*.uiml");
        foreach (FileInfo file in files)
        {
            ParseUIMLFile(file.FullName);
        }
    }


    public UIMLElement GetTemplate(string templateName)
    {
        _elements.TryGetValue(templateName, out UIMLElement element);
        return element;
    }


    private void LoadUIMLElementTypes()
    {
        IEnumerable<Type> types = AppDomain.CurrentDomain.GetAssemblies().SelectMany(assembly => assembly.GetTypes())
            .Where(type => type.IsClass && !type.IsAbstract && type.IsSubclassOf(typeof(UIMLElement)));
        
        foreach (Type type in types)
        {
            ConstructorInfo stylesheetConstructor = type.GetConstructor([typeof(UIManager), typeof(string), typeof(UIMLElement), typeof(Dictionary<string, string>), typeof(string)]);
            MethodInfo duplicateMethod = type.GetMethod("Duplicate");
            
            bool emptyConstructorFound = type.GetConstructor(Type.EmptyTypes) != null;
            bool stylesheetConstructorFound = stylesheetConstructor != null;
            bool duplicateMethodFound = duplicateMethod != null && duplicateMethod.GetParameters().Length == 0 && duplicateMethod.ReturnType == typeof(UIMLElement);
            if (!emptyConstructorFound || !stylesheetConstructorFound || !duplicateMethodFound)
            {
                _logger.Log(Logger.Level.ERROR, "Found class extending UIML Element class: '" + type.Name + "', that doesn't meet all the criteria to be used: " + 
                                                (emptyConstructorFound ? "" : "Does not have a constructor that takes no Parameters. ") + 
                                                (stylesheetConstructorFound ? "" : "Does not have a constructor that takes the output of UIManager.GetPropertiesForElement as its parameter. ") +
                                                (duplicateMethodFound ? "" : "Does not have a Duplicate method that takes no parameters and returns an instance of UIMLElement."));
                continue;
            }
            
            if (!_elementTypes.TryAdd(type.Name, stylesheetConstructor))
            {
                _logger.Log(Logger.Level.ERROR, "Found class extending UIML Element class: '" + type.Name + "', but a class of that name already exists.");
            }
        }
    }


    private void ParseUIMLFile(string filePath)
    {
        XmlDocument document = new XmlDocument();
        document.XmlResolver = null;
        document.Load(filePath);
        if (document.HasChildNodes && document.ChildNodes.Count == 2 && document.ChildNodes[0]!.NodeType == XmlNodeType.XmlDeclaration && document.ChildNodes[1]!.NodeType == XmlNodeType.Element && document.ChildNodes[1].Name == "UIML")
        {
            _logger.PushContext("File '" + filePath + "'");
            _logger.PushContext("<UIML>");
            XmlNode rootNode = document.ChildNodes[1];
            foreach (XmlNode childNode in rootNode.ChildNodes)
            {
                if (childNode.NodeType == XmlNodeType.Element && childNode.Name == "Template")
                {
                    if (childNode.Attributes != null && childNode.Attributes["name"] != null)
                    {
                        string templateName = childNode.Attributes["name"].Value;
                        if (_elements.ContainsKey(templateName))
                        {
                            _logger.Log(Logger.Level.ERROR, "UIML parsing error: Template node with name '" + templateName + "' already exists.");
                            continue;
                        }
                        
                        _logger.PushContext("<Template name='" + templateName + "'>");

                        foreach (XmlNode elementNode in childNode.ChildNodes)
                        {
                            if (elementNode.NodeType == XmlNodeType.Element)
                            {
                                try
                                {
                                    UIMLElement templateUIMLElement = ParseUIMLElement(null, (XmlElement)elementNode);
                                    if (templateUIMLElement != null)
                                    {
                                        _elements[templateName] = templateUIMLElement;
                                    }
                                }
                                catch (UIMLElement.PropertyErrorException exception)
                                {
                                    _logger.Log(Logger.Level.ERROR, "UIML parsing error: " + exception.Message);
                                }
                            }
                        }
                        _logger.PopContext();
                    }
                    else
                    {
                        _logger.Log(Logger.Level.ERROR, "UIML parsing error: Template node is missing attribute 'Name'");
                    }
                }
            }
            _logger.PopContext();
            _logger.PopContext();
        }
    }


    private UIMLElement ParseUIMLElement(UIMLElement parentUIMLElement, XmlElement elementXml)
    {
        string elementName = elementXml.Name;
        if (!_elementTypes.ContainsKey(elementName))
        {
            _logger.Log(Logger.Level.ERROR, "UIML file contained a reference to an Element of type '" + elementName + "' which does not exist.");
            return null;
        }
        
        string elementId = elementXml.GetAttribute("id");
        string elementClass = elementXml.GetAttribute("class");
        _logger.PushContext("<" + elementName + (elementClass.Length > 0 ? ":" + elementClass : "") + ">");
        Dictionary<string, string> propertyOverrides = null;
        if (elementXml.HasAttribute("style"))
        {
            propertyOverrides = new Dictionary<string, string>();
            IEnumerable<string> localStylePropertiesSplit = CSVRegex.Matches(elementXml.GetAttribute("style")).Select(match => match.Groups[1].Value);
            foreach (string styleProperty in localStylePropertiesSplit)
            {
                string[] stylePropertySplit = styleProperty.Split('=', 2);
                if (stylePropertySplit.Length == 2)
                {
                    propertyOverrides[stylePropertySplit[0]] = stylePropertySplit[1].TrimStart('\'').TrimEnd('\'');
                }
            }
        }
        
        try
        {
            string value = elementXml.ChildNodes.Count == 1 && elementXml.ChildNodes[0]!.NodeType == XmlNodeType.Text ? elementXml.InnerText : null;
            UIMLElement uimlElement = _elementTypes[elementName].Invoke([_uiManager, elementClass, parentUIMLElement, propertyOverrides, value]) as UIMLElement;
            parentUIMLElement?.AddChild(uimlElement);
            if(!string.IsNullOrEmpty(elementId))
            {
                uimlElement?.SetElementId(elementId);
            }
            if (uimlElement != null && value == null)
            {
                foreach (XmlElement childElement in elementXml.ChildNodes)
                {
                    if (childElement.NodeType == XmlNodeType.Element)
                    {
                        ParseUIMLElement(uimlElement, childElement);
                    }
                }
            }
            _logger.PopContext();
            return uimlElement;
        }
        catch (Exception exception)
        {
            if(exception is TargetInvocationException tie)
            {
                _logger.Log(Logger.Level.ERROR, "UIML parsing error: " + tie.InnerException.Message);                
            }
            else
            {
                _logger.Log(Logger.Level.ERROR, "UIML parsing error: " + exception.Message);
            }
        }

        _logger.PopContext();
        return null;
    }
}