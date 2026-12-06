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
        _attackAnimation = enemy.gameAtlas.CreateAnimatedSprite("impidle"); // your cast anim
        _attackAnimation.Origin = new Vector2(
            _attackAnimation.sourceRegion.textureWidth  / 2f,
            _attackAnimation.sourceRegion.textureHeight / 2f
        );
        _attackAnimation.Scale = new Vector2(enemy.ScaleFactor, enemy.ScaleFactor);
    }

    public override void Enter()
    {
        _fired = false;
        _attackAnimation.Reset(); // if your AnimatedSprite supports it
    }

    public override void Update(GameTime gameTime)
    {
        enemy.velocity.X = 0;
        enemy.velocity.Y = 0;

        _attackAnimation.Update(gameTime);

        // Fire once, partway through the animation
        if (!_fired && _attackAnimation.GetCurrentFrame() >= 2) // tune to your anim
        {
            ((Imp)enemy).FireProjectile();
            _fired = true;
        }

        // Animation finished → back to idle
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