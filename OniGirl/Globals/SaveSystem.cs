namespace OniGirl;
using System.Xml.Serialization;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;

public class EntityData
{
    public string Type { get; set; }
    public Vector2 Position { get; set; }
    public int HP { get; set; }
}



public static class SaveSystem
{
    private const string FilePath = "save.xml";
    private static readonly XmlSerializer Serializer = new(typeof(List<EntityData>));

    public static void Save(List<EntityData> entities)
    {
        using var stream = File.Create(FilePath);
        Serializer.Serialize(stream, entities);
    }

    public static List<EntityData> Load()
    {
        if (!File.Exists(FilePath)) return null;
        using var stream = File.OpenRead(FilePath);
        return (List<EntityData>)Serializer.Deserialize(stream);
    }
}
