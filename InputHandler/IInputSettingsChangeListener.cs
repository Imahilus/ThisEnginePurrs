using Engine.Settings;

namespace Engine.InputHandler;

public interface IInputSettingsChangeListener : ISettingsChangeListener
{
    public void OnSettingsChanged(string managerName, string action, InputMapping mapping);
}