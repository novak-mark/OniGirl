namespace OniGirl;

using System.Transactions;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;


public abstract class EntityState<T>  where T : Entity
{
    protected T entityType;
   
    public abstract AnimatedSprite entityAnimation {get; }

    
    protected EntityState(T newEntity)
    {
        this.entityType = newEntity;
    }

    public abstract void Enter();

    public abstract void Update(GameTime gameTime, World world);


    public abstract void Draw(SpriteBatch batch,SpriteEffects effects);

    

    public abstract void Exit();

}




