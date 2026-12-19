namespace  OniGirl;
using System.Transactions;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;


public abstract class PlayerState :  EntityState<Player>
{
    protected Player player => entityType;
   
    public abstract AnimatedSprite playerAnimation {get; }

     public abstract void HandleInput(KeyboardState current, KeyboardState previous, MouseState mouse);
    public override AnimatedSprite entityAnimation => playerAnimation;

    
    protected PlayerState(Player player) : base(player) { }


}




