using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;

public class PlayerAttack : PlayerState
{
   
    private AnimatedSprite _attackAnimation;
    

    public Rectangle? _attackBounds;

    //frames when the attack is active
    private const int ActiveStartFrame = 2;
    private const int ActiveEndFrame   = 4;
    public override AnimatedSprite playerAnimation => _attackAnimation;

   
    public float Rotation,Depth;

    public Vector2 Origin;

    


    public PlayerAttack(Player player) : base(player)
    {
      

        _attackAnimation  = player.playerAtlas.CreateAnimatedSprite("playerattack");

        _attackAnimation.Scale = new Vector2(player.ScaleFactor,player.ScaleFactor);


        _attackAnimation.Origin = new Vector2(
            _attackAnimation.sourceRegion.textureWidth  / 2f,
            _attackAnimation.sourceRegion.textureHeight / 2f
        );

             
    }
    public override void Enter()
    {
        Console.WriteLine("Attack State");
        
    }

    public override void Update(GameTime gameTime)
    {
        player.velocity = Vector2.Zero;

        
        if(_attackAnimation.PlayOnce(gameTime))
        {
            player.SwitchState(player.idleState);
        }

        int current_frame = _attackAnimation.GetCurrentFrame();

        if(current_frame >= ActiveStartFrame && current_frame <= ActiveEndFrame)
        {
            _attackBounds = new Rectangle(
            (int)(player.position.X - (player.width / 2f) + 125),
            (int)(player.position.Y - (player.height / 2f)),
            (int)player.width,
            (int)player.height
            );
        }
        else
        {
            _attackBounds = null;
        }

       

        
    }

    public override void HandleInput(KeyboardState current, KeyboardState previous, MouseState mouse)
    {
     
      
    }

    public override void Draw(SpriteBatch batch,SpriteEffects effects)
    {
        if(player.direction == 1)
        {
            _attackAnimation.Effects = SpriteEffects.FlipHorizontally;
        }
        else
        {
            _attackAnimation.Effects = SpriteEffects.None;
        }
        _attackAnimation.Draw(batch,player.position);

        

    }

    public override void Exit()
    {
        Console.WriteLine("exiting attackState");
        

    }
}