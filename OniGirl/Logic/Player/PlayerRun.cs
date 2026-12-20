namespace  OniGirl;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;

public class PlayerRun : PlayerState
{
   
    private AnimatedSprite _runAnimation;

    public override AnimatedSprite playerAnimation => _runAnimation;

    public float Rotation, Scale, Depth;

    public Vector2 Origin;


    public PlayerRun(Player player) : base(player)
    {
        Rotation = 0;

        Scale = 2;

        Depth = 0;

        Origin = Vector2.Zero;

     
      
        _runAnimation = player.playerAtlas.CreateAnimatedSprite("playerrun");

        
        _runAnimation.Scale = new Vector2(player.ScaleFactor,player.ScaleFactor);

         _runAnimation.Origin = new Vector2(
            _runAnimation.sourceRegion.textureWidth  / 2f,
            _runAnimation.sourceRegion.textureHeight / 2f
        );
     


     
    }
    public override void Enter()
    {
        Console.WriteLine("Run State");
        
       
    }

    public override void Update(GameTime gameTime,World world)
    {
        float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;

        
       
        _runAnimation.Update(gameTime);
    }

    public override void HandleInput(KeyboardState current, KeyboardState previous, MouseState mouse)
    {

        if(player.direction == 1 && current.IsKeyDown(Keys.A))
        {
            player.turnRunState.SetNewDirection(0);
            player.SwitchState(player.turnRunState);
        }
        else if(player.direction == 0 && current.IsKeyDown(Keys.D))
        {
            player.turnRunState.SetNewDirection(1);
            player.SwitchState(player.turnRunState);
        }
        if (current.IsKeyDown(Keys.D))
        {
           player.PhysicsBody.Velocity.X = player.SPEED * 2;
        }
        else if (current.IsKeyDown(Keys.A))
        {
        
          player.PhysicsBody.Velocity.X = -player.SPEED * 2;

        }
        else
        {
            player.SwitchState(player.exitRunState);
        }

        if(current.IsKeyDown(Keys.Space) && previous.IsKeyUp(Keys.Space))
        {
            player.SwitchState(player.startJumpState);
        }
    }

    public override void Draw(SpriteBatch batch,SpriteEffects effects)
    {
        if(player.direction == 1)
        {
            _runAnimation.Effects = SpriteEffects.FlipHorizontally;
        }
        else
        {
            _runAnimation.Effects = SpriteEffects.None;
        }
        _runAnimation.Draw(batch,player.position);

    }

    public override void Exit()
    {
        Console.WriteLine("exiting runState");
        
    }
}