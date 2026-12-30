namespace OniGirl;
using OniGirl.Physics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

public abstract class Entity
{
    public virtual Vector2 position { get; set; }

    public bool IsDead;                      
    public abstract Rectangle Bounds { get; }

    public abstract void Update(GameTime gt, World world);
    public abstract void Draw(SpriteBatch batch);
    public abstract void OnCollisionHit(Entity other, World world);

    public abstract void OnAttackHit(Entity other, World world);
}


public abstract class PhysicsEntity : Entity
{
    public PhysicsBody PhysicsBody = new();
    public bool HasGravity 
    {
        get => PhysicsBody.IsGravity;
        set => PhysicsBody.IsGravity= value;
    }

    public Vector2 velocity { get => PhysicsBody.Velocity; set => PhysicsBody.Velocity = value; }
    public override Vector2 position { get => PhysicsBody.Position; set => PhysicsBody.Position = value; }
    public override Rectangle Bounds => PhysicsBody.Bounds;
}

public abstract class LivingEntity : PhysicsEntity
{
    public int MaxHP { get; }
    public int CurrentHP { get; set; }

    public LivingEntity(int maxHP)
    {
        MaxHP = maxHP;
        CurrentHP = MaxHP;
    }
}