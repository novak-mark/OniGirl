namespace OniGirl;
using OniGirl.Physics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System;

public class PauseMenu : IScene
{

    public Vector2 centerScreen;

    public bool IsPaused;

    public Vector2 origin;

    private ContentManager contentManager;
    private Texture2D _pixel;
    private SceneManager sceneManager;

    private Color backgroundColor = Color.CornflowerBlue;



    private SpriteFont _font;

    private string _titleText;

    private int _screenWidth;

    private int _screenHeight;

    private List<Component> buttons;

    private Action _exitGame;

    private Action _saveGame;

    




    
    public PauseMenu(ContentManager contentManager,SceneManager sceneManager, Action exitGame,Action saveGame,int screenWidth, int screenHeight)
    {
        this.contentManager = contentManager;
        this.sceneManager = sceneManager;
        this._exitGame = exitGame;
        this._screenWidth = screenWidth;
        this._screenHeight = screenHeight;
        this._saveGame = saveGame;
     

        centerScreen= new Vector2(
            _screenWidth,
            _screenHeight
        ) * 0.5f;

        
        _titleText = "PAUSED";

        //buttons
        Texture2D buttonTexture = contentManager.Load<Texture2D>("Sprites/round_button_normal");
        _font = contentManager.Load<SpriteFont>("Fonts/Silver");

        Vector2 textSize = _font.MeasureString(_titleText);

        origin = textSize * 0.5f;
        Vector2 buttonPos = centerScreen - new Vector2(buttonTexture.Width, buttonTexture.Height) / 2f;


        Button resumeButton = new Button(buttonTexture,_font)
        {
            Position = buttonPos,
            ButtonText = "Resume game"

        };

        Button saveButton = new Button(buttonTexture,_font)
        {
            Position = buttonPos + new Vector2(0,40),
            ButtonText = "Save game"
        };

        Button loadButton = new Button(buttonTexture,_font)
        {
            Position = buttonPos + new Vector2(0,80),
            ButtonText = "Load game"
        };

        Button mainMenuButton = new Button(buttonTexture,_font)
        {
            Position = buttonPos + new Vector2(0,120),
            ButtonText = "Main Menu"

        };

        Button quitButton = new Button(buttonTexture,_font)
        {
            Position = buttonPos + new Vector2(0,160),
            ButtonText = "Quit"

        };

        resumeButton.Click += ResumeButton_Click;
        saveButton.Click += SaveButton_Click;
        mainMenuButton.Click += MainMenuButton_Click;
        quitButton.Click += QuitButton_Click;

        
        buttons = new List<Component>()
        {
          resumeButton,
          saveButton,
          loadButton,
          mainMenuButton,
          quitButton  
        };
    }

    public void SaveButton_Click(object sender, System.EventArgs e)
    {
        Console.WriteLine("Game saved");
        _saveGame();
    }

    public void ResumeButton_Click(object sender, System.EventArgs e )
    {
        GameGlobals.Paused = false;
    }

    public void MainMenuButton_Click(object sender, System.EventArgs e)
    {
        GameGlobals.Paused = false;
        sceneManager.Remove();
        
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

        if (_pixel == null)
        {
            _pixel = new Texture2D(spriteBatch.GraphicsDevice, 1, 1);
            _pixel.SetData(new[] { Color.White });
        }

        spriteBatch.Draw(_pixel, new Rectangle(0, 0, _screenWidth, _screenHeight), Color.Black * 0.5f);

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