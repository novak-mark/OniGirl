namespace  OniGirl;

using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;

public class PlayerJumpStart : PlayerState
{
   
    private AnimatedSprite _startJumpAnimation;
    public override AnimatedSprite playerAnimation => _startJumpAnimation;

    public float Rotation, Scale, Depth;

    public Vector2 Origin;


    public PlayerJumpStart(Player player) : base(player)
    {
      

        _startJumpAnimation  = player.playerAtlas.CreateAnimatedSprite("playerjumpstart");

        _startJumpAnimation.Scale = new Vector2(player.ScaleFactor,player.ScaleFactor);

         _startJumpAnimation.Origin = new Vector2(
            _startJumpAnimation.sourceRegion.textureWidth  / 2f,
            _startJumpAnimation.sourceRegion.textureHeight / 2f
        );

             
    }
    public override void Enter()
    {
        Console.WriteLine("start jump State");
        
       
        
        player.PhysicsBody.Velocity.Y = -player.JUMP;

       
        
    }

    public override void Update(GameTime gameTime, World world)
    {
        
     
        if(_startJumpAnimation.PlayOnce(gameTime))
        {
            player.SwitchState(player.fallJumpState);
        }
        
    }

    public override void HandleInput(KeyboardState current, KeyboardState previous, MouseState mouse)
    {
     
        if (current.IsKeyDown(Keys.D))
        {
           player.PhysicsBody.Velocity.X = player.SPEED * 2;
           player.direction = 1;
        }
        else if (current.IsKeyDown(Keys.A))
        {
        
          player.PhysicsBody.Velocity.X = -player.SPEED * 2;
          player.direction = 0;

        }
    }

    public override void Draw(SpriteBatch batch,SpriteEffects effects)
    {
        if(player.direction == 1)
        {
            _startJumpAnimation.Effects = SpriteEffects.FlipHorizontally;
        }
        else
        {
            _startJumpAnimation.Effects = SpriteEffects.None;
        }
        _startJumpAnimation.Draw(batch,player.position);

    }

    public override void Exit()
    {
        Console.WriteLine("exiting start jumpState");
        

    }
}