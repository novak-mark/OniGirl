namespace OniGirl; 
using System;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary;
using System.Collections.Generic;

public class CollisionController
{
    public CollisionController()
    {
        
    }

    public bool ScreenBounds(Rectangle screenBounds, Rectangle objectBounds)
    {
        if(objectBounds.Left < screenBounds.Left)
        {
            //Console.WriteLine("trk");
            return true;
        }
        if(objectBounds.Right > screenBounds.Right)
        {
            return true;
        }
        return false;
    }

    public bool ContainsPoint(Point point, Circle obj)
    {
        var vector2 = new Vector2(point.X - obj.X, point.Y - obj.Y);
        return vector2.Length() <= obj.Radius;
    }

    public bool DetectCollision(Rectangle playerBounds,Object obj)
    {
        if(obj is Projectile proj)
        {

            var corners = new[]
            {
            new Point(playerBounds.Top, playerBounds.Left),
            new Point(playerBounds.Top, playerBounds.Right),
            new Point(playerBounds.Bottom, playerBounds.Right),
            new Point(playerBounds.Bottom, playerBounds.Left)
           };

            foreach (var corner in corners)
            {
                if (ContainsPoint(corner,proj.projectileBounds))
                {
                    return true;
                }
            }

            if(proj.projectileBounds.Left > playerBounds.Right || proj.projectileBounds.Right < playerBounds.Left)
            {
                return false;
            }
            if(proj.projectileBounds.Top > playerBounds.Bottom || proj.projectileBounds.Bottom < playerBounds.Top)
            {
                return false;
            }
            return true;
        }

        return false;

       
    }

    public bool DetectAttackCollision(Rectangle attackBounds, Rectangle enemyBounds)
    {
       if(attackBounds.Intersects(enemyBounds))
        {
            return true;
        }
        return false;
    }


    //need to split for X axis and Y axis
    public List<Tile> GetIntersectingTiles(Rectangle bounds,TileMap collisionTileMap)
    {
        List<Tile> hit_tiles = new List<Tile>();

        for(int i=0; i < collisionTileMap.tiles.Length; i++)
        {   
            int tileIndex = collisionTileMap.tiles[i];
            
            int x = i % collisionTileMap.columns;
            int y = i / collisionTileMap.columns;

            Vector2 position = new Vector2((x * collisionTileMap.tileWidth), (y * collisionTileMap.tileHeight));

            Rectangle tileBounds  = new Rectangle((int)position.X,(int)position.Y,(int)collisionTileMap.tileWidth,(int)collisionTileMap.tileHeight);
            //tmp fix
            if(tileIndex > 0)
            {
                if(AABBCol(bounds,tileBounds))
                {
                    Tile tile = new Tile(tileIndex,collisionTileMap.tileWidth,collisionTileMap.tileHeight,tileBounds,position);
                    hit_tiles.Add(tile);
                }
            }



        }
        return hit_tiles;
    }


   

    public CollisionType CheckCollision(Player player,TileMap collisionTileMap)
    {
        //store the type of collision

        var collisionType = new CollisionType();

        Vector2 velocity = player.velocity;

        //check X axis
        player.collisionBox.X += (int) velocity.X;
        List<Tile> hitTiles = GetIntersectingTiles(player.collisionBox,collisionTileMap);



        foreach(var tile in hitTiles)
        {
            if(velocity.X > 0)
            {
                player.position.X = tile.rect.Left - (player.collisionBox.Width / 2f);
                collisionType.Right = true;
            }
            else if (velocity.X < 0)
            {
                player.position.X = tile.rect.Right + (player.collisionBox.Width / 2f);
                collisionType.Left = true;
            }
        }
        player.collisionBox.X = (int)(player.position.X - (player.width / 2f));
        player.collisionBox.Y = (int)(player.position.Y - (player.height / 2f));

        //now check y axis
        player.collisionBox.Y += (int) velocity.Y;

        hitTiles = GetIntersectingTiles(player.collisionBox,collisionTileMap);

        foreach(var tile in hitTiles)
        {
            if(tile.tileID == 2)
            {
                Console.WriteLine("hit spike");
                player.TakeDMG(1);
                break;
            }
            //wall detection
            else
                if (velocity.Y > 0)
                {
                    player.position.Y = tile.rect.Top - (player.height / 2f);
                    collisionType.Bottom = true;
                }
                else if (velocity.Y < 0)
                {
                    player.position.Y = tile.rect.Bottom + (player.height / 2f);
                    collisionType.Top = true;
                }
        }


        return collisionType;
    }


    public bool AABBCol(Rectangle rect1,Rectangle rect2)
    {
        return rect1.Intersects(rect2);
    }

}