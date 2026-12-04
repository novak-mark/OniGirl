using System;
using System.Transactions;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

public class Player
{
    private int _maxHP;

    private KeyboardState _currentKeyboard;

    private KeyboardState _previousKeyboard;
    public Vector2 velocity;

    public Rectangle collisionBox;

    public float SPEED = 2f;

    public float JUMP = 4f;

    public float GRAVITY = 10f;

    public float groundY;

    public Boolean isOnGround = true;

    public int currentHP;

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

    public PlayerJumpFall  fallJumpState;
    public PlayerJumpExit exitJumpState;
    public PlayerHeal healState;

    public PlayerHit hitState;
    public Vector2 position;

    public Vector2 playerOrigin;

    public SpriteEffects playerEffect;

     public float ScaleFactor {get; set;}

     private float gravity = 0.5f;

    

    public Player(TextureAtlas playerAtlas,int HP, Vector2 startPosition, float scaleFactor)
    {
        this.playerAtlas = playerAtlas;
        this._maxHP = HP;
        this.position = startPosition;

        this.groundY = startPosition.Y;

        

        this.ScaleFactor = scaleFactor;

        this.collisionBox = new Rectangle((int)startPosition.X,(int)startPosition.Y,64,64);


        currentHP = _maxHP;

        playerEffect = SpriteEffects.None;

        velocity = Vector2.Zero;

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
        
        currentState = idleState;

        this.width = (int)currentState.playerAnimation.Width;
        this.height = (int)currentState.playerAnimation.Height;

        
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
        
        
       collisionBox.X = (int) (position.X - (width / 2f));
       collisionBox.Y = (int) (position.Y - (height / 2f));
        
        currentState.Update(gameTime);

        
        
        

       
        

    }

    public void Draw(SpriteBatch batch)
    {
        currentState?.Draw(batch,playerEffect); 
         
    }

    public void TakeDMG(int DMG)
    {
        currentHP -= DMG;
        if(currentHP <= 0)
        {
            //player dead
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