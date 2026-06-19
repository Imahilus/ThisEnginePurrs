using Engine.Animations;
using Engine.Camera;
using Engine.Core.Screens;
using Engine.InputHandler;
using Engine.Persistence;
using Engine.Settings;
using Engine.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Engine.Core;

public class BaseGame : Game
{
    
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    public PersistenceManager PersistenceManager { get; private set; }
    private GeneralSettingsManager _generalSettingsManager;
    public InputMapper InputMapper { get; private set; }
    public UIManager UIManager { get; private set; }
    public AnimationsManager AnimationsManager { get; private set; }
    public ScreenManager ScreenManager { get; private set; }
    public FontManager FontManager { get; private set; }
    
    private static bool _exit = false;

    
    public BaseGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        _graphics.PreferredBackBufferWidth = 800;
        _graphics.PreferredBackBufferHeight = 600;
        Content.RootDirectory = "Content";
        FontManager = new FontManager(Content);
        IsMouseVisible = true;
    }

    
    protected sealed override void Initialize()
    {
        ScreenManager = new ScreenManager();
        PersistenceManager = new PersistenceManager();
        _generalSettingsManager = new GeneralSettingsManager(PersistenceManager);
        InputMapper = new InputMapper(inputEvent => ScreenManager.ProcessInputEvent(inputEvent));
        AnimationsManager = new AnimationsManager(Content);
        UIManager = new UIManager(Content, InputMapper, AnimationsManager, GraphicsDevice.Viewport, inputEvent => ScreenManager.ProcessInputEvent(inputEvent));
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        
        base.Initialize();
        OnInitialize();
    }


    public virtual void OnInitialize()
    {
    }
    
    
    public static void ExitGame()
    {
        _exit = true;
    }


    public Camera2D Create2DCamera(string name)
    {
        return new Camera2D(_spriteBatch, GraphicsDevice.Viewport, name);
    }

    
    protected sealed override void LoadContent()
    {
        FontManager.LoadFonts();
    }

    
    protected sealed override void Update(GameTime gameTime)
    {
        if(_exit)
        {
            Exit();
            return;
        }
        
        if(IsActive)
        {
            InputMapper.Update(gameTime.ElapsedGameTime.Milliseconds);
            AnimationsManager.Update(gameTime.ElapsedGameTime.Milliseconds);
            ScreenManager.Update(gameTime.ElapsedGameTime.Milliseconds);
        }
        base.Update(gameTime);
    }

    protected sealed override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);
        
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        ScreenManager.Draw(_spriteBatch);
        _spriteBatch.End();
        
        base.Draw(gameTime);
    }
}