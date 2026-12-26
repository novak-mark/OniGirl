namespace OniGirl;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;

public class BossHit : EnemyState
{
   
    private AnimatedSprite _hitAnimation;
    public override AnimatedSprite enemyAnimation => _hitAnimation;

   

    public BossHit(Enemy enemy) : base(enemy)
    {


        _hitAnimation  = enemy.gameAtlas.CreateAnimatedSprite("bosshurt");

        _hitAnimation.Origin = new Vector2(
            _hitAnimation.sourceRegion.textureWidth  / 2f,
            _hitAnimation.sourceRegion.textureHeight / 2f
        );

        _hitAnimation.Scale = new Vector2(enemy.ScaleFactor,enemy.ScaleFactor);

             
    }
    public override void Enter()
    {
        //Console.WriteLine("Idle State");
    }

    public override void Update(GameTime gameTime,World world)
    {
        enemy.PhysicsBody.Velocity.X = 0;
        
        enemy.PhysicsBody.Velocity.Y = 0;

        
        if(_hitAnimation.PlayOnce(gameTime))
        {
            if(enemy is Boss boss)
            {
                if(enemy.IsDying)
                {
                    enemy.SwitchState(boss.deathState);
                }
                else
                {
                    enemy.SwitchState(boss.idleState);    
                }
            }
            
        }
        
    }

    

    public override void Draw(SpriteBatch batch,SpriteEffects effects)
    {
        ((Boss)enemy).DrawBossAnimation(batch, _hitAnimation);

    }

    public override void Exit()
    {
        //Console.WriteLine("exiting idleState");
    }
}