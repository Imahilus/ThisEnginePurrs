using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using Engine.Log;
using Engine.UI.Elements;
using Microsoft.Xna.Framework.Content;

namespace Engine.UI.Parsers;


public class UISSParser
{
    private readonly Logger _logger;
    private readonly Dictionary<string, StyleSheetProperties> _classes = new();
    private readonly ContentManager _contentManager;


    public UISSParser(Logger logger, ContentManager contentManager)
    {
        _logger = logger;
        _contentManager = contentManager;
    }


    public StyleSheetProperties GetStyleSheet(string className)
    {
        _classes.TryGetValue(className, out StyleSheetProperties value);
        return  value;
    }


    public void ParseUISS()
    {
        _logger.PushContext("UISSParser");
        DirectoryInfo directory = new DirectoryInfo("./");
        if (directory.Exists)
        {
            ParseDirectory(directory);
        }
        CheckInvalidClassReferences();
        _logger.PopContext();
    }


    private void ParseDirectory(DirectoryInfo directory)
    {
        foreach (DirectoryInfo subdirectory in directory.GetDirectories())
        {
            ParseDirectory(subdirectory);
        }
        FileInfo[] files = directory.GetFiles("*.uiss");
        foreach (FileInfo file in files)
        {
            ParseUISSFile(file.FullName);
        }
    }
    
    
    private void ParseUISSFile(string filePath)
    {
        XmlDocument document = new XmlDocument();
        document.XmlResolver = null;
        document.Load(filePath);
        if (document.HasChildNodes && document.ChildNodes.Count == 2 && document.ChildNodes[0]!.NodeType == XmlNodeType.XmlDeclaration && document.ChildNodes[1]!.NodeType == XmlNodeType.Element && document.ChildNodes[1].Name == "UISS")
        {
            _logger.PushContext("File '" + filePath + "'");
            _logger.PushContext("<UISS>");
            XmlNode rootNode = document.ChildNodes[1];
            foreach (XmlNode childNode in rootNode.ChildNodes)
            {
                if (childNode.NodeType == XmlNodeType.Element)
                {
                    if (childNode.Attributes != null && childNode.Attributes["name"] != null)
                    {
                        string className = childNode.Attributes["name"].Value;
                        if (_classes.ContainsKey(className))
                        {
                            _logger.Log(Logger.Level.ERROR, "Class '" + className + "' already exists.");
                            continue;
                        }
                        
                        _logger.PushContext("<Class name='" + className + "'>");
                        StyleSheetProperties properties = new StyleSheetProperties(childNode.Name, className);
                        foreach (XmlNode node in childNode.ChildNodes)
                        {
                            if (node.NodeType == XmlNodeType.Element)
                            {
                                StyleSheetProperties childProperties = ParseUISSElement((XmlElement)node);
                                if (childProperties != null)
                                {
                                    childProperties.ElementClass = className; 
                                    properties.ChildElements.Add(childProperties);
                                }
                            }
                        }
                        _classes.Add(className, properties);
                        _logger.PopContext();
                    }
                    else
                    {
                        _logger.Log(Logger.Level.ERROR, "Class node is missing attribute 'Name'.");
                    }
                }
            }
            _logger.PopContext();
            _logger.PopContext();
        }
    }


    private StyleSheetProperties ParseUISSElement(XmlElement element)
    {
        StyleSheetProperties properties = new StyleSheetProperties(element.Name, element.Attributes["class"]?.Value);
        foreach (XmlNode node in element.ChildNodes)
        {
            if (node.NodeType == XmlNodeType.Element)
            {
                if (node.Name == "Properties")
                {
                    ExtractProperties(node, properties);
                }
                else
                {
                    StyleSheetProperties childProperties = ParseUISSElement((XmlElement)node);
                    if (childProperties != null)
                    {
                        properties.ChildElements.Add(childProperties);
                    }
                }
            }
        }
        return properties;
    }

    
    private void ExtractProperties(XmlNode node, StyleSheetProperties properties)
    {
        foreach (XmlNode propertyNode in node.ChildNodes)
        {
            if (propertyNode.NodeType == XmlNodeType.Element)
            {
                properties.Properties[propertyNode.Name] = propertyNode.InnerText;
            }
        }
    }


    private void CheckInvalidClassReferences()
    {
        _logger.PushContext("Parsing UI StyleSheets");
        foreach (KeyValuePair<string, StyleSheetProperties> classPair in _classes)
        {
            string className = classPair.Key;
            _logger.PushContext("Class definition '" + className + "'");
            List<string> usedReferences = [];
            foreach (StyleSheetProperties properties in classPair.Value.ChildElements)
            {
                usedReferences.AddRange(properties.GetUsedClasses());
            }

            string badReferences = string.Join(", ", usedReferences.Distinct().Where(value => !_classes.ContainsKey(value)));
            if (badReferences != "")
            {
                _logger.Log(Logger.Level.WARN, "The following class references were used, but these classes don't exist: " + badReferences);
            }
            _logger.PopContext();
        }
        _logger.PopContext();
    }
}