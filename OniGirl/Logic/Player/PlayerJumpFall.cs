namespace  OniGirl;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;

public class PlayerJumpFall : PlayerState
{
   
    private AnimatedSprite _jumpFallAnimation;
    public override AnimatedSprite playerAnimation => _jumpFallAnimation;

    


    public float Rotation, Scale, Depth;

    public Vector2 Origin;

    public PlayerJumpFall(Player player) : base(player)
    {
      

        _jumpFallAnimation  = player.playerAtlas.CreateAnimatedSprite("playerjumpfall");

        _jumpFallAnimation.Scale = new Vector2(player.ScaleFactor,player.ScaleFactor);

         _jumpFallAnimation.Origin = new Vector2(
            _jumpFallAnimation.sourceRegion.textureWidth  / 2f,
            _jumpFallAnimation.sourceRegion.textureHeight / 2f
        );
             
    }
    public override void Enter()
    {
        Console.WriteLine("jump fall State");
        
    }

    public override void Update(GameTime gameTime,World world)
    {
                
     
        if (player.velocity.Y > 0)
        {
           _jumpFallAnimation.Update(gameTime);
        }
        else
        {
            player.SwitchState(player.exitJumpState);
        }
        

        
    }

    public override void HandleInput(KeyboardState current, KeyboardState previous, MouseState mouse)
    {

        if (current.IsKeyDown(Keys.D))
        {
            //player.velocity.X = player.SPEED * 2;

            player.PhysicsBody.Velocity.X = player.SPEED * 2;
            player.direction = 1;
        }
        else if (current.IsKeyDown(Keys.A))
        {

            //player.velocity.X = -player.SPEED * 2;

            player.PhysicsBody.Velocity.X = -player.SPEED * 2;
            player.direction = 0;
        }
    }

    public override void Draw(SpriteBatch batch,SpriteEffects effects)
    {
        if(player.direction == 1)
        {
            _jumpFallAnimation.Effects = SpriteEffects.FlipHorizontally;
        }
        else
        {
            _jumpFallAnimation.Effects = SpriteEffects.None;
        }
        _jumpFallAnimation.Draw(batch,player.position);

    }

    public override void Exit()
    {
        Console.WriteLine("exiting fall jumpState");
        

    }
}