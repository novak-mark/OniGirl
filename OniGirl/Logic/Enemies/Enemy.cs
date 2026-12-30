namespace  OniGirl;
using System;
using System.Transactions;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

public abstract class Enemy : LivingEntity
{
    protected EnemyState currentState;
    private int _maxHP;

    public int currentHP;

    public int direction;

    public int width;

    public int height;

    public TextureAtlas gameAtlas;

    public Vector2 Origin;

    public SpriteEffects Effect;

    public bool IsDying;
    public bool is_dead;

    public float ScaleFactor {get; set;}

  



    public Enemy(TextureAtlas gameAtlas,Vector2 startPosition, int HP,float scaleFactor) : base(HP)
    {
        this.gameAtlas = gameAtlas;
        PhysicsBody.Position = startPosition;
        this._maxHP = HP;

        this.currentHP = _maxHP;

        this.ScaleFactor = scaleFactor;

        this.direction = 0;

        this.width = 64;
        this.height = 64;

        is_dead = false;
        

       
    }

    public void TakeDmg(int DMG)
    {
        if (is_dead || IsDying)
        {
            return;   
        }
        currentHP -= DMG;
        if(currentHP <= 0)
        {
            //for death animation
            IsDying = true;
            
        }
    }

    public void SwitchState(EnemyState newState)
    {
        currentState?.Exit();

        currentState = newState;

        currentState.Enter();
    }

}