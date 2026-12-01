public class TiledLayer
{
    public string Name;
    public int Width;
    public int Height;
    public int[] Gids; // one-dimensional array, index = y * Width + x

    public TiledLayer(string name, int width, int height, int[] gids)
    {
        this.Name = name;
        this.Width = width;
        this.Height = height;
        this.Gids = gids;
    }
}