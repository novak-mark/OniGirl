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
                Physics.TileCollision(physicsEnttiy.PhysicsBody);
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

    void HandleCollisions()
    {

        for (int i = 0; i < _entities.Count; i++)
            for (int j = i + 1; j < _entities.Count; j++)
                if (_entities[i].Bounds.Intersects(_entities[j].Bounds))
                {
                    _entities[i].OnHit(_entities[j], this);
                    _entities[j].OnHit(_entities[i], this);
                    
                }
    }

    public void Spawn(Entity newEntity)
    {
        _toAdd.Add(newEntity);
    }
}