namespace  OniGirl;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;

public class BossCast : EnemyState
{
   
    private AnimatedSprite _castAnimation;

    private AnimatedSprite _spellAnimation;
    

    public Rectangle? _attackBounds;

    private Vector2 _spellPosition;

    //frames when the attack is active
    private const int ActiveStartFrame = 6;
    private const int ActiveEndFrame   = 9;

    private const int RANGE = 400;

   
    public override AnimatedSprite enemyAnimation => _castAnimation;

   
    public float Rotation,Depth;

    public Vector2 Origin;

    private const float PivotX = 137f;

    private bool _spawned = false;

    private Random rnd = new Random();


    public BossCast(Enemy enemy) : base(enemy)
    {
      
        

        _castAnimation  = enemy.gameAtlas.CreateAnimatedSprite("bosscast");

        _spellAnimation = enemy.gameAtlas.CreateAnimatedSprite("bossspell");

        _castAnimation.Origin = new Vector2(
            _castAnimation.sourceRegion.textureWidth  / 2f,
            _castAnimation.sourceRegion.textureHeight / 2f
        );

        

        _castAnimation.Scale = new Vector2(enemy.ScaleFactor,enemy.ScaleFactor);
             
    }
    public override void Enter()
    {
        Console.WriteLine("Cast State");
        _spawned = false;
        
    }

    public override void Update(GameTime gameTime,World world)
    {
        enemy.PhysicsBody.Velocity.X = 0;
        enemy.PhysicsBody.Velocity.Y = 0;


        
       

        int current_frame = _castAnimation.GetCurrentFrame();
        int offset = enemy.direction == 1 ? 125 : -125;
        if(!_spawned && current_frame >= ActiveStartFrame)
        {
            
            int count = rnd.Next(1,4);
            float floorY = enemy.PhysicsBody.Bounds.Bottom;
            
            for(int i=0; i < count; i++)
            {
                float positionX = world.Player.position.X + rnd.Next(-100,100);

                world.Spawn(new BossSpell(enemy.gameAtlas,new Vector2(positionX,floorY),enemy.ScaleFactor));

            }

            _spawned = true;

            //check if attackbox interesects with anyhitbox:
            //world.HasHit(player,(Rectangle)_attackBounds);


            
        }
        else
        {
            _attackBounds = null;
        }

        if(_castAnimation.PlayOnce(gameTime))
        {
            if(enemy is Boss boss)
            {
                enemy.SwitchState(boss.idleState);     
            }
           
        }
       

        
    }


    public override void Draw(SpriteBatch batch,SpriteEffects effects)
    {
        ((Boss)enemy).DrawBossAnimation(batch, _castAnimation);
        


    }

    public override void Exit()
    {
        Console.WriteLine("exiting castState");
        

    }
}