namespace  OniGirl;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;

public class PlayerHit : PlayerState
{
   
    private AnimatedSprite _hitAnimation;
    public override AnimatedSprite playerAnimation => _hitAnimation;

    private const float PivotX = 42f;   
    private const float PivotY = 28f;   

    private const float KNOCK_X   = 5f;     
    private const float KNOCK_Y   = -4f;    
    private const float FRICTION  = 0.85f;  

    private float _friction;




    private int   _knockDir = 1;
    private float _knockX;

    private float _knock_forceX = KNOCK_X;


    public float Rotation, Scale, Depth;

    public Vector2 Origin;

    public void SetKnockback(int dir,float force = KNOCK_X)
    {
        _knockDir = dir;
        _knock_forceX = force;
    }


    public PlayerHit(Player player) : base(player)
    {
      

        _hitAnimation  = player.playerAtlas.CreateAnimatedSprite("playerhit");

          _hitAnimation.Origin = new Vector2(
            _hitAnimation.sourceRegion.textureWidth  / 2f,
            _hitAnimation.sourceRegion.textureHeight / 2f
        );

        _hitAnimation.Scale = new Vector2(player.ScaleFactor,player.ScaleFactor);

             
    }
    public override void Enter()
    {
        Console.WriteLine("Playerhit State");

        _knockX = _knockDir * _knock_forceX;
       
        player.PhysicsBody.Velocity.X = _knockDir * _knock_forceX;
        player.PhysicsBody.Velocity.Y = KNOCK_Y;
        
    }

    public override void Update(GameTime gameTime,World world)
    {
        _knockX *= FRICTION;
        if (MathF.Abs(_knockX) < 0.1f) 
        {
            _knockX = 0f;
        }
        player.PhysicsBody.Velocity.X = _knockX;
    
        
        if(_hitAnimation.PlayOnce(gameTime))
        {
            player.SwitchState(player.idleState);
        }
               
    }

    public override void HandleInput(KeyboardState current, KeyboardState previous, MouseState mouse)
    {
     
       
    }

    public override void Draw(SpriteBatch batch,SpriteEffects effects)
    {
        bool flip = false;
        if(player.direction == 1)
        {
             _hitAnimation.Effects = SpriteEffects.FlipHorizontally;
             flip = true;
        }
        else
        {
            _hitAnimation.Effects = SpriteEffects.None;
            flip = false;
        }
        

        float frameWidth = _hitAnimation.sourceRegion.textureWidth;
        float frameHeight = _hitAnimation.sourceRegion.textureHeight;

        _hitAnimation.Origin = new Vector2(flip ? frameWidth - PivotX : PivotX, frameHeight / 2f);
        _hitAnimation.Draw(batch, player.position);

    }

    public override void Exit()
    {
        Console.WriteLine("PlayerHit exit");
        

    }
}