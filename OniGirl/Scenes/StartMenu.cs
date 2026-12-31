namespace OniGirl;
using OniGirl.Physics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System;

public class StartMenu : IScene
{

    public Vector2 centerScreen;

    public Vector2 origin;

    private ContentManager contentManager;

    private readonly GraphicsDeviceManager _graphics;

    private Viewport _viewport;

    private SceneManager sceneManager;

    private Color backgroundColor = Color.CornflowerBlue;

    private TextureAtlas playerAtlas;

    private TextureAtlas gameAtlas;

    private SpriteFont _font;

    private string _titleText;

    private int _screenWidth;

    private int _screenHeight;

    private List<Component> buttons;

    private Action _exitGame;
    
    public StartMenu(ContentManager contentManager,SceneManager sceneManager,Viewport viewport, Action exitGame,int screenWidth, int screenHeight,GraphicsDeviceManager graphics)
    {
        this.contentManager = contentManager;
        this.sceneManager = sceneManager;
        this._viewport = viewport;
        this._exitGame = exitGame;
        this._screenWidth = screenWidth;
        this._screenHeight = screenHeight;

        this._graphics = graphics;

        this.playerAtlas = TextureAtlas.ReadFromFile(contentManager, "Content/playeratlas.xml");
        this.gameAtlas = TextureAtlas.ReadFromFile(contentManager,"Content/gameAtlas.xml");

        centerScreen= new Vector2(
            _screenWidth,
            _screenHeight
        ) * 0.5f;

        
        _titleText = "OniGirl";

        //buttons
        Texture2D buttonTexture = contentManager.Load<Texture2D>("Sprites/round_button_normal");
        _font = contentManager.Load<SpriteFont>("Fonts/Silver");

        Vector2 textSize = _font.MeasureString(_titleText);

        origin = textSize * 0.5f;
        Vector2 buttonPos = centerScreen - new Vector2(buttonTexture.Width, buttonTexture.Height) / 2f;


        Button startButton = new Button(buttonTexture,_font)
        {
            Position = buttonPos,
            ButtonText = "Start game"

        };

        Button loadButton = new Button(buttonTexture,_font)
        {
            Position = buttonPos + new Vector2(0,40),
            ButtonText = "Load game"
        };

        Button optionsButton = new Button(buttonTexture,_font)
        {
            Position = buttonPos + new Vector2(0,80),
            ButtonText = "Options"
        };

        

        Button quitButton = new Button(buttonTexture,_font)
        {
            Position = buttonPos + new Vector2(0,120),
            ButtonText = "Quit"

        };

        startButton.Click += StartButton_Click;
        loadButton.Click += LoadButton_Click;
        optionsButton.Click += OptionButton_Click;
        quitButton.Click += QuitButton_Click;

        
        buttons = new List<Component>()
        {
          startButton,
          loadButton,
          optionsButton,
          quitButton  
        };
    }

    public void StartButton_Click(object sender, System.EventArgs e )
    {
        sceneManager.AddScene(new SceneLevel0(contentManager,sceneManager,playerAtlas,gameAtlas,_viewport));
    }

    public void LoadButton_Click(object sender,System.EventArgs e)
    {
        var level = new SceneLevel0(contentManager, sceneManager, playerAtlas, gameAtlas, _viewport);
        sceneManager.AddScene(level);
        level.LoadGame();
    }

    public void OptionButton_Click(object sender, System.EventArgs e)
    {
        var optionsMenu = new OptionsMenu(contentManager,sceneManager,_viewport,_screenWidth,_screenHeight,_graphics);
        sceneManager.AddScene(optionsMenu);
    }

    

    public void QuitButton_Click(object sender, System.EventArgs e )
    {
        _exitGame();
    }
    public void Load()
    {


     
    }

    public void Update(GameTime gt)
    {
        foreach(var button in buttons)
        {
            button.Update(gt);
        }
    }


 

    public void Draw(SpriteBatch spriteBatch)
    {

        spriteBatch.Begin(samplerState: SamplerState.PointClamp);

        spriteBatch.DrawString(
            _font,                   // font
            _titleText,                // text
            centerScreen - new Vector2(0,60),               // position
            Color.White,            // color
            0.0f,                   // rotation
            origin,                 // origin
            1.0f,                   // scale
            SpriteEffects.None,     // effects
            0.0f                    // layerDepth
        );

        foreach (var button in buttons)
        {
            button.Draw(spriteBatch);
        }
        
        spriteBatch.End();
    }
}