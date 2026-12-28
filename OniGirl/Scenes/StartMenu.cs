namespace OniGirl;
using OniGirl.Physics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System;

public class StartMenu : IScene
{

    private ContentManager contentManager;

    private Viewport _viewport;

    private SceneManager sceneManager;

    private Color backgroundColor = Color.CornflowerBlue;

    private TextureAtlas playerAtlas;

    private TextureAtlas gameAtlas;

    private List<Component> buttons;

    private Action _exitGame;



    
    public StartMenu(ContentManager contentManager,SceneManager sceneManager,Viewport viewport, Action exitGame)
    {
        this.contentManager = contentManager;
        this.sceneManager = sceneManager;
        this._viewport = viewport;
        this._exitGame = exitGame;

        this.playerAtlas = TextureAtlas.ReadFromFile(contentManager, "Content/playeratlas.xml");
        this.gameAtlas = TextureAtlas.ReadFromFile(contentManager,"Content/gameAtlas.xml");


        //buttons
        Texture2D buttonTexture = contentManager.Load<Texture2D>("Sprites/buttonStock1");
        SpriteFont buttonFont = contentManager.Load<SpriteFont>("Fonts/Silver");

        Button startButton = new Button(buttonTexture,buttonFont)
        {
            Position = new Vector2(640,300),
            ButtonText = "Start game"

        };

        startButton.Click += StartButton_Click;

        Button quitButton = new Button(buttonTexture,buttonFont)
        {
            Position = new Vector2(640,450),
            ButtonText = "Quit"

        };

        quitButton.Click += QuitButton_Click;

        
        buttons = new List<Component>()
        {
          startButton,
          quitButton  
        };
    }

    public void StartButton_Click(object sender, System.EventArgs e )
    {
        sceneManager.AddScene(new SceneLevel0(contentManager,sceneManager,playerAtlas,gameAtlas,_viewport));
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

        foreach(var button in buttons)
        {
            button.Draw(spriteBatch);
        }
        
        spriteBatch.End();
    }
}