namespace OniGirl;

using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;

public class BossIdle : EnemyState
{
   
    private AnimatedSprite _idleAnimation;
    public override AnimatedSprite enemyAnimation => _idleAnimation;

    private const float IN_RANGE = 200f;

    private const float CAST_COOLDOWN = 3f; 
    private float _castTimer = CAST_COOLDOWN;
   

    public BossIdle(Enemy enemy) : base(enemy)
    {


        _idleAnimation  = enemy.gameAtlas.CreateAnimatedSprite("bossidle");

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

        

        Player player = world.GetPlayer();

        

        Vector2 toPlayer = enemy.position - player.position;
        float distance = toPlayer.Length();
        var boss = (Boss)enemy;


        if (_castTimer > 0f)
        {
            _castTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
        }


        if(distance < IN_RANGE)
        {
            enemy.SwitchState(boss.walkState);
        }
        else if (_castTimer <= 0f)
        {
            _castTimer = CAST_COOLDOWN;
            enemy.SwitchState(boss.castState);
        }

        

    
    }

    public override void Draw(SpriteBatch batch,SpriteEffects effects)
    {
         ((Boss)enemy).DrawBossAnimation(batch, _idleAnimation);

    }

    public override void Exit()
    {
        //Console.WriteLine("exiting idleState");
    }
}