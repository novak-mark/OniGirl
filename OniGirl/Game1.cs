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

    private TextureRegion _fullHeart;

    private TextureRegion _halfHeart;

    private TextureRegion _emptyHeart;

    private TileMap _tileBg;

    private TileMap _tileFg;

    private TileMap _tileMg;

    private TileMap _tileCollisions;

    private TileSet _tileSet;

    private Vector2 _startPosition;

    private int _impDirection;

    private Camera2D _camera;


    private CollisionController _collisionController;

    private List<Projectile> _projectiles = new();


    //constants

    private const int MAX_HEALTH = 6; 

    private Vector2 START_POSITION = new Vector2(800,1210);
    private Vector2 IMP_POSITION = new Vector2(1700,1260);

    private Vector2 PROJECTILE_START = new Vector2(1700,1260);

    private float PLAYER_SCALE = 1.3f;
    private float ENEMY_SCALE = 1.3f;
    

    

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


        

        _oniGirl = new Player(playerAtlas,MAX_HEALTH,START_POSITION,PLAYER_SCALE);

        

      

        
        _collisionController = new CollisionController();

        _playerportrait = playerAtlas.GetTextureRegion("portrait");
        _fullHeart = gameAtlas.GetTextureRegion("heart");
        _halfHeart = gameAtlas.GetTextureRegion("hearthalf");
        _emptyHeart = gameAtlas.GetTextureRegion("heartempty");

        

        _imp = new Imp(gameAtlas,IMP_POSITION,20,ENEMY_SCALE,_oniGirl,_projectiles);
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

        
        if(_imp != null)
        {
            _impBounds = new Rectangle
            (
               (int)(_imp.position.X - (_imp.width / 2f)),
               (int)(_imp.position.Y - (_imp.height / 2f)),
               (int)_imp.width,
               (int)_imp.height
            );

            _enemyBoundingBox = new Rectangle
            (
                (int)(_imp.position.X - (_imp.width / 2f)),
                (int)(_imp.position.Y - (_imp.height / 2f)),
                _imp.width,
                _imp.height
            );
        }




        for (int i = _projectiles.Count - 1; i >= 0; i--)
        {
            _projectiles[i].Update(gameTime);

            bool offScreen = _projectiles[i].position.X < 0
                          || _projectiles[i].position.X > GraphicsDevice.Viewport.Width;

            if (_projectiles[i].IsExpired || offScreen)
                _projectiles.RemoveAt(i);
        }



        _oniGirl.HandleInput();

        
        
        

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
            if(_imp != null)
            {
                _imp.SwitchState(_imp.hitState);
                _imp.TakeDmg(2);
            }

        }
        if(_imp != null &&_imp.is_dead)
        {
            _imp.SwitchState(_imp.deathState);
            _imp = null;
        }

        

        //apply gravity
        _oniGirl.velocity.Y += 0.5f;
        //cap the falling speed
        if(_oniGirl.velocity.Y > 5f)
        {
            _oniGirl.velocity.Y = 5f;
        }
    
         
        
        
        _oniGirl.position.X += _oniGirl.velocity.X;
        _oniGirl.position.Y += _oniGirl.velocity.Y;

        CollisionType collisions= _collisionController.CheckCollision(_oniGirl,_tileCollisions);

        if(collisions.Bottom)
        {
            _oniGirl.velocity.Y = 0;
        }

       
    
        _oniGirl.Update(gameTime);

        

        
        _camera.Follow(_oniGirl.position);
       

        if(_imp != null)
        {
            _imp.Update(gameTime);
        }


        for (int i = _projectiles.Count - 1; i >= 0; i--)
        {
            if (_projectiles[i].projectileBounds.Intersects(_oniGirl.collisionBox)) // adapt
            {
                _oniGirl.TakeDMG(1);
                _projectiles.RemoveAt(i);
            }
        }



        base.Update(gameTime);
    }

    public void DrawHealthBar(SpriteBatch spriteBatch)
    {
        const int heartSpacing = 60;
        const float scale = 2f;

        int numHearts = MAX_HEALTH / 2;

        for (int i = 0; i < numHearts; i++)
        {
            int heartValue = _oniGirl.currentHP - (i * 2);

            TextureRegion tex;
            if (heartValue >= 2) tex = _fullHeart;
            else if (heartValue == 1) tex = _halfHeart;
            else tex = _emptyHeart;

            tex.Draw(
                spriteBatch,
                new Vector2(GraphicsDevice.Viewport.X + (i * heartSpacing), GraphicsDevice.Viewport.Y),
                Color.White,
                0.0f,
                Vector2.Zero,
                new Vector2(scale, scale),
                SpriteEffects.None,
                0.0f
            );
        }
    }



    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);


       _spriteBatch.Begin(samplerState: SamplerState.PointClamp);



       


        //background
       _spriteBatch.Draw(_backgroundLayer,      new Rectangle(0,0,GraphicsDevice.Viewport.Width,GraphicsDevice.Viewport.Height),Color.White);
       _spriteBatch.Draw(_backgroundBackLayer,  new Rectangle(0,0,GraphicsDevice.Viewport.Width,GraphicsDevice.Viewport.Height),Color.White);
       _spriteBatch.Draw(_backgroundMiddleLayer, new Rectangle(0,0,GraphicsDevice.Viewport.Width,GraphicsDevice.Viewport.Height),Color.White);
       _spriteBatch.Draw(_backgroundFrontLayer,  new Rectangle(0,0,GraphicsDevice.Viewport.Width,GraphicsDevice.Viewport.Height),Color.White);
      

        
      
    
        _spriteBatch.End();
        

        // TODO: Add your drawing code here
        _spriteBatch.Begin(transformMatrix: _camera.GetTransformation(),samplerState: SamplerState.PointClamp);
        
        _tileCollisions.Draw(_spriteBatch);

       _tileFg.Draw(_spriteBatch);
       _tileMg.Draw(_spriteBatch);
       _tileBg.Draw(_spriteBatch);
        
        if(_oniGirl.currentState is PlayerAttack attack && attack._attackBounds is Rectangle bounds)
        {
            _spriteBatch.Draw
            (
                _attackTexture,
                bounds,
                Color.White
            );
        }
        
       

        foreach (var p in _projectiles) p.Draw(_spriteBatch);

        
         _spriteBatch.Draw
        (
            _rectTexture,
            _oniGirl.collisionBox,
            Color.White
        );
        
        _oniGirl.Draw(_spriteBatch);

        if(_imp != null)
        {
            _imp.Draw(_spriteBatch);
        }

        if(_fireball != null)
        {
            _fireball.Draw(_spriteBatch);                
        }

        _spriteBatch.End();


        _spriteBatch.Begin();
        //UI
        DrawHealthBar(_spriteBatch);

        _playerportrait.Draw
        (
            _spriteBatch,
            new Vector2(GraphicsDevice.Viewport.X + 10, GraphicsDevice.Viewport.Y + 60),
            Color.White,
            0.0f,
            Vector2.Zero,
            new Vector2(0.5f,0.5f),
            SpriteEffects.FlipHorizontally,
            0.0f    
        );

        _spriteBatch.End();

        base.Draw(gameTime);
    }
}
