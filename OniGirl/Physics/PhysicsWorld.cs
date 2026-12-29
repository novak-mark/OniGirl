namespace OniGirl.Physics;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Xna.Framework;


public class PhysicsWorld
{
    public const float GRAVITY = 0.5f;
    public float MaxFallSpeed = 5f;
    private TileMap _tiles;

   
    

    public PhysicsWorld(TileMap tiles)
    {
        this._tiles = tiles;
    }
    public void Update(GameTime gameTime)
    {
        
        

    }

    public void ObjectCollision(PhysicsBody body, PhysicsBody other)
    {
       
        Rectangle bodyBounds = body.Bounds;
        Rectangle otherBounds = other.Bounds;
        if (!bodyBounds.Intersects(otherBounds)) return;
        Rectangle overlap = Rectangle.Intersect(bodyBounds,otherBounds);

        if(overlap.Width < overlap.Height)
        {
            if(bodyBounds.Center.X < otherBounds.Center.X)
            {
                body.Position.X += -overlap.Width; 
                
            }
            else
            {
                body.Position.X += overlap.Width;
            }
            body.Velocity.X = 0;

            
        }
        else
        {
            if(bodyBounds.Center.Y < otherBounds.Center.Y)
            {
                body.Position.Y -= overlap.Height;
                if (body.Velocity.Y > 0) body.Velocity.Y = 0;
                body.IsOnGround = true;

            }
            else
            {
                body.Position.Y += overlap.Height;
                if (body.Velocity.Y < 0) body.Velocity.Y = 0;
            }
        }
    }
    

    public CollisionType TileCollision(PhysicsBody body)
    {
        //store the type of collision

        var collisionType = new CollisionType();
        if(body.IsGravity)
        {
            //if onground remove jitter
            if(IsGrounded(body) && body.Velocity.Y >= 0f)
            {
                body.Velocity.Y = 0f;
            }
            else
            {
                body.Velocity.Y = MathF.Min(body.Velocity.Y + GRAVITY, MaxFallSpeed);
            }
        }
        //check X axis
        body.Position.X += body.Velocity.X;
        List<Tile> hitTiles = GetIntersectingTiles(body.Bounds,_tiles);

        foreach(var tile in hitTiles)
        {
            if(tile.tileID == 2)
            {
                collisionType.Trap = true;
            }
            else
            { 
                if(body.Velocity.X > 0)
                {
                    body.Position.X = tile.rect.Left - body.Width / 2f;
                    collisionType.Right = true;
                }
                else if (body.Velocity.X < 0)
                {
                    body.Position.X = tile.rect.Right + body.Width / 2f;
                    collisionType.Left = true;
                }
            }
        }

       // if (collisionType.Left || collisionType.Right) body.Velocity.X = 0;



        
        //check y axis
        body.Position.Y += body.Velocity.Y;

        hitTiles = GetIntersectingTiles(body.Bounds,_tiles);

        foreach(var tile in hitTiles)
        {
            if(tile.tileID == 2)
            {
                //Console.WriteLine("hit spike");
                collisionType.Trap = true;
                
            }
            //wall detection
            else
                if (body.Velocity.Y > 0 )
                {
                    body.Position.Y = tile.rect.Top - body.Height / 2f;
                    collisionType.Bottom = true;
                }
                else if (body.Velocity.Y < 0 )
                {
                    body.Position.Y = tile.rect.Bottom + body.Height / 2f;
                    collisionType.Top = true;
                }
        }
        if (collisionType.Bottom || collisionType.Top) body.Velocity.Y = 0;
        
        body.IsOnGround = IsGrounded(body);
  
        return collisionType;
    }

    public bool IsGrounded(PhysicsBody body)
    {
        var bottom = body.Bounds;
        bottom.Y += 1;
        foreach (var tile in GetIntersectingTiles(bottom,_tiles))
        {
            if(tile.tileID != 2)
            {
                return true;
            }
        }
        return false;
    }


    public List<Tile> GetIntersectingTiles(Rectangle bounds,TileMap collisionTileMap)
    {
        List<Tile> hit_tiles = new List<Tile>();

        int tile_width = (int)  collisionTileMap.tileWidth;
        int tile_height = (int) collisionTileMap.tileHeight;

        int rows = collisionTileMap.tiles.Length / collisionTileMap.columns;
        
        //check only the bottom tiles
        int minX = Math.Max(bounds.Left / tile_width, 0);
        int maxX = Math.Min((bounds.Right - 1) / tile_width, collisionTileMap.columns - 1);
        int minY = Math.Max(bounds.Top / tile_height, 0);
        int maxY = Math.Min((bounds.Bottom - 1) / tile_height, rows - 1);

        for (int y = minY; y <= maxY; y++)
        for (int x = minX; x <= maxX; x++)
        {
            int id = collisionTileMap.tiles[y * collisionTileMap.columns + x];
            if (id <= 0) continue;

            var pos = new Vector2(x * tile_width, y * tile_height);
            var rect = new Rectangle(x * tile_width, y * tile_height, tile_width, tile_height);
            hit_tiles.Add(new Tile(id, collisionTileMap.tileWidth, collisionTileMap.tileHeight, rect, pos));
        }

        return hit_tiles;
    }


   

   
}