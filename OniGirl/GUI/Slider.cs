namespace OniGirl;
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

public class Slider : Component
{
    private readonly Texture2D _pixel;
    private readonly Texture2D _background;
    private MouseState _currentMouse;
    private MouseState _previousMouse;
    private bool _dragging;

    public Rectangle Bounds;
    public float Value { get; set; } 
    public event Action<float> ValueChanged;



    public Slider(Texture2D pixel, Texture2D background,Rectangle bounds, float value = 0.5f)
    {
           
        
        _pixel = pixel;
        _background = background;
        Bounds = bounds;
        Value = value;
    }

    public override void Update(GameTime gameTime)
    {
        _previousMouse = _currentMouse;
        _currentMouse = Mouse.GetState();

        bool clicked = _currentMouse.LeftButton == ButtonState.Pressed &&
                       _previousMouse.LeftButton == ButtonState.Released;

        if (clicked && Bounds.Contains(_currentMouse.Position)) _dragging = true;
        if (_currentMouse.LeftButton == ButtonState.Released) _dragging = false;

        if (!_dragging) return;

        float newValue = MathHelper.Clamp((_currentMouse.X - Bounds.X) / (float)Bounds.Width, 0f, 1f);
        if (newValue != Value)
        {
            Value = newValue;
            ValueChanged?.Invoke(Value);
        }
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_background, Bounds, Color.White);
        int knobX = Bounds.X + (int)(Value * Bounds.Width);
        spriteBatch.Draw(_pixel, new Rectangle(knobX - 5, Bounds.Y - 5, 10, Bounds.Height + 10), Color.Black);
    }
}