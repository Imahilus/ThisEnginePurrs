using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Engine.InputHandler;

public class InputMapper: IInputSettingsChangeListener
{
    private Keys[] _keyboardPressedKeys;
    private readonly HashSet<MouseKeys> _mousePressedKeys = [];
    
    private readonly List<InputMapping> _activeMappings = [];
    private readonly List<InputMapping> _mappings = [];

    private readonly Action<InputEvent> _inputEventHandler;
    
    private IInputSink _inputSink;


    public InputMapper(Action<InputEvent> inputEventHandler)
    {
        _inputEventHandler = inputEventHandler;
        InputSettingsManager.GetInstance().AddListener(this);
    }
    
    
    public void SetInputSink(IInputSink inputSink)
    {
        if(_inputSink != null && inputSink != _inputSink)
        {
            _inputSink.OnLoseFocus();
        }
        _inputSink = inputSink;
    }


    public void Update(int deltaInMs)
    {
        ProcessKeyboardInput();
        ProcessMouseInput();
        if(_inputSink != null)
        {
            if(_keyboardPressedKeys.Contains(Keys.Escape))
            {
                _inputSink.OnLoseFocus();
                _inputSink = null;
            }
            else
            {
                _inputSink.UpdateInput(_keyboardPressedKeys.ToImmutableArray(), _mousePressedKeys.ToImmutableArray());
            }
            return;
        }
        CheckForMappingsToTrigger();
        CheckForActiveMappingsToTrigger();
    }
    
    
    private void ProcessKeyboardInput()
    {
        KeyboardState keyboardState = Keyboard.GetState();
        _keyboardPressedKeys = keyboardState.GetPressedKeys();
    }

    
    private Vector2 _mousePosition = new Vector2();
    private int _mouseScrollWheelValue = 0;

    public Vector2 GetMousePosition()
    {
        MouseState mouseState = Mouse.GetState();
        _mousePosition.X = mouseState.X;
        _mousePosition.Y = mouseState.Y;
        return _mousePosition;
    }


    private void ProcessMouseInput()
    {
        MouseState mouseState = Mouse.GetState();
        ProcessMouseKey(MouseKeys.LeftButton, mouseState.LeftButton);
        ProcessMouseKey(MouseKeys.MiddleButton, mouseState.MiddleButton);
        ProcessMouseKey(MouseKeys.RightButton, mouseState.RightButton);
        ProcessMouseKey(MouseKeys.XButton1, mouseState.XButton1);
        ProcessMouseKey(MouseKeys.XButton2, mouseState.XButton2);
        
        int mouseScrollWheelDelta = mouseState.ScrollWheelValue - _mouseScrollWheelValue;
        _mouseScrollWheelValue = mouseState.ScrollWheelValue;
        if(mouseScrollWheelDelta > 0)
        {
            _mousePressedKeys.Add(MouseKeys.ScrollUp);
            _mousePressedKeys.Remove(MouseKeys.ScrollDown);
        } 
        else if (mouseScrollWheelDelta < 0)
        {
            _mousePressedKeys.Add(MouseKeys.ScrollDown);
            _mousePressedKeys.Remove(MouseKeys.ScrollUp);
        } 
        else
        {
            _mousePressedKeys.Remove(MouseKeys.ScrollDown);
            _mousePressedKeys.Remove(MouseKeys.ScrollUp);
        }
    }


    private void ProcessMouseKey(MouseKeys key, ButtonState state)
    {
        if (state == ButtonState.Pressed)
        {
            _mousePressedKeys.Add(key);
        }
        else
        {
            _mousePressedKeys.Remove(key);
        }
    }


    private void CheckForMappingsToTrigger()
    {
        foreach (InputMapping mapping in _mappings)
        {
            if (_activeMappings.Contains(mapping) || _keyboardPressedKeys.Length + _mousePressedKeys.Count != mapping.Inputs.Count)
            {
                continue;
            }
            bool allInputsSatisfied = true;
            foreach (IInput input in mapping.Inputs)
            {
                switch (input)
                {
                    case KeyboardInput keyboardInput:
                    {
                        if (!_keyboardPressedKeys.Contains(keyboardInput.Key))
                        {
                            allInputsSatisfied = false;
                        }
                        break;
                    }
                    case MouseInput mouseInput:
                    {
                        if (!_mousePressedKeys.Contains(mouseInput.Key))
                        {
                            allInputsSatisfied = false;
                        }
                        break;
                    }
                }
                if(!allInputsSatisfied)
                {
                    break;
                }
            }

            if (allInputsSatisfied)
            {
                _activeMappings.Add(mapping);
                SendInputEvent(new InputEvent(mapping.Action, true));
            }
        }
    }


    private void CheckForActiveMappingsToTrigger()
    {
        List<InputMapping> mappingsToRemove = [];
        foreach (InputMapping mapping in _activeMappings)
        {
            bool allInputsSatisfied = true;
            foreach (IInput input in mapping.Inputs)
            {
                switch (input)
                {
                    case KeyboardInput keyboardInput:
                    {
                        if (!_keyboardPressedKeys.Contains(keyboardInput.Key))
                        {
                            allInputsSatisfied = false;
                        }
                        break;
                    }
                    case MouseInput mouseInput:
                    {
                        if (!_mousePressedKeys.Contains(mouseInput.Key))
                        {
                            allInputsSatisfied = false;
                        }
                        break;
                    }
                }
                if(!allInputsSatisfied)
                {
                    break;
                }
            }

            if (!allInputsSatisfied)
            {
                mappingsToRemove.Add(mapping);
                SendInputEvent(new InputEvent(mapping.Action, false));
            }
        }

        foreach (InputMapping mapping in mappingsToRemove)
        {
            _activeMappings.Remove(mapping);
        }
    }


    private void SendInputEvent(InputEvent inputEvent)
    {
        _inputEventHandler?.Invoke(inputEvent);
    }


    public void OnSettingsChanged(string managerName, string action, InputMapping mapping)
    {
        InputMapping currentMapping = _mappings.FirstOrDefault(existingMapping => existingMapping.Action == action);
        if (currentMapping != null)
        {
            currentMapping.Inputs.Clear();
            currentMapping.Inputs.AddRange(mapping.Inputs);
        }
        else
        {
            _mappings.Add(mapping);
        }
    }


    public void OnSettingsChanged(string managerName, string settingName, string newValue)
    {
        if (managerName == InputSettingsManager.ManagerName)
        {
            InputMapping mapping = _mappings.FirstOrDefault(mapping => mapping.Action == settingName);
            if (mapping != null)
            {
                mapping.Inputs.Clear();
            }
            else
            {
                mapping = new InputMapping([], settingName);
                _mappings.Add(mapping);
            }
            string[] newInputStrings = newValue.Split(',');
            foreach (string newInputString in newInputStrings)
            {
                string[] parts = newInputString.Split('-');
                if (parts.Length == 2)
                {
                    switch (parts[0])
                    {
                        case "Mouse":
                            if (Enum.TryParse(parts[1], out MouseKeys mouseKey))
                            {
                                mapping.Inputs.Add(new MouseInput(mouseKey));
                            }
                            break;
                        case "Keyboard":
                            if (Enum.TryParse(parts[1], out Keys keyboardKey))
                            {
                                mapping.Inputs.Add(new KeyboardInput(keyboardKey));
                            }
                            break;
                    }
                }
            }
        }
    }
}