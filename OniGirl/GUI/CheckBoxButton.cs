namespace OniGirl;
using System;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;


public class CheckBoxButton : Component
{
    private MouseState _currentMouse;

    private MouseState _previousMouse;

    private bool _isHovering;

    

    private Texture2D _texture;

    private Texture2D _pixel;

    public event Action<bool> CheckedChanged;
    public bool IsOn;
    

    public Color PenColour { get; set;}

    public Vector2 Position { get; set; }

    public Rectangle ButtonRect;
    

   

    public CheckBoxButton(Texture2D texture, Texture2D pixel, bool isChecked = false)
    {
        this._texture = texture;
        this._pixel = pixel;
        IsOn = isChecked;
        PenColour = Color.Black;
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        Color buttonColor = Color.White;

        if(_isHovering)
        {
            buttonColor = Color.Gray;
        }
        spriteBatch.Draw(_texture,ButtonRect,buttonColor);

        if (IsOn)
        {
            Rectangle mark = ButtonRect;
            mark.Inflate(-ButtonRect.Width / 4, -ButtonRect.Height / 4);
            spriteBatch.Draw(_pixel, mark, Color.DimGray);
        }

   
    }

    public override void Update(GameTime gameTime)
    {
        _previousMouse = _currentMouse;
        _currentMouse = Mouse.GetState();

        Rectangle mouseRect = new Rectangle(_currentMouse.X, _currentMouse.Y,1,1);

        _isHovering = false;

        if(mouseRect.Intersects(ButtonRect))
        {
            _isHovering = true;

            if(_currentMouse.LeftButton == ButtonState.Released && _previousMouse.LeftButton == ButtonState.Pressed)
            {
                IsOn = !IsOn;
                CheckedChanged?.Invoke(IsOn);
            }
        }
    }
}