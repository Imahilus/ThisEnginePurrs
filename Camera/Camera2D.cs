using C3.MonoGame;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Engine.Camera;

public class Camera2D
{
    private readonly SpriteBatch _spriteBatch;
    private readonly Viewport _viewport;
    public Vector2 Position = Vector2.Zero;
    public  string Name { get; private set; }
    
    private int _zoom = 1;


    public Camera2D(SpriteBatch spriteBatch, Viewport viewport, string name)
    {
        _spriteBatch = spriteBatch;
        _viewport = viewport;
        Name = name;
    }


    public void Draw(Texture2D texture, Rectangle position, Color colour)
    {
        if(texture == null)
        {
            return;
        }
        Rectangle targetRectangle  = new Rectangle((position.X + (int) Position.X) * _zoom, (position.Y + (int) Position.Y) * _zoom, texture.Width * _zoom, texture.Height * _zoom);
        _spriteBatch.Draw(texture, targetRectangle, colour);
    }


    public void Draw(Texture2D texture, Rectangle destination, Rectangle source, Color colour)
    {
        if(texture == null)
        {
            return;
        }
        Rectangle targetRectangle  = new Rectangle((destination.X + (int) Position.X) * _zoom, (destination.Y + (int) Position.Y) * _zoom, destination.Width * _zoom, destination.Height * _zoom);
        _spriteBatch.Draw(texture, targetRectangle, source, colour);
    }
    
    
    public void DrawString(SpriteFont font, string text, Vector2 position, Color colour, float scale)
    {
        if(font == null || text == null)
        {
            return;
        }
        _spriteBatch.DrawString(font, text, (Position + position) * _zoom, colour, 0f, Vector2.Zero, scale * _zoom, SpriteEffects.None, 0f);
    }
    
    
    public void DrawRectangle(Vector2 position, Vector2 size, Color color, float thickness = 1f)
    {
        Vector2 modifiedPosition = (position + Position) * _zoom;
        _spriteBatch.DrawRectangle(modifiedPosition, size * _zoom, color, thickness);
    }
    
    
    public void DrawLine(Vector2 position1, Vector2 position2, Color color, float thickness = 1f)
    {
        Vector2 modifiedPosition1 = (position1 + Position) * _zoom;
        Vector2 modifiedPosition2 = (position2 + Position) * _zoom;
        _spriteBatch.DrawLine(modifiedPosition1, modifiedPosition2, color, thickness);
    }
    
    
    public void DrawCircle(Vector2 center, float radius, Color color, float thickness = 1f, int sides = 20)
    {
        _spriteBatch.DrawCircle((center + Position) * _zoom, radius * _zoom, sides, color, thickness);
    }
    
    
    public bool SetZoom(int zoom)
    {
        if(zoom < 1)
        {
            return false;
        }
        _zoom = zoom;
        return true;
    }
    
    
    public int GetZoom()
    {
        return _zoom;
    }
}