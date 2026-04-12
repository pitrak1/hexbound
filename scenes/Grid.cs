using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class Grid : Node
{
	private PackedScene _tileScene = GD.Load<PackedScene>("res://scenes/Tile.tscn");
	private Dictionary<Vector2I, Tile> _tiles = new Dictionary<Vector2I, Tile>();

	public void GenerateGrid(TileDeck deck)
	{
		AddTile(deck, new Vector2I(0, 0), true);

		AddAndValidateTiles(deck, new List<Vector2I> {
			new Vector2I(0, 1),
			new Vector2I(1, 0),
			new Vector2I(1, -1),
			new Vector2I(0, -1),
			new Vector2I(-1, -1),
			new Vector2I(-1, 0),
		});
	}

	private void AddAndValidateTiles(TileDeck deck, List<Vector2I> coords)
	{
		foreach (var coord in coords)
		{
			AddTile(deck, coord);
			var isValid = IsTileValid(coord);
			while (!isValid)
			{
				_tiles[coord].RotateCW();
				isValid = IsTileValid(coord);
			}
		}
	}

	private static readonly Vector2I[] EvenColNeighbors = {
		new Vector2I(0, 1),  // N
		new Vector2I(1, 0),  // NE
		new Vector2I(1, -1),  // SE
		new Vector2I(0, -1),  // S
		new Vector2I(-1, -1),  // SW
		new Vector2I(-1, 0),  // NW
	};

	private static readonly Vector2I[] OddColNeighbors = {
		new Vector2I(0, 1),  // N
		new Vector2I(1, 1),  // NE
		new Vector2I(1, 0),  // SE
		new Vector2I(0, -1),  // S
		new Vector2I(-1, 0),  // SW
		new Vector2I(-1, 1),  // NW
	};

	private bool IsTileValid(Vector2I coord)
	{
		var neighborOffsets = coord.X % 2 == 0 ? EvenColNeighbors : OddColNeighbors;
		var neighborCoordsByDirection = neighborOffsets.Select((offset, index) => (coord + offset, index)).ToDictionary(x => x.Item2 + 1, x => x.Item1);
		return neighborCoordsByDirection.Any(kvp =>
		{
			var direction = kvp.Key;
			var reverse = ((kvp.Key - 1) % 6) + 1;
			var neighborCoords = kvp.Value;
			if (!_tiles.ContainsKey(neighborCoords)) return false;
			var tileWallBlocking = _tiles[coord].HasWallInDirection(direction);
			var neighborWallBlocking = _tiles[neighborCoords].HasWallInDirection(reverse);
			return !tileWallBlocking && !neighborWallBlocking;
		});
	}

	private void AddTile(TileDeck deck, Vector2I coords, bool isPortal = false)
	{
		if (_tiles.ContainsKey(coords))
			return;

		Tile tile = _tileScene.Instantiate<Tile>();
		AddChild(tile);
		if (isPortal)
		{
			tile.CreatePortal();
		} else
		{
			var tileInfo = deck.DrawTile();
			if (tileInfo == null)
				return;

			tile.Initialize(coords, tileInfo);
		}

		_tiles[coords] = tile;
		tile.Position = GetPositionFromCoordinates(coords);
	}

	private Vector2 GetPositionFromCoordinates(Vector2I coords)
	{
		// Flat-top hex: width=700, height=606, odd columns shifted down by height/2
		float x = coords.X * (700f * 0.75f);
		float y = -(coords.Y * 606f + (Math.Abs(coords.X) % 2 != 0 ? 303f : 0f));
		return new Vector2(x, y);
	}
}
