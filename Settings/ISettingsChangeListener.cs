using Microsoft.Xna.Framework;

namespace Engine.Settings;

public interface ISettingsChangeListener
{
    public void OnSettingsChanged(string managerName, string settingName, string newValue)
    {
    }
    
    public void OnSettingsChanged(string managerName, string settingName, int newValue)
    {
    }
    
    public void OnSettingsChanged(string managerName, string settingName, float newValue)
    {
    }
    
    public void OnSettingsChanged(string managerName, string settingName, Vector2 newValue)
    {
    }
    
    public void OnSettingsChanged(string managerName, string settingName, Color newValue)
    {
    }
}