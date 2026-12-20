namespace OniGirl;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;

public class PlayerDeath : PlayerState
{
   
    private AnimatedSprite _deathAnimation;
    public override AnimatedSprite playerAnimation => _deathAnimation;

   

    public PlayerDeath(Player player) : base(player)
    {


        _deathAnimation  = player.playerAtlas.CreateAnimatedSprite("playerdeath");

        _deathAnimation.Origin = new Vector2(
            _deathAnimation.sourceRegion.textureWidth  / 2f,
            _deathAnimation.sourceRegion.textureHeight / 2f
        );

        _deathAnimation.Scale = new Vector2(player.ScaleFactor,player.ScaleFactor);

             
    }
    public override void Enter()
    {
        Console.WriteLine("death State");
    }

    public override void Update(GameTime gameTime,World world)
    {
        player.PhysicsBody.Velocity.X = 0;
        
        player.PhysicsBody.Velocity.Y = 0;

       
        
        _deathAnimation.Update(gameTime);
        
    }

    public override void HandleInput(KeyboardState current, KeyboardState previous, MouseState mouse)
    {
       
     
    }

    public override void Draw(SpriteBatch batch,SpriteEffects effects)
    {
      
        _deathAnimation.Draw(batch,player.position);

    }

    public override void Exit()
    {
        Console.WriteLine("exiting deathState");
    }
}