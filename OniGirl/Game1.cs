namespace OniGirl;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Diagnostics;
using System.IO;
using OniGirl.Physics;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;


    private SceneManager sceneManager;

    private PauseMenu _pauseMenu;

    private DeathScreen _deathMenu;

    private Texture2D _rectTexture;

    private Texture2D _attackTexture;

    private int _screenWidth;
    private int _screenHeight;

    private Projectile _fireball;

 
    
    private TextureAtlas playerAtlas;
    private TextureAtlas gameAtlas;

    private KeyboardState _previousKeyboard;

    private KeyboardState _currentKeyboard;

    private List<Projectile> _projectiles = new();


    //constants

    private const int MAX_HEALTH = 360; 

    private float _gameOverTimer = -1f;
    private const float GAME_OVER_DELAY = 10f; 


    

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here
        _graphics.PreferredBackBufferWidth = 1920;
        _graphics.PreferredBackBufferHeight = 1080;
        _graphics.ApplyChanges();
        
        
      
        sceneManager = new SceneManager();
        

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // TODO: use this.Content to load your game content here
        _screenHeight = GraphicsDevice.Viewport.Width;
        _screenWidth = GraphicsDevice.Viewport.Height;
        
    
        playerAtlas = TextureAtlas.ReadFromFile(Content, "Content/playeratlas.xml");
        gameAtlas = TextureAtlas.ReadFromFile(Content,"Content/gameAtlas.xml");
        
        //scenes:
        _pauseMenu = new PauseMenu(Content,sceneManager,Exit,SaveGame,GraphicsDevice.PresentationParameters.BackBufferWidth,GraphicsDevice.PresentationParameters.BackBufferHeight);

        _deathMenu = new DeathScreen(Content,sceneManager,Exit,GraphicsDevice.PresentationParameters.BackBufferWidth,GraphicsDevice.PresentationParameters.BackBufferHeight,RestartLevel);


        sceneManager.AddScene(new StartMenu(Content,sceneManager,GraphicsDevice.Viewport,Exit,GraphicsDevice.PresentationParameters.BackBufferWidth,GraphicsDevice.PresentationParameters.BackBufferHeight,_graphics));
        
        //load tileData:
        /*

        TileLayer fg = TileMap.LoadCSV("Content/Data/Levels/BossLevel/boss_level_fgLayer.csv");
        TileLayer bg = TileMap.LoadCSV("Content/Data/Levels/BossLevel/boss_level_bgLayer.csv");
        TileLayer mg = TileMap.LoadCSV("Content/Data/Levels/BossLevel/boss_level_mgLayer.csv");
        TileLayer collisionLayer = TileMap.LoadCSV("Content/Data/Levels/BossLevel/boss_level_collisionLayer.csv");
        
        _tileMg = TileMap.CreateFromCSV(Content,"Content/tilemap.xml",mg);
        _tileFg = TileMap.CreateFromCSV(Content,"Content/tilemap.xml",fg);
        _tileBg = TileMap.CreateFromCSV(Content,"Content/tilemap.xml",bg);
        _tileCollisions = TileMap.CreateFromCSV(Content,"Content/tilemapCollision.xml",collisionLayer);
        */

        //_tileMg.scale = new Vector2(3.0f,3.0f);
        //_tileFg.scale = new Vector2(3.0f,3.0f);
        //_tileBg.scale = new Vector2(3.0f,3.0f);

    }

    protected override void Update(GameTime gameTime)
    {
        
        _currentKeyboard = Keyboard.GetState();
        
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();


    
        if(_currentKeyboard.IsKeyDown(Keys.Tab) && _previousKeyboard.IsKeyUp(Keys.Tab) && sceneManager.GetCurrentScene() is SceneLevel0)
        {
            GameGlobals.Paused = !GameGlobals.Paused;
        }

        if(GameGlobals.IsPlayerDead)
        {
            _deathMenu.Update(gameTime);
        }
    

        _previousKeyboard = _currentKeyboard;
        
        
        /*
         _playerBounds = new Rectangle(
            (int)(_oniGirl.position.X - (_oniGirl.width / 2f)),
            (int)(_oniGirl.position.Y - (_oniGirl.height / 2f)),
            (int)_oniGirl.width,
            (int)_oniGirl.height
        );
        */

     

        if(GameGlobals.Paused)
        {  
            _pauseMenu.Update(gameTime); 
            
        }
        else
        {
            sceneManager.GetCurrentScene().Update(gameTime);
        }
     

        /*
        _oniGirl.PhysicsBody.Velocity = _oniGirl.velocity;
        _physics_world.TileCollision(_oniGirl.PhysicsBody);    
        _oniGirl.position = _oniGirl.PhysicsBody.Position;
        _oniGirl.velocity = _oniGirl.PhysicsBody.Velocity;
        */
     
      

       
        

        /*

        for (int i = _projectiles.Count - 1; i >= 0; i--)
        {
            var p = _projectiles[i];

            if (_oniGirl.currentState is PlayerAttack parry && parry._attackBounds is Rectangle attackRect
                && p.projectileBounds.Intersects(attackRect))
            {
                p.direction = p.position.X < _oniGirl.position.X ? -1 : 1;
                p.Reflected = true;
            }
            else if (!p.Reflected && p.projectileBounds.Intersects(_oniGirl.PhysicsBody.Bounds))
            {
                _oniGirl.TakeDMG(1, p.position.X);
                _projectiles.RemoveAt(i);
            }
            else if (p.Reflected && !_imp.is_dead && p.projectileBounds.Intersects(_imp.PhysicsBody.Bounds))
            {
                _imp.TakeDmg(10);
                _imp.SwitchState(_imp.hitState);
                _projectiles.RemoveAt(i);
            }
        }
        */


        base.Update(gameTime);
    }

    private void SaveGame()
    {
        if (sceneManager.GetCurrentScene() is SceneLevel0 level)
        {
            level.SaveGame();
        }
    }

    private void LoadGame()
    {
        if (sceneManager.GetCurrentScene() is SceneLevel0 level)
        {
            level.LoadGame();
        }
    }

    private void RestartLevel()
    {
        sceneManager.Remove();  
        var currentlevel = new SceneLevel0(Content, sceneManager, playerAtlas, gameAtlas,
                                    GraphicsDevice.Viewport);
        sceneManager.AddScene(currentlevel); 

        GameGlobals.IsPlayerDead = false;
        GameGlobals.Paused = false;
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        sceneManager.GetCurrentScene().Draw(_spriteBatch);

        if (GameGlobals.Paused)
        {
            _pauseMenu.Draw(_spriteBatch);
        }

        if(GameGlobals.IsPlayerDead)
        {
            _deathMenu.Draw(_spriteBatch);
        }
        
       

 
        
       // foreach (var p in _projectiles) p.Draw(_spriteBatch);

        /*
        _spriteBatch.Draw
        (
            _rectTexture,
            _boss.PhysicsBody.Bounds,
            Color.White
        );

        _spriteBatch.Draw
        (
            _rectTexture,
            _oniGirl.PhysicsBody.Bounds,
            Color.White
        );
        */

        base.Draw(gameTime);
    }
}
