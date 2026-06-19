using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Engine.Animations;
using Engine.Core.Properties;
using Engine.InputHandler;
using Engine.UI;
using Engine.UI.Elements;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Engine.Core.Screens;

public class Screen
{
    public readonly string Name;
    public readonly ScreenManager ScreenManager;
    private readonly List<Task> _activeTasks = new List<Task>();
    private Animation _activeAnimation;
    private bool _isLoading = false;
    public bool IsLoaded { get; private set; }
    private Action _onLoadingDone;
    private bool _isUnloading = false;
    private Action _onUnloadingDone;
    protected readonly ContentManager ContentManager;
    
    
    public Screen(ScreenManager manager, string name, ContentManager contentManager = null)
    {
        ScreenManager= manager;
        Name = name;
        IsLoaded = false;
        ContentManager = contentManager;
    }


    public void Update(int deltaInMs)
    {
        if (_isLoading)
        {
            if (_activeTasks.Count == 0)
            {
                _activeTasks.Add(Task.Run(OnLoad));
                _activeAnimation = GetLoadAnimation();
                _activeAnimation?.Play();
            }
            else
            {
                bool allTasksCompleted = true;
                foreach (var task in _activeTasks)
                {
                    if(!task.IsCompleted)
                    {
                        allTasksCompleted = false;
                    }
                }
                if (allTasksCompleted && (_activeAnimation == null || !_activeAnimation.IsPlaying))
                {
                    _activeTasks.Clear();
                    _activeAnimation = null;
                    _isLoading = false;
                    IsLoaded = true;
                    _onLoadingDone?.Invoke();
                }
            }
        }
        else if (_isUnloading)
        {
            
            if (_activeTasks.Count == 0)
            {
                _activeTasks.Add(Task.Run(OnUnload));
                _activeAnimation = GetUnloadAnimation();
                _activeAnimation?.Play();
            }
            else
            {
                bool allTasksCompleted = true;
                foreach (var task in _activeTasks)
                {
                    if(!task.IsCompleted)
                    {
                        allTasksCompleted = false;
                    }
                }
                if (allTasksCompleted && (_activeAnimation == null || !_activeAnimation.IsPlaying))
                {
                    _activeTasks.Clear();
                    _activeAnimation = null;
                    _isUnloading = false;
                    IsLoaded = false;
                    _onUnloadingDone?.Invoke();
                }
            }
        }
        else if (IsLoaded)
        {
            OnUpdate(deltaInMs);
        }
    }


    public virtual void OnUpdate(int deltaInMs)
    {
    }

    
    public void Draw(SpriteBatch spriteBatch)
    {
        if (_isLoading || _isUnloading || IsLoaded)
        {
            OnDraw(spriteBatch);
        }
    }


    public virtual void OnDraw(SpriteBatch spriteBatch)
    {
    }


    public virtual bool OnInputEvent(InputEvent inputEvent)
    {
        return false;
    }
    
    
    public bool DelegateProcessInputEvent(InputEvent inputEvent)
    {
        if (IsLoaded)
        {
            return OnInputEvent(inputEvent);
        }
        return false;
    }


    public void Load(Action onLoadingDone = null)
    {
        if (!_isLoading && !_isUnloading)
        {
            _onLoadingDone = onLoadingDone;
            _isLoading = true;
        }
    }


    public void Unload(Action onUnloadingDone = null)
    {
        if (!_isLoading && !_isUnloading)
        {
            _onUnloadingDone = onUnloadingDone;
            _isUnloading = true;
        }
    }

    public virtual void OnLoad()
    {
    }


    public virtual Animation GetLoadAnimation()
    {
        return null;
    }
    

    public virtual void OnUnload()
    {
    }


    public virtual Animation GetUnloadAnimation()
    {
        return null;
    }


    public sealed override bool Equals(object obj)
    {
        if (obj is Screen screen)
        {
            return screen.Name == Name;
        }

        return false;
    }

    
    public sealed override int GetHashCode()
    {
        return (Name != null ? Name.GetHashCode() : 0);
    }
    
    
    public Element CreateRootElement(UIManager manager)
    {
        Element element = new Element(manager);
        element.Width = new AbsoluteOrRelativeDimension("100%");
        element.Height = new AbsoluteOrRelativeDimension("100%");
        return element;
    }
}