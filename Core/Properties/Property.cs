using System;

namespace Engine.Core.Properties;

public class Property
{
    public string Name;
    public bool Required;
    
    public string ErrorMessage;
    private readonly Func<string, bool> _checkTypeDelegate;
    private readonly Action<string> _processValueDelegate;
    private readonly Func<object> _getValueDelegate;


    public Property(string name, bool required, string errorMessage, Func<string, bool> checkTypeDelegate, Action<string> processValueDelegate, Func<object> getValueDelegate)
    {
        Name = name;
        Required = required;
        ErrorMessage = errorMessage;
        _checkTypeDelegate = checkTypeDelegate;
        _processValueDelegate = processValueDelegate;
        _getValueDelegate = getValueDelegate;
    }


    public bool PropertyCanBeAssignedFromThisValue(string value)
    {
        return _checkTypeDelegate(value);
    }


    public void SetValue(string value)
    {
        _processValueDelegate(value);
    }


    public object GetValue()
    {
        return _getValueDelegate();
    }
}