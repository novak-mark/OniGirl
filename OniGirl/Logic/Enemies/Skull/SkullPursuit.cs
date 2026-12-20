namespace OniGirl;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;

public class SkullPursuit : EnemyState
{
    private AnimatedSprite _idleAnimation;

    private const float SPEED = 1.5f;

    private const float EXPLODE_DISTANCE = 20f;
    public override AnimatedSprite enemyAnimation => _idleAnimation;

    private bool _fired;

    public SkullPursuit(Enemy enemy) : base(enemy)
    {
        _idleAnimation = enemy.gameAtlas.CreateAnimatedSprite("skullidle");
        _idleAnimation.Origin = new Vector2(
            _idleAnimation.sourceRegion.textureWidth  / 2f,
            _idleAnimation.sourceRegion.textureHeight / 2f
        );
        _idleAnimation.Scale = new Vector2(enemy.ScaleFactor, enemy.ScaleFactor);
    }

    public override void Enter()
    {
        _fired = false;
       
    }

    public override void Update(GameTime gameTime,World world)
    {
        //movetowards player
        
        enemy.PhysicsBody.Velocity.Y = 0;

        Player player = world.GetPlayer();
        var skull = (Skull)enemy;
            

        Vector2 distance_to_player = player.position - enemy.position;

        if(distance_to_player.Length() <= EXPLODE_DISTANCE)
        {
            enemy.PhysicsBody.Velocity = Vector2.Zero;
            skull.SwitchState(skull.deathState);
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
    


        _idleAnimation.Update(gameTime);


    }

    public override void Draw(SpriteBatch batch, SpriteEffects effects)
    {
        _idleAnimation.Effects = enemy.direction == 1
            ? SpriteEffects.FlipHorizontally
            : SpriteEffects.None;
        _idleAnimation.Draw(batch, enemy.position);
    }

    public override void Exit() { }
}