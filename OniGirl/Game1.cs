using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace OniGirl;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    private Imp _imp;

    private Texture2D _backgroundFrontLayer;

    private Texture2D _backgroundMiddleLayer;

    private Texture2D _backgroundBackLayer;

    private Texture2D _backgroundLayer;

    private Texture2D _rectTexture;

    private Texture2D _attackTexture;

    private int _screenWidth;
    private int _screenHeight;

    private Rectangle _playerBounds;

    private Rectangle _impBounds;

    private Rectangle _enemyBoundingBox;

   

    private Projectile _fireball;

    private bool _playerHit;

    
    private TextureAtlas playerAtlas;
    private TextureAtlas gameAtlas;

    private Player _oniGirl;
    //Player regions
    
    private TextureRegion _playerportrait;

    private TextureRegion _healthHeart;

    private TextureRegion _healthHalf;

    private TileMap _tileBg;

    private TileMap _tileFg;

    private TileMap _tileMg;

    private TileMap _tileCollisions;

    private TileSet _tileSet;

    private Vector2 _startPosition;

    private int _impDirection;

    private Camera2D _camera;


    private CollisionController _collisionController;

    private ScrollingBackground _test;


    

    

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
        
        
        _camera = new Camera2D(GraphicsDevice.Viewport.Width,GraphicsDevice.Viewport.Height);

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // TODO: use this.Content to load your game content here
        _screenHeight = GraphicsDevice.Viewport.Width;
        _screenWidth = GraphicsDevice.Viewport.Height;
        _backgroundFrontLayer = Content.Load<Texture2D>("Images/Background/front layer");
        _backgroundMiddleLayer = Content.Load<Texture2D>("Images/Background/middle layer");
        _backgroundBackLayer = Content.Load<Texture2D>("Images/Background/back layer");
        _backgroundLayer = Content.Load<Texture2D>("Images/Background/Background layer");

        _test = new ScrollingBackground();

        _test.Load(GraphicsDevice,Content.Load<Texture2D>("Images/Background/front layer"));




        playerAtlas = TextureAtlas.ReadFromFile(Content, "Content/playeratlas.xml");
        gameAtlas = TextureAtlas.ReadFromFile(Content,"Content/gameAtlas.xml");
        
        //load tileData:

        TileLayer fg = TileMap.LoadCSV("Content/Data/Levels/Level0/level0_FrontLayer.csv");
        TileLayer bg = TileMap.LoadCSV("Content/Data/Levels/Level0/level0_BgLayer.csv");
        TileLayer mg = TileMap.LoadCSV("Content/Data/Levels/Level0/level0_MiddleLayer.csv");
        TileLayer collisionLayer = TileMap.LoadCSV("Content/Data/Levels/Level0/level0_collisionLayer.csv");
        
        _tileMg = TileMap.CreateFromCSV(Content,"Content/tilemap.xml",mg);
        _tileFg = TileMap.CreateFromCSV(Content,"Content/tilemap.xml",fg);
        _tileBg = TileMap.CreateFromCSV(Content,"Content/tilemap.xml",bg);

        //_tileMg.scale = new Vector2(3.0f,3.0f);
        //_tileFg.scale = new Vector2(3.0f,3.0f);
        //_tileBg.scale = new Vector2(3.0f,3.0f);


        

        _oniGirl = new Player(playerAtlas,6,new Vector2(500,1190));

        _fireball = new Projectile(gameAtlas,new Vector2(1500,720));

      

        
        _collisionController = new CollisionController();

        _playerportrait = playerAtlas.GetTextureRegion("portrait");
        _healthHeart = gameAtlas.GetTextureRegion("heart");
        _healthHalf = gameAtlas.GetTextureRegion("hearthalf");

        

        _imp = new Imp(gameAtlas, new Vector2(1500,700),20);
        _impDirection = 1;

        _playerHit = false;

        //for debuging collision
        _rectTexture = new Texture2D(GraphicsDevice, 1, 1);
        _rectTexture.SetData(new Color[] { Color.Green });

        _attackTexture = new Texture2D(GraphicsDevice, 1, 1);
        _attackTexture.SetData(new Color[] { Color.Red });

        

    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();
        float elapsed = (float) gameTime.ElapsedGameTime.TotalSeconds;
        _test.Update(elapsed * 100);
       
        Rectangle screenBounds = new Rectangle(
            0,
            0,
            GraphicsDevice.PresentationParameters.BackBufferWidth,
            GraphicsDevice.PresentationParameters.BackBufferHeight
        );

         _playerBounds = new Rectangle(
            (int)(_oniGirl.position.X - (_oniGirl.width / 2f)),
            (int)(_oniGirl.position.Y - (_oniGirl.height / 2f)),
            (int)_oniGirl.width,
            (int)_oniGirl.height
        );

         _impBounds = new Rectangle(
            (int)(_imp.position.X - (_imp.width / 2f)),
            (int)(_imp.position.Y - (_imp.height / 2f)),
            (int)_imp.width,
            (int)_imp.height
        );

        

        _enemyBoundingBox = new Rectangle(
            (int)(_imp.position.X - (_imp.width / 2f)),
            (int)(_imp.position.Y - (_imp.height / 2f)),
            _imp.width,
            _imp.height
        );




        _oniGirl.HandleInput();

        if(_collisionController.ScreenBounds(screenBounds,_playerBounds))
        {
            _oniGirl.velocity.X *= -1;
            if(_playerBounds.Left < screenBounds.Left)
            {
                _oniGirl.position.X = screenBounds.Left + (_oniGirl.width / 2f);
            }
            else
            {
                _oniGirl.position.X = screenBounds.Right - (_oniGirl.width / 2f);
            }

            _playerBounds = new Rectangle(
            (int)(_oniGirl.position.X - (_oniGirl.width / 2f)),
            (int)(_oniGirl.position.Y - (_oniGirl.height / 2f)),
            (int)_oniGirl.width,
            (int)_oniGirl.height
            );
            
        }
          if(_collisionController.ScreenBounds(screenBounds,_impBounds))
        {
           
            if(_impBounds.Left < screenBounds.Left)
            {
                _imp.position.X = screenBounds.Left + (_imp.width / 2f);
                _impDirection = 1;
                _imp.direction = 1;

            }
            else
            {
                _imp.position.X = screenBounds.Right - (_imp.width / 2f);
                _impDirection = -1;
                _imp.direction = 0;

            }

            _impBounds = new Rectangle(
            (int)(_imp.position.X - (_imp.width / 2f)),
            (int)(_imp.position.Y - (_imp.height / 2f)),
            (int)_imp.width,
            (int)_imp.height
            );

        }
        

        if(_collisionController.DetectCollision(_playerBounds,_fireball))
        {
            _fireball = null;
            _oniGirl.SwitchState(_oniGirl.hitState);
            _oniGirl.TakeDMG(1);
            _playerHit = true;
        }
        if(_oniGirl.currentState is PlayerAttack attack && attack._attackBounds is Rectangle rect 
        &&_collisionController.DetectAttackCollision(rect,_enemyBoundingBox))
        {
            
            _imp.SwitchState(_imp.hitState);
            _imp.TakeDmg(2);
        }

            

        _oniGirl.Update(gameTime);
        _oniGirl.position.X += _oniGirl.velocity.X;
        _oniGirl.position.Y += _oniGirl.velocity.Y;

       
        _camera.Follow(_oniGirl.position);
       


        

        _imp.Update(gameTime);

        _imp.position.X += _imp.SPEED * _impDirection;

        if(_fireball != null)
        {
            _fireball.Update(gameTime);
        }


       
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        // TODO: Add your drawing code here
        _spriteBatch.Begin(transformMatrix: _camera.GetTransformation(),samplerState: SamplerState.PointClamp);
        
        _spriteBatch.Draw(_backgroundLayer,      new Rectangle(0,0,_screenWidth,_screenHeight),Color.White);
        _spriteBatch.Draw(_backgroundBackLayer,  new Rectangle(0,0,_screenWidth,_screenHeight),Color.White);
       _spriteBatch.Draw(_backgroundMiddleLayer,new Rectangle(0,0,_screenWidth,_screenHeight),Color.White);
       _spriteBatch.Draw(_backgroundFrontLayer, new Rectangle(0,0,_screenWidth,_screenHeight),Color.White);
        

        _test.Draw(_spriteBatch,Color.White);

        

        if(_oniGirl.currentState is PlayerAttack attack && attack._attackBounds is Rectangle bounds)
        {
            _spriteBatch.Draw
            (
                _attackTexture,
                bounds,
                Color.White
            );
        }
        
        
       // _tileFg.Draw(_spriteBatch);
       // _tileMg.Draw(_spriteBatch);
       // _tileBg.Draw(_spriteBatch);

        
         _spriteBatch.Draw
        (
            _rectTexture,
            _playerBounds,
            Color.White
        );
        
        _oniGirl.Draw(_spriteBatch);

        

        _playerportrait.Draw
        (
            _spriteBatch,
            new Vector2(0,0),
            Color.White,
            0.0f,
            Vector2.Zero,
            new Vector2(0.5f,0.5f),
            SpriteEffects.FlipHorizontally,
            0.0f    
        );

        TextureRegion currentHeartTexture = _playerHit ? _healthHalf : _healthHeart;


        currentHeartTexture.Draw
        (
            _spriteBatch,
            new Vector2(200,75),
            Color.White,
            0.0f,
            Vector2.Zero,
            new Vector2(2f,2f),
            SpriteEffects.None,
            0.0f    
        );

     

    

        _imp.Draw(_spriteBatch);

        if(_fireball != null)
        {
            _fireball.Draw(_spriteBatch);                
        }

        

       

        _spriteBatch.End();
        base.Draw(gameTime);
    }
}
