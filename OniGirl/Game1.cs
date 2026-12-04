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

    private float _playerScale;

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

        _playerScale = 1.3f;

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
        _tileCollisions = TileMap.CreateFromCSV(Content,"Content/tilemapCollision.xml",collisionLayer);

        //_tileMg.scale = new Vector2(3.0f,3.0f);
        //_tileFg.scale = new Vector2(3.0f,3.0f);
        //_tileBg.scale = new Vector2(3.0f,3.0f);


        

        _oniGirl = new Player(playerAtlas,6,new Vector2(500,1220),_playerScale);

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
      
        
       
        Rectangle screenBounds = new Rectangle(
            0,
            0,
            GraphicsDevice.PresentationParameters.BackBufferWidth,
            GraphicsDevice.PresentationParameters.BackBufferHeight
        );
        /*
         _playerBounds = new Rectangle(
            (int)(_oniGirl.position.X - (_oniGirl.width / 2f)),
            (int)(_oniGirl.position.Y - (_oniGirl.height / 2f)),
            (int)_oniGirl.width,
            (int)_oniGirl.height
        );
        */

        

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
        

        if(_collisionController.DetectCollision(_oniGirl.collisionBox,_fireball))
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
        
        //cap the falling speed
        if(_oniGirl.velocity.Y > 5f)
        {
            _oniGirl.velocity.Y = 5f;
        }
        
       
        (var isCollision,_playerBounds) = _collisionController.CheckCollision(_oniGirl.collisionBox
        ,_oniGirl.velocity,_tileCollisions);

        
        
        
         //collision type is based on the player side, so right mean we collided with the left tile

         //Player left side hit right side of tile (player velocity is negative so we add the width)
        if(isCollision.Left)
        {
            Console.WriteLine("left collision");
            float tileRight = (float)MathF.Floor(_oniGirl.collisionBox.Left / _tileCollisions.tileWidth) * _tileCollisions.tileWidth;
            _oniGirl.position.X = tileRight + (_oniGirl.collisionBox.Width / 2f);
        }
        //Player right side hits left side of tile (player velocity is positive so we minus the width)
        if(isCollision.Right)
        {
            
            float tileLeft = (float)MathF.Floor(_oniGirl.collisionBox.Right / _tileCollisions.tileWidth) * _tileCollisions.tileWidth;
            _oniGirl.position.X = tileLeft - (_oniGirl.collisionBox.Width / 2f);
        }
        if(isCollision.Top)
        {
            float tileBottom = (float)MathF.Floor(_oniGirl.collisionBox.Top / _tileCollisions.tileWidth) * _tileCollisions.tileWidth;
            _oniGirl.position.Y = tileBottom + (_oniGirl.collisionBox.Width / 2f);
            _oniGirl.velocity.Y *= -1;
        }
        if(isCollision.Bottom)
        {
            Console.WriteLine("bottom collision");
            float tileTop = (float)MathF.Floor(_oniGirl.collisionBox.Bottom / _tileCollisions.tileWidth) * _tileCollisions.tileWidth;
            _oniGirl.velocity.Y = 0;
            _oniGirl.position.Y = tileTop - (_oniGirl.collisionBox.Width / 2f);
            _oniGirl.isOnGround = true;
        }
        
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


       _spriteBatch.Begin(samplerState: SamplerState.PointClamp);

       
       _spriteBatch.Draw(_backgroundLayer,      new Rectangle(0,0,GraphicsDevice.Viewport.Width,GraphicsDevice.Viewport.Height),Color.White);
       _spriteBatch.Draw(_backgroundBackLayer,  new Rectangle(0,0,GraphicsDevice.Viewport.Width,GraphicsDevice.Viewport.Height),Color.White);
       _spriteBatch.Draw(_backgroundMiddleLayer, new Rectangle(0,0,GraphicsDevice.Viewport.Width,GraphicsDevice.Viewport.Height),Color.White);
       _spriteBatch.Draw(_backgroundFrontLayer,  new Rectangle(0,0,GraphicsDevice.Viewport.Width,GraphicsDevice.Viewport.Height),Color.White);

        _spriteBatch.End();
        

        // TODO: Add your drawing code here
        _spriteBatch.Begin(transformMatrix: _camera.GetTransformation(),samplerState: SamplerState.PointClamp);
        
       
        

        
        

        if(_oniGirl.currentState is PlayerAttack attack && attack._attackBounds is Rectangle bounds)
        {
            _spriteBatch.Draw
            (
                _attackTexture,
                bounds,
                Color.White
            );
        }
        
       _tileCollisions.Draw(_spriteBatch);

       _tileFg.Draw(_spriteBatch);
       _tileMg.Draw(_spriteBatch);
       _tileBg.Draw(_spriteBatch);

       

        
         _spriteBatch.Draw
        (
            _rectTexture,
            _oniGirl.collisionBox,
            Color.White
        );
        
        _oniGirl.Draw(_spriteBatch);

        
        _playerportrait.Draw
        (
            _spriteBatch,
            new Vector2(0,900),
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
