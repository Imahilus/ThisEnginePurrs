using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text.RegularExpressions;
using Engine.Camera;
using Engine.Core.Properties;
using Engine.InputHandler;
using Engine.UI;
using Engine.UI.Elements;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using KeyboardInput = Engine.InputHandler.KeyboardInput;

namespace Engine.UIElements;


/**
 * An InputField is a combination of Button, NinePatch and Label, with added capabilities of taking keyboard input away from the input system when focussed.
 */
public class InputField: Button, IInputSink
{
    const string REGEX_INPUT_INTEGER_PATTERN = "^[0-9]$";
    const string REGEX_INPUT_FLOAT_PATTERN = "^[0-9]+\\.?[0-9]*$";
    private const int CURSOR_BLINK_TIME = 500;
    private const int CURSOR_OFFSET_X = 0;
    private static readonly Regex InputIntegerRestrictionsPatternRegex = new Regex(REGEX_INPUT_INTEGER_PATTERN);
    private static readonly Regex InputFloatRestrictionsPatternRegex = new Regex(REGEX_INPUT_FLOAT_PATTERN);
    
    
    private enum ElementProperties
    {
        InputConstraints, Length
    }
    
    
    protected enum InputConstraints
    {
        None, Integer, Float
    }
    
    
    protected Label Label = new Label();
    protected NinePatch NinePatch = new NinePatch();
    
    
    protected InputConstraints InputConstraint = InputConstraints.None;
    protected int Length = -1;
    private bool _focussed = false;
    private int _cursorPosition = 0;
    private static readonly Color _focusTextColor = Color.CornflowerBlue;
    private int _msLeftInBlink = CURSOR_BLINK_TIME;
    private bool _blinkVisibility = false;
    private string _labelLastValue = string.Empty;
    
    
    public InputField(UIManager uiManager, string elementClass, UIMLElement parent, Dictionary<string, string> propertyOverrides, string value) : base(uiManager, elementClass, parent, propertyOverrides, value)
    {
        NinePatch.SetUIManager(uiManager);
        NinePatch.Parent = this;
        Label.SetUIManager(uiManager);
        Label.Parent = this;
        Label.SetText(value);
    }


    public InputField()
    {
    }


    public override List<Property> GetPropertyDefinitions()
    {
        List<Property> propertyDefinitions = base.GetPropertyDefinitions();
        propertyDefinitions.AddRange([
            new Property(ElementProperties.InputConstraints.ToString(), false, "The 'InputConstraints' property must be 'None', 'Integer' or 'Float' (default 'None').", value => Enum.TryParse(typeof(InputConstraints), value, out _), SetInputConstraints, GetInputConstraints),
            new Property(ElementProperties.Length.ToString(), false, "The 'Length' property must be a valid positive integer.", value => int.TryParse(value, out int intValue) && intValue >= 0, SetLength, GetLength),
        ]);
        propertyDefinitions.AddRange(Label.GetPropertyDefinitions());
        propertyDefinitions.AddRange(NinePatch.GetPropertyDefinitions());
        return propertyDefinitions;
    }


    public override UIMLElement Duplicate()
    {
        InputField copy = new InputField
        {
            Id = Id,
            UIManager = UIManager,
            StylesheetClass = StylesheetClass,
            PropertyOverrides = PropertyOverrides,
            CapturesMouse = CapturesMouse,
            Position = Position,
            Visible = Visible,
            Width = Width,
            Height = Height,
            Padding = Padding,
            HorizontalAlignment = HorizontalAlignment,
            VerticalAlignment = VerticalAlignment,
            DefaultClass = DefaultClass,
            HoverClass = HoverClass,
            PressedClass = PressedClass,
            DisabledClass = DisabledClass,
            IsDisabled = IsDisabled,
            
            Label = (Label) Label.Duplicate(),
            NinePatch = (NinePatch) NinePatch.Duplicate(),
            Length = Length,
            InputConstraint = InputConstraint,
        };
        copy.Label.Parent = copy;
        copy.NinePatch.Parent = copy;
        Children.ForEach(child =>
        {
            if (child is UIMLElement uimlChild)
            {
                UIMLElement childCopy = uimlChild.Duplicate();
                childCopy.Parent = copy;
                copy.Children.Add(childCopy);
            }
        });
        copy._labelLastValue = copy.GetContents();
        
        return copy;
    }


