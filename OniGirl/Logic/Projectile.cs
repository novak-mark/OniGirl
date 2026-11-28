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

    

    

    public Projectile(TextureAtlas gameAtlas, Vector2 startPosition)
    {
        this.gameAtlas = gameAtlas;

        this.position = startPosition;

        _projectileSprite = gameAtlas.CreateSprite("fireball");

        

    }

   
   
    public void Update(GameTime gameTime)
    {
        this.velocity.X = SPEED;

        this.position.X -= velocity.X;
        
        projectileBounds = new Circle(
            (int)(position.X + (_projectileSprite.sourceRegion.textureWidth * 0.5f)),
            (int)(position.Y + (_projectileSprite.sourceRegion.textureHeight * 0.5f)),
            (int) (_projectileSprite.sourceRegion.textureWidth * 0.5f)
        );
        
        
       
    }

    public void Draw(SpriteBatch batch)
    {
        _projectileSprite.Draw
        (
            batch,
            position
        );
         
    }

  

}