using System.Collections.Generic;
using Microsoft.Xna.Framework;

public class TileLayer
{
   
    public int columns;
    public int rows;

    public Dictionary<Vector2, int> tileData;

    public TileLayer(int columns, int rows, Dictionary<Vector2,int> tileData)
    {
        this.columns = columns;
        this.rows = rows;
        this.tileData = tileData;
    }
}