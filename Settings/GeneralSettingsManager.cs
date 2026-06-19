using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Xml;
using Engine.Log;
using Engine.Persistence;
using Microsoft.Xna.Framework;

namespace Engine.Settings;


/**
 * <
 */
public class GeneralSettingsManager: ISettingsChangeListener
{
    private const string SettingsFile = "settings.xml";
    private readonly Logger _logger = new Logger();
    private readonly List<SettingsManager> _settingsManagers = [];
    private readonly PersistenceManager _persistenceManager;


    public GeneralSettingsManager(PersistenceManager persistenceManager)
    {
        _persistenceManager = persistenceManager;
        _logger.PushContext("GeneralSettingsManager");
        LoadSettingsManagers();
        bool loadSuccess = Load();
        if (!loadSuccess)
        {
            //Can be either due to a corrupted XML file, or first boot when the settings aren't saved yet
            Save();
        }
    }


    private void LoadSettingsManagers()
    {
        IEnumerable<Type> types = AppDomain.CurrentDomain.GetAssemblies().SelectMany(assembly => assembly.GetTypes())
            .Where(type => type.IsClass && !type.IsAbstract && type.IsSubclassOf(typeof(SettingsManager)));

        foreach (Type type in types)
        {
            ConstructorInfo emptyConstructor = type.GetConstructor(Type.EmptyTypes);
            if (emptyConstructor != null)
            {
                SettingsManager manager = (SettingsManager)emptyConstructor.Invoke(null);
                manager.AddListener(this);
                _settingsManagers.Add(manager);
                _logger.Log(Logger.Level.DEBUG, "SettingsManager '" + type.FullName + "' has been loaded.");
            }
            else
            {
                _logger.Log(Logger.Level.ERROR, "SettingsManager '" + type.FullName + "' is missing an empty constructor and has to be ignored.");
            }
        }
    }


    private void Save()
    {
        XmlDocument document = new XmlDocument();
        document.XmlResolver = null;
        document.AppendChild(document.CreateXmlDeclaration("1.0", "utf-8", null));
        foreach (SettingsManager manager in _settingsManagers)
        {
            document.AppendChild(manager.SerializeWithManagerHeader(document));
        }

        _persistenceManager.Store(SettingsFile, document.OuterXml);
    }


    private bool Load()
    {
        string content = _persistenceManager.Load(SettingsFile);
        if (content == null)
        {
            return false;
        }
        XmlDocument document = new XmlDocument();
        document.XmlResolver = null;
        try
        {
            document.LoadXml(content);
            foreach (XmlNode childNode in document.ChildNodes)
            {
                if (childNode.NodeType != XmlNodeType.XmlDeclaration)
                {
                    foreach (SettingsManager manager in _settingsManagers)
                    {
                        if (manager.CanDeserialize(childNode))
                        {
                            manager.Deserialize(childNode);
                            break;
                        }
                    }
                }
            }
        }
        catch (XmlException exception)
        {
            _logger.Log(Logger.Level.FATAL, "Settings file does not contain valid XML! error: '" + exception.Message + "'.");
            return false;
        }
        return true;
    }

    
    public void OnSettingsChanged(string managerName, string settingName, string newValue)
    {
        Save();
    }

    
    public void OnSettingsChanged(string managerName, string settingName, int newValue)
    {
        Save();
    }

    
    public void OnSettingsChanged(string managerName, string settingName, float newValue)
    {
        Save();
    }

    
    public void OnSettingsChanged(string managerName, string settingName, Vector2 newValue)
    {
        Save();
    }

    
    public void OnSettingsChanged(string managerName, string settingName, Color newValue)
    {
        Save();
    }
}