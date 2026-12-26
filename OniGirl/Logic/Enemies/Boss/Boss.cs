namespace OniGirl;
using System;
using System.Transactions;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;


public class Boss : Enemy
{

    const int CHEST_W = 64;
    const int CHEST_H = 64;

    private const float BODY_X = 106f; // estimate, nudge a few pixels if needed
    private const float FEET_Y = 93f;  // bottom of the frame
    

    public EnemyState idleState;
    public EnemyState hitState;

    public EnemyState walkState;

    public EnemyState attackState;

    public EnemyState castState;
    



    public EnemyState deathState;
    public float SPEED = 2.5f;

    // NEW: player + projectile list
    public Player targetPlayer;
  




    public SpriteEffects effect;


     public Boss(TextureAtlas gameAtlas, Vector2 startPosition, int HP,float scaleFactor, Player player)
        : base(gameAtlas, startPosition, HP, scaleFactor)
    {
        this.idleState = new BossIdle(this);
        this.walkState = new BossWalk(this);
        this.hitState = new BossHit(this);
        this.deathState = new BossDeath(this);
        this.attackState = new BossAttack(this);
        this.castState = new BossCast(this);

        this.targetPlayer = player;
        

        currentState = idleState;
        PhysicsBody.Position = startPosition;
        PhysicsBody.Update(CHEST_W,CHEST_H);

        HasGravity = true;

    } 

    public override void Update(GameTime gameTime,World world)
    {
        if (is_dead == false)
        {
            currentState.Update(gameTime, world);
        }

    }


    public override void OnAttackHit(Entity other, World world)
    {
       Console.WriteLine("boss was hit");
       this.TakeDmg(1);
       this.SwitchState(hitState);
    }

    public override void OnCollisionHit(Entity other, World world)
    {
        
    }
    public void DrawBossAnimation(SpriteBatch batch, AnimatedSprite animation)
    {
        const float FRAME_W = 140f;
        const float BODY_X = 106f; // estimate, tune by eye
        const float FEET_Y = 93f;

        bool flipped = direction == 1;
        animation.Effects = flipped ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
        animation.Scale = new Vector2(ScaleFactor, ScaleFactor);
        animation.Origin = new Vector2(
            flipped ? FRAME_W - BODY_X : BODY_X,
            FEET_Y - CHEST_H / 2f);

        animation.Draw(batch, position);
    }


    public override void Draw(SpriteBatch batch)
    {
        if(is_dead == false)
        {
            currentState?.Draw(batch,effect); 
        }    
    }
}