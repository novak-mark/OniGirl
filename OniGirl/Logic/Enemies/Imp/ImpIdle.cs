namespace OniGirl;

using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;

public class ImpIdle : EnemyState
{
   
    private AnimatedSprite _idleAnimation;
    public override AnimatedSprite enemyAnimation => _idleAnimation;

   

    public ImpIdle(Enemy enemy) : base(enemy)
    {


        _idleAnimation  = enemy.gameAtlas.CreateAnimatedSprite("impidle");

        _idleAnimation.Origin = new Vector2(
            _idleAnimation.sourceRegion.textureWidth  / 2f,
            _idleAnimation.sourceRegion.textureHeight / 2f
        );

        _idleAnimation.Scale = new Vector2(enemy.ScaleFactor,enemy.ScaleFactor);

             
    }
    public override void Enter()
    {
        //Console.WriteLine("Idle State");
    }

    public override void Update(GameTime gameTime,World world)
    {
        enemy.PhysicsBody.Velocity.X = 0;
        
        enemy.PhysicsBody.Velocity.Y = 0;

        
        _idleAnimation.Update(gameTime);

        var imp = (Imp)enemy;
        if (imp.PlayerInRange() && imp.shootCooldown <= 0f)
        {
            imp.SwitchState(imp.attackState);
        }


    }

    

    public override void Draw(SpriteBatch batch,SpriteEffects effects)
    {
        if(enemy.direction == 1)
        {
            _idleAnimation.Effects = SpriteEffects.FlipHorizontally;
        }
        else
        {
            _idleAnimation.Effects = SpriteEffects.None;
        }
        _idleAnimation.Draw(batch,enemy.position);

    }

    public override void Exit()
    {
        //Console.WriteLine("exiting idleState");
    }
}