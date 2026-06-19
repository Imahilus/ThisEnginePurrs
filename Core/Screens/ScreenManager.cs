using System.Collections.Generic;
using System.Linq;
using Engine.InputHandler;
using Microsoft.Xna.Framework.Graphics;

namespace Engine.Core.Screens;

public class ScreenManager
{
    private readonly HashSet<Screen> _screens = [];
    private Screen _currentScreen;
    private Screen _screenToTransitionTo;


    public bool AddScreen(Screen screen)
    {
        return _screens.Add(screen);
    }


    public bool GoToScreen(string name)
    {
        return GoToScreen(_screens.FirstOrDefault(screen => screen.Name == name));
    }


    public bool GoToScreen(Screen screen)
    {
        if (screen == null || _screenToTransitionTo != null)
        {
            return false;
        }
        if (_screenToTransitionTo != null)
        {
            return false;
        }

        _screenToTransitionTo = screen;
        if (_screenToTransitionTo == null)
        {
            return false;
        }
        if (_currentScreen != null)
        {
            if (_currentScreen.IsLoaded)
            {
                _currentScreen.Unload(TransitionIntoNewScreen);
            }
        }
        else
        {
            TransitionIntoNewScreen();
        }

        return true;
    }


    public bool ProcessInputEvent(InputEvent inputEvent)
    {
        return _currentScreen != null && _currentScreen.DelegateProcessInputEvent(inputEvent);
    }


    public void Update(int deltaInMs)
    {
        _currentScreen?.Update(deltaInMs);
    }


    public void Draw(SpriteBatch spriteBatch)
    {
        _currentScreen?.Draw(spriteBatch);
    }


    private void TransitionIntoNewScreen()
    {
        _currentScreen = _screenToTransitionTo;
        _currentScreen.Load();
        _screenToTransitionTo = null;
    }
}