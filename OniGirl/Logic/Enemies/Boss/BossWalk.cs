namespace OniGirl;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;

public class BossWalk : EnemyState
{
    private AnimatedSprite _walkAnimation;

    private const float SPEED = 1.5f;

    private const float ATTACK_DISTANCE = 200f;

    private const float ATTACK_COOLDOWN = 5f;

    private const float GIVE_UP_DISTANCE = 300f;
    private float _attackTimer = 0f;

    
    public override AnimatedSprite enemyAnimation => _walkAnimation;



    public BossWalk(Enemy enemy) : base(enemy)
    {
        _walkAnimation = enemy.gameAtlas.CreateAnimatedSprite("bosswalk");
        _walkAnimation.Origin = new Vector2(
            _walkAnimation.sourceRegion.textureWidth  / 2f,
            _walkAnimation.sourceRegion.textureHeight / 2f
        );
        _walkAnimation.Scale = new Vector2(enemy.ScaleFactor, enemy.ScaleFactor);
    }

    public override void Enter()
    {
       
       
    }

    public override void Update(GameTime gameTime,World world)
    {
        //movetowards player
        
        enemy.PhysicsBody.Velocity.Y = 0;

        Player player = world.GetPlayer();
        var boss = (Boss)enemy;

         if (_attackTimer > 0f)
        {
            _attackTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
        }
            

        Vector2 distance_to_player = player.position - enemy.position;
        if(distance_to_player.Length() > GIVE_UP_DISTANCE)
        {
            boss.SwitchState(boss.idleState);
        }
        enemy.direction = distance_to_player.X > 0 ? 1 : 0;

        if(distance_to_player.Length() <= ATTACK_DISTANCE)
        {
            enemy.PhysicsBody.Velocity.X = 0;
            if(_attackTimer <= 0f)
            {
                _attackTimer = ATTACK_COOLDOWN;
                boss.SwitchState(boss.attackState);
                
            }
            
        }

        float dx = distance_to_player.X;
        if(dx > 0)
        {
            enemy.direction = 1;
            enemy.PhysicsBody.Velocity.X = SPEED;
        }
        else if (dx < 0)
        {
            enemy.direction = 0;
            enemy.PhysicsBody.Velocity.X = -SPEED;
        }
    
        _walkAnimation.Update(gameTime);


    }

    public override void Draw(SpriteBatch batch, SpriteEffects effects)
    {
        ((Boss)enemy).DrawBossAnimation(batch, _walkAnimation);
    }

    public override void Exit() { }
}