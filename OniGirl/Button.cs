namespace OniGirl;
using System;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;


public class Button : Component
{
    private MouseState _currentMouse;

    private MouseState _previousMouse;

    private bool _isHovering;

    private SpriteFont _font;

    private Texture2D _texture;

    public event EventHandler Click;
    public bool Clicked { get; private set;}

    public Color PenColour { get; set;}

    public Vector2 Position { get; set; }

    public Rectangle ButtonRect
    {
        get
        {
            return new Rectangle((int) Position.X, (int) Position.Y, _texture.Width, _texture.Height);
        }
    }

    public string ButtonText { get; set; }

    public Button(Texture2D texture,SpriteFont font)
    {
        this._texture = texture;
        this._font = font;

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

        if(!string.IsNullOrEmpty(ButtonText))
        {
            Vector2 textSize = _font.MeasureString(ButtonText);
            float centerX = ButtonRect.X + (ButtonRect.Width  - textSize.X) / 2f; 
            float centerY = ButtonRect.Y + (ButtonRect.Height - textSize.Y) / 2f; 

            spriteBatch.DrawString(_font,ButtonText,new Vector2((int)centerX,(int)centerY),PenColour);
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
                Click?.Invoke(this,new EventArgs());
            }
        }
    }
}