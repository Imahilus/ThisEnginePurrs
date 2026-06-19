using System.Text.RegularExpressions;

namespace Engine.Core.Properties;

public class AbsoluteOrRelativeDimension
{
    private static readonly Regex AbsoluteOrRelativeRegex = new("(?:^\\d{1,3}%$)|(?:^\\d+\\.?\\d*$)");
    
    public float Value = 0;
    public bool IsRelative = false;

    
    public AbsoluteOrRelativeDimension(string value)
    {
        SetValue(value);
    }

    
    public static bool IsOfThisType(string value)
    {
        return AbsoluteOrRelativeRegex.IsMatch(value) &&
               (!value.Contains('%') || int.Parse(value.Replace("%", null)) <= 100);
    }


    public void SetValue(string value)
    {
        if (IsOfThisType(value))
        {
            IsRelative = value.Contains("%");
            if (IsRelative)
            {
                Value = int.Parse(value.Replace("%", null));
            } else
            {
                Value = float.Parse(value);
            }
        }
    }
}