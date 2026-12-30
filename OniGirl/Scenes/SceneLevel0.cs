namespace OniGirl;
using OniGirl.Physics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System;

public class SceneLevel0 : IScene
{


    private const int MAX_HEALTH = 6; 

    private Vector2 START_POSITION = new Vector2(200,750);
    private Vector2 IMP_POSITION = new Vector2(400,850);
    private Vector2 SKULL_POSITION = new Vector2(800,850);



    private Texture2D _backgroundFrontLayer;

    private Texture2D _backgroundMiddleLayer;

    private Texture2D _backgroundBackLayer;

    private Texture2D _backgroundLayer;

 
    private const float PLAYER_SCALE = 1.3f;
    private const float ENEMY_SCALE = 1.3f;


    private TextureRegion _playerportrait;

    private TextureRegion _fullHeart;

    private TextureRegion _halfHeart;

    private TextureRegion _emptyHeart;


    private Player _oniGirl;

    private Skull _skull;

    private ContentManager contentManager;

    private Camera2D _camera;

    private Viewport _viewport;

    private SceneManager sceneManager;


    private TextureAtlas playerAtlas;

    private TextureAtlas gameAtlas;

    private World sceneObjects;

    private PhysicsWorld _physics_world;


    private TileMap _tileBg;

    private TileMap _tileFg;

    private TileMap _tileMg;

    private TileMap _tileCollisions;



    public SceneLevel0(ContentManager contentManager,SceneManager sceneManager,TextureAtlas playerAtlas, TextureAtlas gameAtlas,Viewport viewport)
    {
        this.contentManager = contentManager;
        this.sceneManager = sceneManager;
        this.playerAtlas = playerAtlas;
        this.gameAtlas = gameAtlas;
        this._viewport = viewport;

        _camera = new Camera2D(viewport.Width, viewport.Height);
        sceneObjects = new World();
    }
    public void Load()
    {


        _backgroundFrontLayer = contentManager.Load<Texture2D>("Images/Background/front layer");
        _backgroundMiddleLayer = contentManager.Load<Texture2D>("Images/Background/middle layer");
        _backgroundBackLayer = contentManager.Load<Texture2D>("Images/Background/back layer");
        _backgroundLayer = contentManager.Load<Texture2D>("Images/Background/Background layer");


        //LOAD THE TILE MAP FOR THE SCENE
        TileLayer fg = TileMap.LoadCSV("Content/Data/Levels/Level0/level0_FrontLayer.csv");
        TileLayer bg = TileMap.LoadCSV("Content/Data/Levels/Level0/level0_BgLayer.csv");
        TileLayer mg = TileMap.LoadCSV("Content/Data/Levels/Level0/level0_MiddleLayer.csv");
        TileLayer collisionLayer = TileMap.LoadCSV("Content/Data/Levels/Level0/level0_collisionLayer.csv");
        
        _tileMg = TileMap.CreateFromCSV(contentManager,"Content/tilemap.xml",mg);
        _tileFg = TileMap.CreateFromCSV(contentManager,"Content/tilemap.xml",fg);
        _tileBg = TileMap.CreateFromCSV(contentManager,"Content/tilemap.xml",bg);
        _tileCollisions = TileMap.CreateFromCSV(contentManager,"Content/tilemapCollision.xml",collisionLayer);



        _playerportrait = playerAtlas.GetTextureRegion("portrait");
        _fullHeart = gameAtlas.GetTextureRegion("heart");
        _halfHeart = gameAtlas.GetTextureRegion("hearthalf");
        _emptyHeart = gameAtlas.GetTextureRegion("heartempty");


        _oniGirl = new Player(playerAtlas,MAX_HEALTH,START_POSITION,PLAYER_SCALE);
        _skull = new Skull(gameAtlas,SKULL_POSITION,4,ENEMY_SCALE,_oniGirl);



        _physics_world = new PhysicsWorld(_tileCollisions);

        sceneObjects.Spawn(_oniGirl);
        sceneObjects.Spawn(_skull);
        sceneObjects.Physics = _physics_world;
        sceneObjects.Player = _oniGirl;
    }

