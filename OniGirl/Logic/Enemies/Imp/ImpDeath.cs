namespace OniGirl;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;

public class ImpDeath : EnemyState
{
   
    private AnimatedSprite _deathAnimation;
    public override AnimatedSprite enemyAnimation => _deathAnimation;

   

    public ImpDeath(Enemy enemy) : base(enemy)
    {


        _deathAnimation  = enemy.gameAtlas.CreateAnimatedSprite("impdeath");

        _deathAnimation.Origin = new Vector2(
            _deathAnimation.sourceRegion.textureWidth  / 2f,
            _deathAnimation.sourceRegion.textureHeight / 2f
        );

        _deathAnimation.Scale = new Vector2(enemy.ScaleFactor,enemy.ScaleFactor);

             
    }
    public override void Enter()
    {
        //Console.WriteLine("Idle State");
    }

    public override void Update(GameTime gameTime,World world)
    {
        enemy.PhysicsBody.Velocity.X = 0;
        
        enemy.PhysicsBody.Velocity.Y = 0;

        
        if(_deathAnimation.PlayOnce(gameTime))
        {
            Console.WriteLine("enemy death");
            
            enemy.is_dead = true;
        }
        
    }

    

    public override void Draw(SpriteBatch batch,SpriteEffects effects)
    {
        if(enemy.direction == 1)
        {
            _deathAnimation.Effects = SpriteEffects.FlipHorizontally;
        }
        else
        {
            _deathAnimation.Effects = SpriteEffects.None;
        }
        _deathAnimation.Draw(batch,enemy.position);

    }

    public override void Exit()
    {
        //Console.WriteLine("exiting idleState");
    }
}