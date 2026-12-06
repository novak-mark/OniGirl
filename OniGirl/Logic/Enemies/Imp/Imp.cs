namespace OniGirl;
using System;
using System.Transactions;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;


public class Imp : Enemy
{

    public EnemyState idleState;
    public EnemyState hitState;

    public EnemyState attackState;

    public EnemyState deathState;
    public float SPEED = 2.5f;

    // NEW: player + projectile list
    public Player targetPlayer;
    public List<Projectile> projectiles;

    public float shootCooldown = 0f;
    public const float SHOOT_COOLDOWN_TIME = 2f;   // seconds between shots
    public const float ATTACK_RANGE = 400f;         // pixels


    public SpriteEffects effect;


     public Imp(TextureAtlas gameAtlas, Vector2 startPosition, int HP,float scaleFactor, Player player, List<Projectile> projectiles)
        : base(gameAtlas, startPosition, HP, scaleFactor)
    {
        this.idleState = new ImpIdle(this);
        this.hitState = new ImpHit(this);
        this.deathState = new ImpDeath(this);
        this.attackState = new ImpAttack(this);

        this.targetPlayer = player;
        this.projectiles = projectiles;

        currentState = idleState;

    } 

    public override void Update(GameTime gameTime)
    {
        if(is_dead == false)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (shootCooldown > 0f) shootCooldown -= dt;
            currentState.Update(gameTime);      
        }
        
    }

     public bool PlayerInRange()
    {
        return Vector2.DistanceSquared(position, targetPlayer.position)
               <= ATTACK_RANGE * ATTACK_RANGE;
    }

    public void FireProjectile()
    {
        // Fire toward the player's facing
        int dir = (targetPlayer.position.X < position.X) ? -1 : 1;
        var p = new Projectile(gameAtlas, position, dir);
        projectiles.Add(p);
        shootCooldown = SHOOT_COOLDOWN_TIME;
    }

    public override void Draw(SpriteBatch batch)
    {
        if(is_dead == false)
        {
            currentState?.Draw(batch,effect); 
        }    
    }
}