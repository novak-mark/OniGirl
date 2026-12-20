namespace OniGirl;

using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;

public class SkullIdle : EnemyState
{
   
    private AnimatedSprite _idleAnimation;
    public override AnimatedSprite enemyAnimation => _idleAnimation;


     private const float IN_RANGE = 200f;
   

    public SkullIdle(Enemy enemy) : base(enemy)
    {


        _idleAnimation  = enemy.gameAtlas.CreateAnimatedSprite("skullidle");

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

       
        //get the distance to the player

        Player player = world.GetPlayer();

        Vector2 toPlayer = enemy.position - player.position;
        float distance = toPlayer.Length();

        if(distance < IN_RANGE)
        {
            var skull = (Skull)enemy;
            enemy.SwitchState(skull.pursuitState);
        }
        
        _idleAnimation.Update(gameTime);


        
        
      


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