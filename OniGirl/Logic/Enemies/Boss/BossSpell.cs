namespace OniGirl;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public class BossSpell: Entity
{
    private readonly AnimatedSprite _animation;
    
    private readonly float _scale;
    private bool _hasHit;

    public bool IsFinished { get; private set; }

    public BossSpell(TextureAtlas atlas, Vector2 floorPosition, float scale)
    {
        position = floorPosition;
        _scale = scale;
        _animation = atlas.CreateAnimatedSprite("bossspell");
        _animation.Origin = new Vector2(70f, 93f); 
        _animation.Scale = new Vector2(scale, scale);
    }
    
    public override Rectangle Bounds => Rectangle.Empty;

    public override void Update(GameTime gt, World world)
    {
        if (_animation.PlayOnce(gt))
        {
            IsDead = true;
            return;
        }

        int frame = _animation.GetCurrentFrame();
        if (_hasHit || frame < 6 || frame > 10) return;

        int w = (int)(30 * _scale), h = (int)(60 * _scale);
        var hitbox = new Rectangle((int)position.X - w / 2, (int)position.Y - h, w, h);

        Player player = world.GetPlayer();
        if (player != null && hitbox.Intersects(player.Bounds))
        {
            player.OnAttackHit(this, world);
            _hasHit = true; // only after a real hit
        }

    }

  
    public override void OnCollisionHit(Entity other, World world)
    {
      
    }

    public override void OnAttackHit(Entity other, World world) { }
    public override void Draw(SpriteBatch batch)
    {
        _animation.Draw(batch, position);
    }
}