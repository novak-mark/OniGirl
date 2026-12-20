namespace OniGirl;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;

public class SkullDeath : EnemyState
{
   
    private AnimatedSprite _deathAnimation;
    public override AnimatedSprite enemyAnimation => _deathAnimation;


    private const int KNOCKBACK = 20;

    private const int ActiveStartFrame = 1;
    private const int ActiveEndFrame   = 4;


    private bool _applied = false;
   

    public SkullDeath(Enemy enemy) : base(enemy)
    {


        _deathAnimation  = enemy.gameAtlas.CreateAnimatedSprite("skulldeath");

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
        

        Player player = world.GetPlayer();

        int current_frame = _deathAnimation.GetCurrentFrame();

        if(_applied == false && current_frame >= ActiveStartFrame && current_frame <= ActiveEndFrame )
        {
            player.TakeDMG(2,enemy.PhysicsBody.Position.X,25f);
            _applied = true;
            
        }
        
        if(_deathAnimation.PlayOnce(gameTime))
        {
            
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