    public override void OnLoad()
    {
        Label.OnLoad();
        NinePatch.OnLoad();
    }

    
    public override void OnUnload()
    {
        Label.OnUnload();
        NinePatch.OnUnload();
    }


    public override float GetInnerWidth(Element uimlElementAsking)
    {
        return GetOuterWidth();
    }

    public override float GetInnerHeight(Element uimlElementAsking)
    {
        return GetOuterHeight();
    }


    public override void OnDraw(Camera2D camera, Vector2 globalParentPosition)
    {
        NinePatch.OnDraw(camera, globalParentPosition);
        Label.OnDraw(camera, new Vector2(globalParentPosition.X + Padding.X, globalParentPosition.Y + Padding.Y));
        if(_blinkVisibility)
        {
            SpriteFont font = Label.Font;
            if(font != null)
            {
                float cursorX = 0;
                if(_cursorPosition > 0)
                {
                    cursorX = font.MeasureString(Label.GetText().Substring(0, _cursorPosition)).X;
                }
                float scale = Label.FontSize / 10f;
                Vector2 cursorLocation = new Vector2(globalParentPosition.X + Padding.X + cursorX + (CURSOR_OFFSET_X * scale), globalParentPosition.Y + Padding.Y);
                camera.DrawString(font, "|", cursorLocation, Color.White, scale);
            }
        }
    }


    public override void OnHover(bool isOver)
    {
        IsHovered = isOver;
        if(!_focussed)
        {
            SetStylesheetClass(isOver ? HoverClass : DefaultClass);
            ApplyProperties();
        }
    }


    public override void OnPress(bool isPressed)
    {
        if (!IsPressed && isPressed)
        {
            IsPressed = true;
        }
        else if (IsPressed && !isPressed)
        {
            IsPressed = false;
            _focussed = true;
            _msLeftInBlink = CURSOR_BLINK_TIME;
            _blinkVisibility = true;
            UIManager.InputMapper.SetInputSink(this);
            _cursorPosition = Label.GetText()?.Length ?? 0;
            SetStylesheetClass(PressedClass);
            ApplyProperties();
        }
        else
        {
            SetStylesheetClass(DefaultClass);
            ApplyProperties();
            string contents = GetContents();
            if(_labelLastValue != contents)
            {
                _labelLastValue = contents;
                UIManager.SendInputEvent(new InputEvent(GetUIEventElementName(), true));
            }
        }
    }


    public override void OnUpdate(int deltaInMs)
    {
        if(_focussed)
        {
            _msLeftInBlink -= deltaInMs;
            if(_msLeftInBlink <= 0)
            {
                _msLeftInBlink += CURSOR_BLINK_TIME;
                _blinkVisibility = !_blinkVisibility;
            }
        }
        foreach(KeyDebounce key in _debounceKeys)
        {
            key.Update(deltaInMs);
        }
    }


