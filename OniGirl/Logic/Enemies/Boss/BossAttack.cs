namespace  OniGirl;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;

public class BossAttack : EnemyState
{
   
    private AnimatedSprite _attackAnimation;
    

    public Rectangle? _attackBounds;

    //frames when the attack is active
    private const int ActiveStartFrame = 2;
    private const int ActiveEndFrame   = 4;

   
    public override AnimatedSprite enemyAnimation => _attackAnimation;

   
    public float Rotation,Depth;

    public Vector2 Origin;

    private const float PivotX = 137f;

    private bool _hasHit = false;

    


    public BossAttack(Enemy enemy) : base(enemy)
    {
      
        

        _attackAnimation  = enemy.gameAtlas.CreateAnimatedSprite("bossattack");

        _attackAnimation.Origin = new Vector2(
            _attackAnimation.sourceRegion.textureWidth  / 2f,
            _attackAnimation.sourceRegion.textureHeight / 2f
        );

        _attackAnimation.Scale = new Vector2(enemy.ScaleFactor,enemy.ScaleFactor);
             
    }
    public override void Enter()
    {
        Console.WriteLine("Attack State");
        _hasHit = false;
        
    }

    public override void Update(GameTime gameTime,World world)
    {
        enemy.PhysicsBody.Velocity.X = 0;
        enemy.PhysicsBody.Velocity.Y = 0;


        
        if(_attackAnimation.PlayOnce(gameTime))
        {
            if(enemy is Boss boss)
            {
                enemy.SwitchState(boss.idleState);     
            }
           
        }

        int current_frame = _attackAnimation.GetCurrentFrame();
        int offset = enemy.direction == 1 ? 125 : -125;
        if(current_frame >= ActiveStartFrame && current_frame <= ActiveEndFrame)
        {
            

            _attackBounds = new Rectangle(
            (int)(enemy.position.X - (enemy.width / 2f) + offset),
            (int)(enemy.position.Y - (enemy.height / 2f)),
            (int)enemy.width,
            (int)enemy.height
            );
            world.HasHit((Boss)enemy,(Rectangle)_attackBounds);
           


            
        }
        else
        {
            _attackBounds = null;
        }

       

        
    }


    public override void Draw(SpriteBatch batch,SpriteEffects effects)
    {
        ((Boss)enemy).DrawBossAnimation(batch, _attackAnimation);

    }

    public override void Exit()
    {
        Console.WriteLine("exiting attackState");
        

    }
}