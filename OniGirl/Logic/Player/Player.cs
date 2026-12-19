namespace OniGirl;



using OniGirl.Physics;
using System;
using System.Transactions;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;


public class Player
{
    const int LEG_W = 30;
    const int LEG_H = 8;
    const int CHEST_W = 42;
    const int CHEST_H = 64;


    private int _maxHP;

    private KeyboardState _currentKeyboard;

    private KeyboardState _previousKeyboard;

    public Vector2 velocity;
  

    public PhysicsBody physicsBody;

    //public PhysicsBody legBody;

    //public Rectangle legBox;        
    //public Rectangle chestBox;        
    public Rectangle hurtBox;         

    public float SPEED = 2f;

    public float JUMP = 18f;

    public float GRAVITY = 0.5f;

    public float groundY;

    public int currentHP;

    public bool is_dead;

    public TextureAtlas playerAtlas;

    public int direction;

    public int width;

    public int height;

    public PlayerState currentState;
    
    public PlayerIdle idleState;

    public PlayerWalk walkState;

    public PlayerRun runState;

    public PlayerAttack attackState;

    public PlayerCrouch crouchState;

    public PlayerExitRun exitRunState;
    public PlayerRunTurn turnRunState;

    public PlayerJumpStart startJumpState;

    public PlayerState deathState;

    public PlayerJumpFall  fallJumpState;
    public PlayerJumpExit exitJumpState;
    public PlayerHeal healState;

    public PlayerHit hitState;
    public Vector2 position;

    public Vector2 playerOrigin;

    public SpriteEffects playerEffect;

    public float ScaleFactor {get; set;}


    

    public Player(TextureAtlas playerAtlas,int HP, Vector2 startPosition, float scaleFactor)
    {
        this.playerAtlas = playerAtlas;
        this._maxHP = HP;
        this.position = startPosition;

        this.groundY = startPosition.Y;

        

        this.ScaleFactor = scaleFactor;

        physicsBody = new PhysicsBody
        {
            Position = startPosition,
            Velocity = Vector2.Zero
        };
        physicsBody.Update(CHEST_W,CHEST_H);
        


        currentHP = _maxHP;

        playerEffect = SpriteEffects.None;

        

        idleState = new PlayerIdle(this);
        walkState = new PlayerWalk(this);
        crouchState = new PlayerCrouch(this);
        runState = new PlayerRun(this);
        attackState = new PlayerAttack(this);
        exitRunState = new PlayerExitRun(this);
        turnRunState = new PlayerRunTurn(this);
        healState = new PlayerHeal(this);
        startJumpState = new PlayerJumpStart(this);
        fallJumpState = new PlayerJumpFall(this);
        exitJumpState = new PlayerJumpExit(this);
        hitState = new PlayerHit(this);
        deathState = new PlayerDeath(this);
        
        currentState = idleState;

        this.width = (int)currentState.playerAnimation.Width;
        this.height = (int)currentState.playerAnimation.Height;


      

        
        //this.chestBox = new Rectangle((int)startPosition.X, (int) startPosition.Y,CHEST_W,CHEST_H);
        //this.legBox = new Rectangle((int)startPosition.X, (int) startPosition.Y,LEG_W,LEG_H);

        is_dead = false;
        
        
    }

    public void SwitchState(PlayerState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentState?.Enter();

    }
  

    public void HandleInput()
    {
        _previousKeyboard = _currentKeyboard;
        _currentKeyboard = Keyboard.GetState();

        MouseState mouse = Mouse.GetState();

        currentState.HandleInput(_currentKeyboard,_previousKeyboard,mouse);
    
        
    }
    public void Update(GameTime gameTime)
    {

        currentState.Update(gameTime);

    }

    public void Draw(SpriteBatch batch)
    {
        currentState?.Draw(batch,playerEffect); 
         
    }

    public void TakeDMG(int DMG, float sourceX)
    {
        currentHP -= DMG;
        if(currentHP <= 0)
        {
            SwitchState(deathState);
            Console.WriteLine("player is dead");
            is_dead = true;
        }
        else
        {
            int knock_back_dir = position.X < sourceX ? -1 : 1;
            hitState.SetKnockback(knock_back_dir);
            SwitchState(hitState);
        }
        
    }

    public void Heal(int amount)
    {
        currentHP += amount;
        if(currentHP >= _maxHP)
        {
            currentHP = _maxHP;
        }
    }


}