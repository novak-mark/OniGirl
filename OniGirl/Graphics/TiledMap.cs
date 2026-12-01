using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;

public class TiledMap
{
    public int Width;
    public int Height;
    public int TileWidth;
    public int TileHeight;
    public Dictionary<string, TiledLayer> Layers = new Dictionary<string, TiledLayer>();
}