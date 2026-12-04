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
    public List<Rectangle> GetIntersectingTilesX(Rectangle bounds,TileMap collisionTileMap)
    {
        List<Rectangle> hit_tiles = new List<Rectangle>();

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
                    
                    hit_tiles.Add(tileBounds);
                }
            }



        }
        return hit_tiles;
    }

    public (CollisionType,Rectangle) CheckCollision(Rectangle obj , Vector2 velocity,TileMap collisionTileMap)
    {
        //store the type of collision

        var collisionType = new CollisionType();

        //check X axis
        obj.X += (int) velocity.X;
        List<Rectangle> hitTiles = GetIntersectingTilesX(obj,collisionTileMap);



        foreach(var tile in hitTiles)
        {

            if(velocity.X > 0)
            {
                obj.X = tile.Left - obj.Width;
                collisionType.Right = true;
            }
            else if (velocity.X < 0)
            {
                obj.X = tile.Right;
                collisionType.Left = true;
            }
        }

        //now check y axis
        obj.Y += (int) velocity.Y;

        hitTiles = GetIntersectingTilesX(obj,collisionTileMap);

        foreach(var tile in hitTiles)
        {

            if(velocity.Y > 0)
            {
                obj.Y = tile.Top;
                collisionType.Bottom = true;
            }
            else if (velocity.Y < 0)
            {
                obj.Y = tile.Bottom - obj.Width;
                collisionType.Top = true;
            }
        }


        return (collisionType,obj);
    }


    public bool AABBCol(Rectangle rect1,Rectangle rect2)
    {
        return rect1.Intersects(rect2);
    }

}