using Microsoft.Xna.Framework;

public static class AABB
{
    public static bool Intersects(Rectangle a, Rectangle b)
        => a.Intersects(b);
}