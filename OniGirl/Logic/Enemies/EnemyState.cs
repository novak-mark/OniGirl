namespace  OniGirl;
using System.Transactions;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;


public abstract class EnemyState : EntityState<Enemy>
{
    protected Enemy enemy => entityType;
   
    public abstract AnimatedSprite enemyAnimation {get; }

    
    public override AnimatedSprite entityAnimation => enemyAnimation;

    
    protected EnemyState(Enemy enemy) : base(enemy) { }

}




