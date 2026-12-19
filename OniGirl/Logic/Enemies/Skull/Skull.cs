namespace OniGirl;
using System;
using System.Transactions;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;


public class Skull : Enemy
{

    public EnemyState idleState;

    public EnemyState deathState;
    public float SPEED = 2.5f;

    // NEW: player + projectile list
    public Player targetPlayer;
   


    public SpriteEffects effect;


     public Skull(TextureAtlas gameAtlas, Vector2 startPosition, int HP,float scaleFactor, Player player)
        : base(gameAtlas, startPosition, HP, scaleFactor)
    {
        this.idleState = new SkullIdle(this);
        this.deathState = new SkullDeath(this);

        this.targetPlayer = player;
       

        currentState = idleState;

        HasGravity = false;

    } 

    public override void Update(GameTime gameTime,World other)
    {
        if(is_dead == false)
        {
            currentState.Update(gameTime);      
        }
        
    }
    public override void OnHit(Entity other, World world)
    {
        
    }
 

    public override void Draw(SpriteBatch batch)
    {
        if(is_dead == false)
        {
            currentState?.Draw(batch,effect); 
        }    
    }
}