using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
public class Camera2D
{
    public Vector2 Position;
    public float Zoom = 1.25f;
    public float Rotation = 0f;
    
    private int _viewportWidth;
    private int _viewportHeight;

    public Camera2D(int viewportWidth, int viewportHeight)
    {
        _viewportWidth = viewportWidth;
        _viewportHeight = viewportHeight;
        Position = Vector2.Zero;
    }
    public Matrix GetTransformation()
    {
        return Matrix.CreateTranslation(new Vector3(-Position.X, -Position.Y, 0)) *
               Matrix.CreateRotationZ(Rotation) *
               Matrix.CreateScale(new Vector3(Zoom, Zoom, 1)) *
               Matrix.CreateTranslation(new Vector3(_viewportWidth * 0.5f, _viewportHeight * 0.5f, 0));
    }

    public void Follow(Vector2 targetPosition)
    {
        Position = targetPosition;
    }


}