namespace OniGirl;
using System;

public struct CollisionType
{
    public bool Top;
    public bool Bottom; 
    public bool Left; 
    public bool Right;

    public bool Trap;

    public CollisionType()
    {
        Top = false;
        Bottom = false;
        Left = false;
        Right = false;
        Trap = false;
    }
}