    public void SaveGame()
    {
        sceneObjects.Save();
    }

    public void LoadGame()
    {
        List<EntityData> savedData = SaveSystem.Load();

        if(savedData == null)
        {
            Console.WriteLine("CORRUPT SAVE");
            return;
        }

        sceneObjects.Clear();

        foreach(var data in savedData)
        {
            Vector2 savedPosition = data.Position;

            switch(data.Type)
            {
                case "Player":
                    _oniGirl.position = savedPosition;
                    _oniGirl.CurrentHP = data.HP;
                    sceneObjects.Spawn(_oniGirl);
                    break;
                case "Skull":
                    _skull.position = savedPosition;
                    _skull.currentHP = data.HP;
                    sceneObjects.Spawn(_skull);
                    break;
            }
        }
    }

    public void Update(GameTime gt)
    {
        _oniGirl.HandleInput();
        sceneObjects.Update(gt);

        GameGlobals.IsPlayerDead = _oniGirl.is_dead;

        if (!_oniGirl.PhysicsBody.IsOnGround && _oniGirl.velocity.Y > 0.5f
      && _oniGirl.currentState != _oniGirl.fallJumpState  
      && _oniGirl.currentState != _oniGirl.hitState)
        {
            _oniGirl.SwitchState(_oniGirl.fallJumpState);
        }

        _camera.Follow(_oniGirl.position);
    }


    public void DrawHealthBar(SpriteBatch spriteBatch)
    {
        const int heartSpacing = 60;
        const float scale = 2f;

        int numHearts = MAX_HEALTH / 2;

        for (int i = 0; i < numHearts; i++)
        {
            int heartValue = _oniGirl.CurrentHP - (i * 2);

            TextureRegion tex;
            if (heartValue >= 2) tex = _fullHeart;
            else if (heartValue == 1) tex = _halfHeart;
            else tex = _emptyHeart;

            tex.Draw(
                spriteBatch,
                new Vector2(_viewport.X + (i * heartSpacing), _viewport.Y),
                Color.White,
                0.0f,
                Vector2.Zero,
                new Vector2(scale, scale),
                SpriteEffects.None,
                0.0f
            );
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {

        spriteBatch.Begin(samplerState: SamplerState.PointClamp);

        //background
        spriteBatch.Draw(_backgroundLayer, new Rectangle(0, 0, _viewport.Width, _viewport.Height), Color.White);
        spriteBatch.Draw(_backgroundBackLayer, new Rectangle(0, 0, _viewport.Width, _viewport.Height), Color.White);
        spriteBatch.Draw(_backgroundMiddleLayer, new Rectangle(0, 0, _viewport.Width, _viewport.Height), Color.White);
        spriteBatch.Draw(_backgroundFrontLayer, new Rectangle(0, 0, _viewport.Width, _viewport.Height), Color.White);
        spriteBatch.End();


        spriteBatch.Begin(transformMatrix: _camera.GetTransformation(),
                      samplerState: SamplerState.PointClamp);

        _tileBg.Draw(spriteBatch);
        _tileMg.Draw(spriteBatch);
        _tileFg.Draw(spriteBatch);
        sceneObjects.Draw(spriteBatch);
        spriteBatch.End();

        // screen space (HUD)
        spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        DrawHealthBar(spriteBatch);
        _playerportrait.Draw
        (
            spriteBatch,
            new Vector2(_viewport.X + 10, _viewport.Y + 60),
            Color.White,
            0.0f,
            Vector2.Zero,
            new Vector2(0.5f, 0.5f),
            SpriteEffects.FlipHorizontally,
            0.0f
        );
        spriteBatch.End();
    }
}