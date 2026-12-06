using OniGirl;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

public class Tile
{
   
    public int tileID; //is it a wall or a trap
    public float tileWidth;

    public float tileHeight;

    public Rectangle rect;

    public Vector2 position;

    public Tile(int tileID, float tileWidth, float tileHeight, Rectangle tileBounds, Vector2 position)
    {
        this.tileID = tileID;
        this.tileWidth = tileWidth;
        this.tileHeight = tileHeight;

        this.rect = tileBounds;
        this.position = position;
    }
}