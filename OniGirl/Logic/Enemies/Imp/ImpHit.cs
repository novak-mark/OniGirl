namespace OniGirl;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;

public class ImpHit : EnemyState
{
   
    private AnimatedSprite _hitAnimation;
    public override AnimatedSprite enemyAnimation => _hitAnimation;

   

    public ImpHit(Enemy enemy) : base(enemy)
    {


        _hitAnimation  = enemy.gameAtlas.CreateAnimatedSprite("imphit");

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
            if(enemy is Imp imp)
            {
                if(enemy.IsDying)
                {
                    enemy.SwitchState(imp.deathState);
                }
                else
                {
                    enemy.SwitchState(imp.idleState);    
                }
            }
            
        }
        
    }

    

    public override void Draw(SpriteBatch batch,SpriteEffects effects)
    {
        if(enemy.direction == 1)
        {
            _hitAnimation.Effects = SpriteEffects.FlipHorizontally;
        }
        else
        {
            _hitAnimation.Effects = SpriteEffects.None;
        }
        _hitAnimation.Draw(batch,enemy.position);

    }

    public override void Exit()
    {
        //Console.WriteLine("exiting idleState");
    }
}