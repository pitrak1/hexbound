using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

public class TileDeck
{
    private List<TileInfo> _tiles = new List<TileInfo>();
    public TileDeck(Random rng)
    {
        var xmlString = FileAccess.GetFileAsString("res://XML/data/TileDeck.xml");
        XDocument doc = XDocument.Parse(xmlString);

        var count = int.Parse(doc!.Root!.Element("count")!.Value);

        var numbers = GetShuffledNumbersList(rng, doc, count);
        var icons = GetShuffledIconsList(rng, doc, count);
        var walls = GetShuffledWallsList(rng, doc, count);

        for (int i = 0; i < count; i++)
        {
            _tiles.Add(new TileInfo(numbers[i], icons[i], walls[i]));
        }
    }

    public TileInfo? DrawTile()
    {
        if (_tiles.Count == 0)
            return null;

        var tile = _tiles[0];
        _tiles.RemoveAt(0);
        return tile;
    }

    private List<int> GetShuffledNumbersList(Random rng, XDocument doc, int count)
    {
        var numberRange = doc!.Root!.Element("tileNumbers")!.Element("numberRange");
        var min = (int)numberRange!.Element("min")!;
        var max = (int)numberRange!.Element("max")!;

        var numbers = new List<int>();
        while (numbers.Count < count)
        {
            for (int i = min; i <= max; i++)
            {
                numbers.Add(i);
            }
        }
        ShuffleList(rng, numbers);
        return numbers;
    }

    private List<string> GetShuffledWallsList(Random rng, XDocument doc, int count)
    {
        var walls = doc!.Root!.Element("tileWalls")!.Elements("TileWall").Select(x => new {
            Count = (int)x!.Element("count")!,
            Placement = (string)x!.Element("placement")!
        }).ToList();

        var wallValues = new List<string>();
        walls.ForEach(wall => {
            for (int i = 0; i < wall.Count; i++)
            {
                wallValues.Add(wall.Placement);
            }
        });
        wallValues.AddRange(Enumerable.Repeat("000000", count - wallValues.Count));
        ShuffleList(rng, wallValues);
        return wallValues;
    }

    private List<string?> GetShuffledIconsList(Random rng, XDocument doc, int count)
    {
        var icons = doc!.Root!.Element("tileIcons")!.Elements("TileIcon").Select(x => new {
            Count = (int)x!.Element("count")!,
            Type = (string)x!.Element("type")!
        }).ToList();

        var iconValues = new List<string?>();
        icons.ForEach(icon => {
            for (int i = 0; i < icon.Count; i++)
            {
                iconValues.Add(icon.Type);
            }
        });
        iconValues.AddRange(Enumerable.Repeat<string?>(null, count - iconValues.Count));
        ShuffleList(rng, iconValues);
        return iconValues;
    }

    private void ShuffleList<T>(Random rng, List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
