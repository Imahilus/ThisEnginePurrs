using System;
using System.Collections.Generic;
using System.Linq;
using Engine.Log;
using Microsoft.Xna.Framework.Input;

namespace Engine.InputHandler;

public class KeyboardInput: IInput
{
    public readonly Keys Key;


    public KeyboardInput(Keys key)
    {
        Key = key;
    }


    private static readonly Dictionary<Keys, char> KEYBOARD_TO_CHAR_MAPPINGS = new Dictionary<Keys, char>()
    {
        { Keys.Q, 'q' },
        { Keys.W, 'w' },
        { Keys.E, 'e' },
        { Keys.R, 'r' },
        { Keys.T, 't' },
        { Keys.Y, 'y' },
        { Keys.U, 'u' },
        { Keys.I, 'i' },
        { Keys.O, 'o' },
        { Keys.P, 'p' },
        { Keys.A, 'a' },
        { Keys.S, 's' },
        { Keys.D, 'd' },
        { Keys.F, 'f' },
        { Keys.G, 'g' },
        { Keys.H, 'h' },
        { Keys.J, 'j' },
        { Keys.K, 'k' },
        { Keys.L, 'l' },
        { Keys.Z, 'z' },
        { Keys.X, 'x' },
        { Keys.C, 'c' },
        { Keys.V, 'v' },
        { Keys.B, 'b' },
        { Keys.N, 'n' },
        { Keys.M, 'm' },
        { Keys.D0, '0' },
        { Keys.D1, '1' },
        { Keys.D2, '2' },
        { Keys.D3, '3' },
        { Keys.D4, '4' },
        { Keys.D5, '5' },
        { Keys.D6, '6' },
        { Keys.D7, '7' },
        { Keys.D8, '8' },
        { Keys.D9, '9' },
        { Keys.OemBackslash, '\\' },
        { Keys.OemComma, ',' },
        { Keys.OemMinus, '-' },
        { Keys.OemPeriod, '.' },
        { Keys.OemPipe, '\\' },
        { Keys.OemPlus, '=' },
        { Keys.OemQuestion, '/' },
        { Keys.OemQuotes, '\''  },
        { Keys.OemSemicolon, ';' },
        { Keys.OemTilde, '`' },
        { Keys.OemCloseBrackets, ']' },
        { Keys.OemOpenBrackets, '[' },
        { Keys.NumPad0, '0' },
        { Keys.NumPad1, '1' },
        { Keys.NumPad2, '2' },
        { Keys.NumPad3, '3' },
        { Keys.NumPad4, '4' },
        { Keys.NumPad5, '5' },
        { Keys.NumPad6, '6' },
        { Keys.NumPad7, '7' },
        { Keys.NumPad8, '8' },
        { Keys.NumPad9, '9' },
    };
    private static readonly Dictionary<Keys, char> KEYBOARD_TO_SHIFTED_CHAR_MAPPINGS = new Dictionary<Keys, char>()
    {
        { Keys.Q, 'Q' },
        { Keys.W, 'W' },
        { Keys.E, 'E' },
        { Keys.R, 'R' },
        { Keys.T, 'T' },
        { Keys.Y, 'Y' },
        { Keys.U, 'U' },
        { Keys.I, 'I' },
        { Keys.O, 'O' },
        { Keys.P, 'P' },
        { Keys.A, 'A' },
        { Keys.S, 'S' },
        { Keys.D, 'D' },
        { Keys.F, 'F' },
        { Keys.G, 'G' },
        { Keys.H, 'H' },
        { Keys.J, 'J' },
        { Keys.K, 'K' },
        { Keys.L, 'L' },
        { Keys.Z, 'Z' },
        { Keys.X, 'X' },
        { Keys.C, 'C' },
        { Keys.V, 'V' },
        { Keys.B, 'B' },
        { Keys.N, 'N' },
        { Keys.M, 'M' },
        { Keys.D0, ')' },
        { Keys.D1, '!' },
        { Keys.D2, '@' },
        { Keys.D3, '#' },
        { Keys.D4, '$' },
        { Keys.D5, '%' },
        { Keys.D6, '^' },
        { Keys.D7, '&' },
        { Keys.D8, '*' },
        { Keys.D9, '(' },
        { Keys.OemBackslash, '\\' },
        { Keys.OemComma, '<' },
        { Keys.OemMinus, '_' },
        { Keys.OemPeriod, '>' },
        { Keys.OemPipe, '|' },
        { Keys.OemPlus, '+' },
        { Keys.OemQuestion, '?' },
        { Keys.OemQuotes, '"'  },
        { Keys.OemSemicolon, ':' },
        { Keys.OemTilde, '~' },
        { Keys.OemCloseBrackets, '}' },
        { Keys.OemOpenBrackets, '{' },
    };
    private static readonly List<Keys> KEYBOARD_NUMPAD_MAPPINGS = new List<Keys>()
    {
        Keys.NumPad0,
        Keys.NumPad1,
        Keys.NumPad2,
        Keys.NumPad3,
        Keys.NumPad4,
        Keys.NumPad5,
        Keys.NumPad6,
        Keys.NumPad7,
        Keys.NumPad8,
        Keys.NumPad9,
    };
    
    
    /**
     * Get the character for the pressed keys. Only the first non-control key is used to determine this.
     * The character is returned in string format, an empty string signifying no character could be determined.
     */
    public static string GetCharacter(Keys[] keys)
    {
        bool control = false;
        bool alt = false;
        bool shift = false;
        bool capslock = false;
        bool numlock = false;
        foreach(Keys key in keys)
        {
            switch(key)
            {
                case Keys.LeftShift:
                case Keys.RightShift:
                    shift = true;
                    break;
                case Keys.LeftControl:
                case Keys.RightControl:
                    control = true;
                    break;
                case Keys.LeftAlt:
                case Keys.RightAlt:
                    alt = true;
                    break;
                case Keys.CapsLock:
                    capslock = true;
                    break;
                case Keys.NumLock:
                    numlock = true;
                    break;
            }
        }
        Keys keyToMap = keys.FirstOrDefault(key => KEYBOARD_TO_CHAR_MAPPINGS.Keys.Contains(key), Keys.None);
        if(keyToMap != Keys.None)
        {
            if(control || alt)
            {
                return "";
            }
            if(KEYBOARD_NUMPAD_MAPPINGS.Contains(keyToMap))
            {
                return numlock ? KEYBOARD_TO_CHAR_MAPPINGS[keyToMap].ToString() : "";
            }
            bool alphabetic = (int) keyToMap >= 65 && (int) keyToMap <= 90;
            bool shiftMapping = (shift && !capslock) || (shift && !alphabetic) || (!shift && capslock && alphabetic);
            return shiftMapping ? KEYBOARD_TO_SHIFTED_CHAR_MAPPINGS[keyToMap].ToString() : KEYBOARD_TO_CHAR_MAPPINGS[keyToMap].ToString(); 
        }
        return "";
    }
}