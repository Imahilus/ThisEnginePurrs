using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework;

namespace Engine.Settings;


/**
 * <summary>
 * Base class for any settings class.
 * These are quasi-singletons; the GeneralSettingsManager scans the assemblies for any class that extends this class and
 * will instantiate it through an empty public constructor.
 * The use of these SettingsManagers is very simple; get an instance through the GetInstance() static method, and
 * call the setter methods of the properties you want to set on the SettingsManager.
 * The setter method should set the value and then call the OnSettingChanged method for the property,
 * this will also loop the value back to any class that listens for these property changes.
 * Any default values set this way will be ignored if there is a persisted value for that setting the next time the
 * game is loaded.
 * </summary>
 */
public abstract class SettingsManager
{
    protected readonly string Name;
    private readonly List<ISettingsChangeListener> _listeners = [];


    protected SettingsManager(string name)
    {
        Name = name;
    }


    public void OnSettingChanged(string propertyName, string value)
    {
        foreach (ISettingsChangeListener listener in _listeners)
        {
            listener.OnSettingsChanged(Name, propertyName, value);
        }
    }


    public void OnSettingChanged(string propertyName, int value)
    {
        foreach (ISettingsChangeListener listener in _listeners)
        {
            listener.OnSettingsChanged(Name, propertyName, value);
        }
    }


    public void OnSettingChanged(string propertyName, float value)
    {
        foreach (ISettingsChangeListener listener in _listeners)
        {
            listener.OnSettingsChanged(Name, propertyName, value);
        }
    }


    public void OnSettingChanged(string propertyName, Vector2 value)
    {
        foreach (ISettingsChangeListener listener in _listeners)
        {
            listener.OnSettingsChanged(Name, propertyName, value);
        }
    }


    public void OnSettingChanged(string propertyName, Color value)
    {
        foreach (ISettingsChangeListener listener in _listeners)
        {
            listener.OnSettingsChanged(Name, propertyName, value);
        }
    }


    public void AddListener(ISettingsChangeListener listener)
    {
        _listeners.Add(listener);
    }


    public void RemoveListener(ISettingsChangeListener listener)
    {
        _listeners.Remove(listener);
    }
    
    
    protected List<ISettingsChangeListener> GetListeners()
    {
        return _listeners;
    }
    

    public XmlElement SerializeWithManagerHeader(XmlDocument document)
    {
        XmlElement managerRootElement = document.CreateElement(Name);
        Serialize(managerRootElement);
        return managerRootElement;
    }
    
    
    public abstract void Serialize(XmlElement managerRootElement);


    public bool CanDeserialize(XmlNode xmlNode)
    {
        return xmlNode.NodeType == XmlNodeType.Element && xmlNode.Name == Name;
    }


    public abstract void Deserialize(XmlNode xmlNode);
}