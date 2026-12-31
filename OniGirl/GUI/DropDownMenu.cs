namespace OniGirl.GUI;
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

public class DropdownButton : Component
{
    private readonly Texture2D _pixel;
    private readonly SpriteFont _font;
    private readonly List<string> _items;
    private MouseState _currentMouse;
    private MouseState _previousMouse;
    private int _hovered = -1;
    private bool _holding;

    public Rectangle Bounds;
    public bool IsOpen { get; private set; }
    public bool CapturedMouse { get; private set; }
    public int SelectedIndex { get; set; }

    
    public string SelectedItem => _items[SelectedIndex];
    public event Action<int> SelectionChanged;

    public DropdownButton(Texture2D pixel, SpriteFont font, Rectangle bounds, IEnumerable<string> items)
    {
        _pixel = pixel;
        _font = font;
        Bounds = bounds;
        _items = new List<string>(items); 
    }

    private Rectangle ItemBounds(int i) =>
        new Rectangle(Bounds.X, Bounds.Y + Bounds.Height * (i + 1), Bounds.Width, Bounds.Height);

    public override void Update(GameTime gameTime)
    {
        _previousMouse = _currentMouse;
        _currentMouse = Mouse.GetState();

        bool released = _currentMouse.LeftButton == ButtonState.Released;
        bool clicked = !released && _previousMouse.LeftButton == ButtonState.Released;
        bool overHeader = Bounds.Contains(_currentMouse.Position);

        if (released && _previousMouse.LeftButton == ButtonState.Released)
            _holding = false;

        _hovered = -1;
        if (IsOpen)
        {
            for (int i = 0; i < _items.Count; i++)
                if (ItemBounds(i).Contains(_currentMouse.Position))
                    _hovered = i;
        }

        if (clicked && (IsOpen || overHeader))
        {
            _holding = true;

            if (overHeader)
            {
                IsOpen = !IsOpen;
            }
            else
            {
                if (_hovered >= 0 && _hovered != SelectedIndex)
                {
                    SelectedIndex = _hovered;
                    SelectionChanged?.Invoke(SelectedIndex);
                }
                IsOpen = false;
            }
        }

        CapturedMouse = _holding || IsOpen || (overHeader && released);
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        bool overHeader = Bounds.Contains(_currentMouse.Position);
        DrawRow(spriteBatch, Bounds, SelectedItem, overHeader ? Color.Gray : Color.White);
        spriteBatch.DrawString(_font, IsOpen ? "^" : "v",
            new Vector2(Bounds.Right - 20, TextY(Bounds)), Color.Black);

        if (!IsOpen) return;

        for (int i = 0; i < _items.Count; i++)
        {
            Color color = i == _hovered ? Color.Gray : Color.White;
            DrawRow(spriteBatch, ItemBounds(i), _items[i], color);
        }
    }

    private float TextY(Rectangle r) => r.Y + (r.Height - _font.LineSpacing) / 2;

    private void DrawRow(SpriteBatch spriteBatch, Rectangle r, string text, Color color)
    {
        spriteBatch.Draw(_pixel, r, color);
        spriteBatch.DrawString(_font, text, new Vector2(r.X + 8, TextY(r)), Color.Black);
    }
}