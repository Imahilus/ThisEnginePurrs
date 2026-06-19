using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Engine.Settings;
using Microsoft.Xna.Framework.Input;

namespace Engine.InputHandler;

public class InputSettingsManager: SettingsManager
{
    private const string INPUT_KEYBOARD_ELEMENT = "Keyboard";
    private const string INPUT_MOUSE_ELEMENT = "Mouse";
    
    
    public const string ManagerName = "Input";
    private static InputSettingsManager _instance;


    public enum GenericInputActions
    {
        UIClick,
    }
    
    
    public enum Settings
    {
        KeyDebounceDelay,
        KeyRepeatDelay,
    }

    
    private readonly HashSet<InputMapping> _inputs = [];
    private int _keyDebounceDelay = 300;
    private int _keyRepeatDelay = 100;
    
    
    public InputSettingsManager() : base(ManagerName)
    {
        _instance = this;
        
        AddNewInput(GenericInputActions.UIClick.ToString(), MouseKeys.LeftButton);
    }


    public void AddNewInput(InputMapping inputMapping)
    {
        if(inputMapping == null) { return; }
        if (_instance._inputs.All(input => input.Action != inputMapping.Action))
        {
            _instance._inputs.Add(inputMapping);
            _instance.OnSettingChanged(inputMapping.Action, inputMapping.ToString());
            
            foreach (ISettingsChangeListener listener in GetListeners())
            {
                if(listener is IInputSettingsChangeListener inputSettingsChangeListener)
                {
                    inputSettingsChangeListener.OnSettingsChanged(Name, inputMapping.Action, inputMapping);
                }
            }
        }
    }
    
    
    public void AddNewInput(string action, Keys keyboardKey)
    {
        AddNewInput(new InputMapping([new KeyboardInput(keyboardKey)], action));
    }
    
    
    public void AddNewInput(string action, List<Keys> keyboardKeys)
    {
        AddNewInput(new InputMapping(keyboardKeys.Select(IInput (key) => new KeyboardInput(key)).ToList(), action));
    }
    
    
    public void AddNewInput(string action, MouseKeys mouseKey)
    {
        AddNewInput(new InputMapping([new MouseInput(mouseKey)], action));
    }
    
    
    public void SetKeyDebounceDelay(int debounceDelay)
    {
        OnSettingChanged(Settings.KeyDebounceDelay.ToString(), debounceDelay);
    }
    
    
    public int GetKeyDebounceDelay()
    {
        return _keyDebounceDelay;
    }
    
    
    public void SetKeyRepeatDelay(int repeatDelay)
    {
        OnSettingChanged(Settings.KeyRepeatDelay.ToString(), repeatDelay);
    }
    
    
    public int GetKeyRepeatDelay()
    {
        return _keyRepeatDelay;
    }


    public static InputSettingsManager GetInstance()
    {
        return _instance;
    }
    
    
    public void AddListener(IInputSettingsChangeListener listener)
    {
        base.AddListener(listener);
        foreach(InputMapping input in _inputs)
        {
            listener.OnSettingsChanged(this.Name, input.Action, input);
        }
    }


    public override void Serialize(XmlElement managerRootElement)
    {
        XmlDocument document = managerRootElement.OwnerDocument;
        foreach (InputMapping inputMapping in _inputs)
        {
            XmlElement actionElement = document.CreateElement(inputMapping.Action);
            foreach(IInput input in inputMapping.Inputs)
            {
                if(input is KeyboardInput keyboardInput)
                {
                    XmlElement keyboardElement = document.CreateElement(INPUT_KEYBOARD_ELEMENT);
                    keyboardElement.AppendChild(document.CreateTextNode(keyboardInput.Key.ToString()));
                } else if(input is MouseInput mouseInput)
                {
                    XmlElement mouseElement = document.CreateElement(INPUT_MOUSE_ELEMENT);
                    mouseElement.AppendChild(document.CreateTextNode(mouseInput.Key.ToString()));
                }
            }
            actionElement.AppendChild(document.CreateTextNode(inputMapping.ToString()));
            managerRootElement.AppendChild(actionElement);
        }
    }

    
    public override void Deserialize(XmlNode xmlNode)
    {
        if (xmlNode.NodeType == XmlNodeType.Element)
        {
            XmlElement managerElement = xmlNode as XmlElement;
            foreach (XmlNode child in managerElement!.ChildNodes)
            {
                if (child.NodeType == XmlNodeType.Element && child.HasChildNodes)
                {
                    string action = child.Name;
                    List<IInput> inputs = new List<IInput>();
                    foreach (XmlNode inputChildNode in child.ChildNodes)
                    {
                        if(inputChildNode is XmlElement keyboardInputElement && keyboardInputElement.Name == INPUT_KEYBOARD_ELEMENT && keyboardInputElement.FirstChild is XmlText keyboardInputKeyText)
                        {
                            if(Keys.TryParse(keyboardInputKeyText.Value, out Keys keys))
                            {
                                inputs.Add(new KeyboardInput(keys));
                            }
                        } else if(inputChildNode is XmlElement mouseInputElement && mouseInputElement.Name == INPUT_KEYBOARD_ELEMENT && mouseInputElement.FirstChild is XmlText mouseInputKeyText)
                        {
                            if(MouseKeys.TryParse(mouseInputKeyText.Value, out MouseKeys mouseKeys))
                            {
                                inputs.Add(new MouseInput(mouseKeys));
                            }
                        }
                    }
                    if(inputs.Count > 0)
                    {
                        InputMapping inputMapping = new InputMapping(inputs, action);
                        AddNewInput(inputMapping);
                    }
                }
            }
        }
    }
}