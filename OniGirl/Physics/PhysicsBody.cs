namespace OniGirl.Physics;

using System;
using Microsoft.Xna.Framework;



public class PhysicsBody
{
    public Vector2 Position;
    public Vector2 Velocity;
    public int Width, Height;

    public bool IsOnGround;
    public bool IsGravity = true;
   


    public Rectangle Bounds  => new Rectangle(
        (int)MathF.Round(Position.X - Width / 2f),
        (int)MathF.Round(Position.Y - Height / 2f),
        Width, Height);

  


    public void Update(int width, int height)
    {
        Width = width;
        Height = height;
    }
}