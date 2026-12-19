using System;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Xna.Framework;

namespace MonoGameLibrary;

public readonly struct Circle : IEquatable<Circle> 
{
    public readonly int X;

    public readonly int Y;

    public readonly int Radius;

    private static readonly Circle s_empty = new Circle();

    public readonly Point Location => new Point(X, Y);

    public static Circle Empty => s_empty;

    public readonly bool IsEmpty => X == 0 && Y == 0 && Radius == 0;


    public readonly int Bottom => Y + Radius;

    public readonly int Top => Y - Radius;

    public readonly int Left => X - Radius;

    public readonly int Right => X + Radius;


    public Circle(int x,int y, int radius)
    {
        this.X = x;
        this.Y = y;
        this.Radius = radius;


    }

    public Circle(Point location, int radius)
    {
        X = location.X;
        Y = location.Y;
        this.Radius = radius;


    }

    public bool Intersects(Circle other)
    {
        Vector2 position = new Vector2(this.X,this.Y);
        Vector2 otherPosition = new Vector2(other.X,other.Y);

        float distanceSqaured = Vector2.DistanceSquared(position,otherPosition);

        int radiiSquared = (this.Radius + other.Radius) * (this.Radius + other.Radius);

       return distanceSqaured < radiiSquared;

    }

    public bool ContainsPoint(Point point, Circle obj)
    {
        var vector2 = new Vector2(point.X - obj.X, point.Y - obj.Y);
        return vector2.Length() <= obj.Radius;
    }
    public bool Intersects(Rectangle rect)
    {
        // Closest point on the rectangle to the circle's center
        int closestX = Math.Clamp(X, rect.Left, rect.Right);
        int closestY = Math.Clamp(Y, rect.Top, rect.Bottom);

        // Distance squared from center to that point
        int dx = X - closestX;
        int dy = Y - closestY;
        int distanceSquared = dx * dx + dy * dy;

        return distanceSquared <= Radius * Radius;
    }

    public override readonly bool Equals(object obj) => obj is Circle other && Equals(other);

    public readonly bool Equals(Circle other)
    {
        if(this.X == other.X &&
           this.Y == other.Y &&
           this.Radius == other.Radius)
        {
            return true;
        }
        return false;
    }

    public override readonly int GetHashCode() 
    {
        return HashCode.Combine(X, Y, Radius);
    }

    public static bool operator ==(Circle lhs, Circle rhs) => lhs.Equals(rhs);
    public static bool operator !=(Circle lhs, Circle rhs) => !lhs.Equals(rhs);


}