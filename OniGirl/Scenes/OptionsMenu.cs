namespace OniGirl;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using OniGirl.GUI;

public class OptionsMenu : IScene
{
    private readonly SceneManager sceneManager;
    private readonly GraphicsDeviceManager _graphics;
    private readonly SpriteFont _font;
    private readonly Texture2D _buttonTexture;

    private readonly Texture2D _dropDownTexture;
    private readonly Button _backButton;
    private readonly DropdownButton _resolutionMenu;

    private readonly Slider _soundSlider;

    private readonly CheckBoxButton _fullscreenBox;
    private Vector2 _center;

    private int value_precentage;

    private readonly Dictionary<string, Point> _resolutions = new()
    {
        { "1920x1080", new Point(1920, 1080) },
        { "1680x1050", new Point(1680, 1050) },
        { "1280x720",  new Point(1280, 720) },
        { "1024x768",  new Point(1024, 768) },
        { "800x1280",  new Point(800, 1280) },
    };

    public OptionsMenu(ContentManager contentManager, SceneManager sceneManager,Viewport viewport, int screenWidth, int screenHeight,GraphicsDeviceManager graphics)
    {
        this.sceneManager = sceneManager;
        _graphics = graphics;
        _buttonTexture = contentManager.Load<Texture2D>("Sprites/round_button_normal");
        _dropDownTexture = contentManager.Load<Texture2D>("Sprites/square_button_normal");
        _font = contentManager.Load<SpriteFont>("Fonts/Silver");

        var current = new Point(graphics.PreferredBackBufferWidth,
                                graphics.PreferredBackBufferHeight);
        string currentKey = $"{current.X}x{current.Y}";
        _resolutions.TryAdd(currentKey, current);
        Texture2D pixel = new Texture2D(graphics.GraphicsDevice, 1, 1);

        pixel.SetData(new[] { Color.White });


        

        _resolutionMenu = new DropdownButton(_dropDownTexture, _font, Rectangle.Empty, _resolutions.Keys);
        _resolutionMenu.SelectedIndex = _resolutions.Keys.ToList().IndexOf(currentKey);
        _resolutionMenu.SelectionChanged += ApplyResolution;


        _soundSlider = new Slider(pixel,_buttonTexture,new Rectangle(20,20,20,20));
        _fullscreenBox = new CheckBoxButton(_dropDownTexture, pixel, graphics.IsFullScreen);
        _fullscreenBox.CheckedChanged += isChecked =>
        {
            _graphics.IsFullScreen = isChecked;
            GameGlobals.isFullScreen = isChecked;
            _graphics.ApplyChanges();
            Layout();
        };

        /*
        _soundSlider.ValueChanged += v =>
        {
            SoundEffect.MasterVolume = v;
            Microsoft.Xna.Framework.Media.MediaPlayer.Volume = v;
        };
        */

        value_precentage = (int)System.Math.Round(_soundSlider.Value * 100);


        _backButton = new Button(_buttonTexture, _font) { ButtonText = "Back" };
        _backButton.Click += BackButton_Click;

        Layout();
    }

    private void ApplyResolution(int index)
    {
        Point size = _resolutions[_resolutionMenu.SelectedItem];
        _graphics.PreferredBackBufferWidth = size.X;
        _graphics.PreferredBackBufferHeight = size.Y;
        GameGlobals.ScreenWidth = size.X;
        GameGlobals.ScreenHeight = size.Y;
        _graphics.ApplyChanges();
        Layout();
    }

    private void Layout()
    {
        _center = new Vector2(_graphics.PreferredBackBufferWidth,
                              _graphics.PreferredBackBufferHeight) / 2f;

        int x = (int)_center.X - 100;
        int y = (int)_center.Y;

        _resolutionMenu.Bounds = new Rectangle(x, y - 70, 200, 32);
        _soundSlider.Bounds = new Rectangle(x, y + 10, 200, 24);
        _fullscreenBox.ButtonRect = new Rectangle(x + 180, y + 50, 32, 32);
        _backButton.Position = new Vector2(_center.X - _buttonTexture.Width / 2f, y + 110);
    }

    private void BackButton_Click(object sender, System.EventArgs e)
    {
        sceneManager.Remove(); // back to the main menu
    }

    public void Load() { }

    public void Update(GameTime gt)
    {
        _resolutionMenu.Update(gt);
        if (!_resolutionMenu.CapturedMouse)
        {
            _soundSlider.Update(gt);
            _fullscreenBox.Update(gt);
            _backButton.Update(gt);
        }

        value_precentage = (int)System.Math.Round(_soundSlider.Value * 100);
        
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        DrawCentered(spriteBatch, "OPTIONS", -140);
        DrawCentered(spriteBatch, "TOGGLE FULLSCREEN", 66);
        DrawCentered(spriteBatch, "RESOLUTION", -90);
        DrawCentered(spriteBatch, "GAME VOLUME: " + value_precentage + "% ", -10);
        _soundSlider.Draw(spriteBatch);
        _backButton.Draw(spriteBatch);
        _resolutionMenu.Draw(spriteBatch); 
        _fullscreenBox.Draw(spriteBatch);
        spriteBatch.End();
    }

    private void DrawCentered(SpriteBatch spriteBatch, string text, float offsetY)
    {
        Vector2 position = _center + new Vector2(0, offsetY) - _font.MeasureString(text) / 2f;
        spriteBatch.DrawString(_font, text, Vector2.Floor(position), Color.White);
    }
}