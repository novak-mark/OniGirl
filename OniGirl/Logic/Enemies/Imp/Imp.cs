namespace OniGirl;
using System;
using System.Transactions;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;


public class Imp : Enemy
{

    const int CHEST_W = 32;
    const int CHEST_H = 32;
    

    public EnemyState idleState;
    public EnemyState hitState;

    public EnemyState attackState;

    public EnemyState deathState;
    public float SPEED = 2.5f;

    // NEW: player + projectile list
    public Player targetPlayer;
    public List<Projectile> projectiles;

    public float shootCooldown = 0f;
    public const float SHOOT_COOLDOWN_TIME = 5f;   // seconds between shots
    public const float ATTACK_RANGE = 800f;         // pixels

    public const int PROJECTILE_OFFSET = 100;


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
        PhysicsBody.Position = startPosition;
        PhysicsBody.Update(CHEST_W,CHEST_H);

        HasGravity = false;

    } 

    public override void Update(GameTime gameTime,World world)
    {
        if(is_dead == false)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (shootCooldown > 0f) shootCooldown -= dt;
            currentState.Update(gameTime,world);      
        }
        
    }

     public bool PlayerInRange()
    {
        return Vector2.DistanceSquared(position, targetPlayer.position)
               <= ATTACK_RANGE * ATTACK_RANGE;
    }

    public void FireProjectile()
    {
        
        int dir = (targetPlayer.position.X < position.X) ? -1 : 1;
        direction = dir;
        Vector2 projectilePosition = new Vector2(position.X + dir * PROJECTILE_OFFSET,position.Y);
        var p = new Projectile(gameAtlas, projectilePosition, dir);
        projectiles.Add(p);
        shootCooldown = SHOOT_COOLDOWN_TIME;
        
        Console.WriteLine($"imp={position.X}  player={targetPlayer.position.X}  spawn={projectilePosition.X}  dir={dir}");
    }

    public override void OnAttackHit(Entity other, World world)
    {
       Console.WriteLine("imp was hit");
       this.TakeDmg(1);
       this.SwitchState(hitState);
    }

    public override void OnCollisionHit(Entity other, World world)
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