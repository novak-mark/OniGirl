namespace OniGirl;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;

public class ImpAttack : EnemyState
{
    private AnimatedSprite _attackAnimation;
    public override AnimatedSprite enemyAnimation => _attackAnimation;

    private bool _fired;

    public ImpAttack(Enemy enemy) : base(enemy)
    {
        _attackAnimation = enemy.gameAtlas.CreateAnimatedSprite("impidle");
        _attackAnimation.Origin = new Vector2(
            _attackAnimation.sourceRegion.textureWidth  / 2f,
            _attackAnimation.sourceRegion.textureHeight / 2f
        );
        _attackAnimation.Scale = new Vector2(enemy.ScaleFactor, enemy.ScaleFactor);
    }

    public override void Enter()
    {
        _fired = false;
       
    }

    public override void Update(GameTime gameTime,World world)
    {
        enemy.PhysicsBody.Velocity.X = 0;
        enemy.PhysicsBody.Velocity.Y = 0;

        _attackAnimation.Update(gameTime);

       
        if (!_fired && _attackAnimation.GetCurrentFrame() >= 2) 
        {
            ((Imp)enemy).FireProjectile();
            
            _fired = true;
        }

        if (_attackAnimation.PlayOnce(gameTime))
        {
            var imp = (Imp)enemy;
            imp.SwitchState(imp.idleState);
        }
    }

    public override void Draw(SpriteBatch batch, SpriteEffects effects)
    {
        _attackAnimation.Effects = enemy.direction == 1
            ? SpriteEffects.FlipHorizontally
            : SpriteEffects.None;
        _attackAnimation.Draw(batch, enemy.position);
    }

    public override void Exit() { }
}