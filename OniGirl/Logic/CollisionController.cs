using System;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary;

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

}