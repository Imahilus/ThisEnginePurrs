using System.Collections.Generic;
using System.IO;
using System.Xml;
using Engine.Log;
using Microsoft.Xna.Framework.Content;

namespace Engine.Animations;

public class AMLParser
{
    private readonly Logger _logger;
    private readonly ContentManager _contentManager;
    private readonly Dictionary<string, AnimationDefinition> _animations = [];
    
    
    public AMLParser(Logger logger, ContentManager contentManager)
    {
        _logger = logger;
        _contentManager = contentManager;
    }


    public void ParseAML()
    {
        _logger.PushContext("AMLParser");
        DirectoryInfo directory = new DirectoryInfo(_contentManager.RootDirectory + "/UI");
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
        FileInfo[] files = directory.GetFiles("*.aml");
        foreach (FileInfo file in files)
        {
            ParseAMLFile(file.FullName);
        }
    }


    public AnimationDefinition GetAnimationDefinition(string name)
    {
        if (_animations.ContainsKey(name))
        {
            return _animations[name];
        }
        _logger.Log(Logger.Level.ERROR, "Could not find animation definition '" + name + "'.");
        return null;
    }


    private void ParseAMLFile(string filePath)
    {
        XmlDocument document = new XmlDocument();
        document.XmlResolver = null;
        document.Load(filePath);
        if (document.HasChildNodes && document.ChildNodes.Count == 2 && document.ChildNodes[0]!.NodeType == XmlNodeType.XmlDeclaration && document.ChildNodes[1]!.NodeType == XmlNodeType.Element && document.ChildNodes[1].Name == "UIML")
        {
            _logger.PushContext("File '" + filePath + "'");
            _logger.PushContext("<AML>");
            XmlNode rootNode = document.ChildNodes[1];
            foreach (XmlNode childNode in rootNode.ChildNodes)
            {
                if (childNode.NodeType == XmlNodeType.Element && childNode.Name == "Animation")
                {
                    if (childNode.Attributes != null && childNode.Attributes["name"] != null && childNode.Attributes["duration"] != null)
                    {
                        string animationName = childNode.Attributes["name"].Value;
                        if (!int.TryParse(childNode.Attributes["duration"].Value, out int animationDuration) && animationDuration >= 0)
                        {
                            _logger.Log(Logger.Level.ERROR, "AML parsing error: Animation with name '" + animationName + "' has a duration that isn't a positive integer value.");
                            continue;
                        }
                        if (_animations.ContainsKey(animationName))
                        {
                            _logger.Log(Logger.Level.ERROR, "AML parsing error: Animation with name '" + animationName + "' already exists.");
                            continue;
                        }
                        
                        _logger.PushContext("<Animation name='" + animationName + "'>");

                        Dictionary<string, List<AnimationKeyframe>> frames = [];
                        foreach (XmlNode propertyNode in childNode.ChildNodes)
                        {
                            if (propertyNode.NodeType == XmlNodeType.Element)
                            {
                                string propertyName = propertyNode.Name;
                                frames[propertyName] = [];
                                foreach (XmlNode frameNode in propertyNode.ChildNodes)
                                {
                                    if (frameNode.NodeType == XmlNodeType.Element)
                                    {
                                        if(frameNode.Attributes?["timestamp"] != null && int.TryParse(frameNode.Attributes?["timestamp"].Value, out int frameTimestamp) && frameTimestamp >= 0)
                                        {
                                            string value = frameNode.ChildNodes.Count == 1 && frameNode.ChildNodes[0]!.NodeType == XmlNodeType.Text ? frameNode.InnerText : null;
                                            if (!string.IsNullOrEmpty(value))
                                            {
                                                frames[propertyName].Add(new AnimationKeyframe(frameTimestamp, value));
                                            }
                                            else
                                            {
                                                _logger.Log(Logger.Level.ERROR, "AML parsing error: Animation with name '" + animationName + "', for property '" + propertyName + "' has a frame with timestamp '" + frameTimestamp + "' that is missing a value; this frame will be ignored.");
                                            }
                                        }
                                        else
                                        {
                                            _logger.Log(Logger.Level.ERROR, "AML parsing error: Animation with name '" + animationName + "', for property '" + propertyName + "' has a frame with an invalid timestamp of '" + frameNode.Attributes?["timestamp"]?.Value + "'.");
                                        }
                                    }
                                }

                            }
                        }
                        _animations[animationName] = new AnimationDefinition(animationName, animationDuration, frames);
                        _logger.PopContext();
                    }
                    else
                    {
                        _logger.Log(Logger.Level.ERROR, "AML parsing error: Animation node is missing attribute 'Name'");
                    }
                }
            }
            _logger.PopContext();
            _logger.PopContext();
        }
    }
}