    private readonly List<KeyDebounce> _debounceKeys = new List<KeyDebounce>();
    public void UpdateInput(ImmutableArray<Keys> keyboardKeysList, ImmutableArray<MouseKeys> mouseKeysList)
    {
        if(!IsHovered && (mouseKeysList.Contains(MouseKeys.LeftButton) || mouseKeysList.Contains(MouseKeys.RightButton)))
        {
            UIManager.InputMapper.SetInputSink(null);
            return;
        }
        foreach(Keys key in keyboardKeysList)
        {
            if(!_debounceKeys.Any(value => value.Key.Equals(key)))
            {
                _debounceKeys.Add(new KeyDebounce(key));
            }
        }

        KeyDebounce[] keysToUse = _debounceKeys.FindAll(value => value.ShouldApply()).ToArray();
        foreach(KeyDebounce keyDebounce in keysToUse)
        {
            if(KEYS_NOT_TO_DEBOUNCE.Contains(keyDebounce.Key))
            {
                continue;
            }
            switch(keyDebounce.Key)
            {
                case Keys.Back:
                    if(_cursorPosition > 0)
                    {
                        Label.SetText(Label.GetText().Remove(_cursorPosition - 1, 1));
                        _cursorPosition -= 1;
                    }
                    break;
                case Keys.Delete:
                    if(Label.GetText().Length > _cursorPosition)
                    {
                        Label.SetText(Label.GetText().Remove(_cursorPosition, 1));
                    }
                    break;
                case Keys.Left:
                    _cursorPosition = int.Max(0, _cursorPosition - 1);
                    break;
                case Keys.Right:
                    _cursorPosition = int.Min(Label.GetText().Length, _cursorPosition + 1);
                    break;
                case Keys.Escape:
                case Keys.Enter:
                    UIManager.InputMapper.SetInputSink(null);
                    OnLoseFocus();
                    break;
                default:
                    if(Length < 0 || Label.GetText()?.Length < Length)
                    {
                        string keyString = KeyboardInput.GetCharacter(keysToUse.Select(value => value.Key).ToArray());
                        if(keyString.Length == 1)
                        {
                            switch(InputConstraint)
                            {
                                case InputConstraints.Integer:
                                    if(!InputIntegerRestrictionsPatternRegex.IsMatch(keyString))
                                    {
                                        continue;
                                    }
                                    break;
                                case InputConstraints.Float:
                                    if(!InputFloatRestrictionsPatternRegex.IsMatch(keyString))
                                    {
                                        continue;
                                    }
                                    break;
                            }
                            Label.SetText(Label.GetText() + keyString);
                            _cursorPosition += 1;
                        }
                    }
                    break;
            }
        }
        _debounceKeys.RemoveAll(value => !keyboardKeysList.Contains(value.Key));
    }

    
    public void OnLoseFocus()
    {
        _focussed = false;
        _blinkVisibility = false;
        _debounceKeys.Clear();
        OnPress(false);
        
        SetStylesheetClass(IsHovered ? HoverClass : DefaultClass);
        ApplyProperties();
    }
    
    
    public string GetContents()
    {
        return Label.GetText();
    }


    public void SetInputConstraints(string inputConstraintValue)
    {
        InputConstraint = (InputConstraints)Enum.Parse(typeof(InputConstraints), inputConstraintValue);
    }
    
    
    public string GetInputConstraints()
    {
        return InputConstraint.ToString();
    }
    
    
    public void SetLength(string lengthValue)
    {
        Length = int.Parse(lengthValue);
    }
    
    
    public string GetLength()
    {
        return Length.ToString();
    }
    
    
    private static readonly List<Keys> KEYS_NOT_TO_DEBOUNCE =
    [
        Keys.LeftControl,
        Keys.RightControl,
        Keys.LeftAlt,
        Keys.RightAlt,
        Keys.LeftShift,
        Keys.RightShift,
        Keys.CapsLock,
        Keys.NumLock,
    ];
    public class KeyDebounce
    {
        public readonly Keys Key;
        private int _debounceDelay;
        private int _repeatDelay;


        public KeyDebounce(Keys key)
        {
            Key = key;
            _debounceDelay =  KEYS_NOT_TO_DEBOUNCE.Contains(Key) ? -1 : InputSettingsManager.GetInstance().GetKeyDebounceDelay();
            _repeatDelay = 0;
        }
        
        
        public void Update(int deltaInMilliseconds)
        {
            if(_debounceDelay >= 0)
            {
                _debounceDelay -= int.Min(_debounceDelay, deltaInMilliseconds);
                if(_debounceDelay <= 0)
                {
                    _repeatDelay -= int.Min(_repeatDelay, deltaInMilliseconds);
                }
            }
        }
        
        
        public bool ShouldApply()
        {
            if(_debounceDelay < 0)
            {
                return true;
            }
            if(_repeatDelay == 0)
            {
                _repeatDelay = InputSettingsManager.GetInstance().GetKeyRepeatDelay();
                return true;
            }
            return false;
        }
    }
}