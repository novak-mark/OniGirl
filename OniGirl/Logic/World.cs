namespace OniGirl;

using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OniGirl.Physics;

public class World
{
    public Player Player { get; set; }
    public PhysicsWorld Physics;

    private List<Entity> _entities = new();

    private List<Entity> _toAdd = new();

    public void Update(GameTime gt)
    {
        foreach (var entity in _entities)
        {
            entity.Update(gt, this);

            //tile collision:
            if(entity is PhysicsEntity physicsEnttiy)
            {
                CollisionType currentCollisions = Physics.TileCollision(physicsEnttiy.PhysicsBody);
                if(currentCollisions.Trap)
                {
                    if(entity is Player playerEntity)
                    {
                        playerEntity.TakeDMG(1,-playerEntity.position.X,50);
                        break;
                    }
                }
            }

        }

        //objet collision:

        foreach(var entity in _entities)
        {
            if(entity is not PhysicsEntity physicsEntity || physicsEntity.IsDead)
            {
                continue;
            }
            foreach(var other in _entities)
            {
                if(other == entity || other is not PhysicsEntity otherPhysicsEntity || other.IsDead || entity is Player)
                {
                    continue;
                }

                Physics.ObjectCollision(physicsEntity.PhysicsBody,otherPhysicsEntity.PhysicsBody);
            }

        }

        HandleCollisions();
        _entities.RemoveAll(entity => entity.IsDead);
        _entities.AddRange(_toAdd);
        _toAdd.Clear();
        
    }

    //attack collisions

    public void HasHit(Entity attackingEntity,Rectangle attackBounds)
    {
        foreach(var entity in _entities)
        {
            //skip the entity that is doing the attack
            if(entity == attackingEntity)
            {
                continue;
            }
            
            
            if(attackBounds.Intersects(entity.Bounds))
            {
                //entity was hit
                entity.OnAttackHit(attackingEntity,this);
                break;
            }
            
        }
    }

    public void Save()
    {
        List<EntityData> data = new List<EntityData>();
        foreach(var entity in _entities)
        {
            if(entity.IsDead) { continue; }

            data.Add(new EntityData
            {
               Type = entity.GetType().Name,
               Position = entity.position,
               HP = entity is LivingEntity live ? live.CurrentHP : 0
            });

        }

        SaveSystem.Save(data);
    }

    //find the player

    public Player GetPlayer()
    {
        foreach(var entity in _entities)
        {
            if(entity is Player oniGirl && oniGirl.is_dead == false)
            {
                return oniGirl;
            }
        }
        return null;
    }
    

    void HandleCollisions()
    {

        for (int i = 0; i < _entities.Count; i++)
            for (int j = i + 1; j < _entities.Count; j++)
                if (_entities[i].Bounds.Intersects(_entities[j].Bounds))
                {
                    _entities[i].OnCollisionHit(_entities[j], this);
                    _entities[j].OnCollisionHit(_entities[i], this);
                    
                }
    }
    public void Draw(SpriteBatch batch)
    {
        foreach (var e in _entities) e.Draw(batch);
    }

    public void Clear()
    {
        _entities.Clear();
        _toAdd.Clear();
    }

    public void Spawn(Entity newEntity)
    {
        _toAdd.Add(newEntity);
    }
}