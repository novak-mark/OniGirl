namespace OniGirl;

using System;
using System.Transactions;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary;

public class Projectile
{
  
    private Sprite _projectileSprite;
    public Vector2 velocity;

    public Vector2 position;

    public Circle projectileBounds;


    public float SPEED = 3.2f;


    public TextureAtlas gameAtlas;

    public int direction;

    public int width;

    public int height;

    
    private float _lifeTime;     
    private const float MAX_LIFE = 12f;
    public bool IsExpired => _lifeTime <= 0f;

    public bool Reflected;

    

    public Projectile(TextureAtlas gameAtlas, Vector2 startPosition, int direction)
    {
        this.gameAtlas = gameAtlas;

        this.position = startPosition;

        this.direction = direction;

        _projectileSprite = gameAtlas.CreateSprite("fireball");

        _lifeTime = MAX_LIFE;

        Reflected = false;

        UpdateBounds();
        

    }

   
   
    public void Update(GameTime gameTime)
    {
        
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _lifeTime -= dt;
        this.velocity.X = SPEED * direction;


        this.position.X += velocity.X;
        
        projectileBounds = new Circle(
            (int)(position.X + (_projectileSprite.sourceRegion.textureWidth * 0.5f)),
            (int)(position.Y + (_projectileSprite.sourceRegion.textureHeight * 0.5f)),
            (int) (_projectileSprite.sourceRegion.textureWidth * 0.5f)
        );

        UpdateBounds();
        
        
       
    }
    private void UpdateBounds()
    {
        int w = _projectileSprite.sourceRegion.textureWidth;
        int h = _projectileSprite.sourceRegion.textureHeight;
        projectileBounds = new Circle((int)(position.X + w * 0.5f), (int)(position.Y + h * 0.5f), w / 2);
    }

    public void Draw(SpriteBatch batch)
    {
        var effects = direction < 0 ?  SpriteEffects.None : SpriteEffects.FlipHorizontally;
        _projectileSprite.Effects = effects;
        _projectileSprite.Draw
        (
            batch,
            position
        );
         
    }

  

}