using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class Grid : Node
{
	private PackedScene _tileScene = GD.Load<PackedScene>("res://scenes/Tile.tscn");
	private Dictionary<Vector2I, Tile> _tiles = new Dictionary<Vector2I, Tile>();

	private TileDeck? _deck;

	public void Initialize(TileDeck deck)
	{
		_deck = deck;

		AddTile(new Vector2I(0, 0), true);

		AddAndValidateTiles(new List<Vector2I> {
			new Vector2I(0, 1),
			new Vector2I(1, 0),
			new Vector2I(1, -1),
			new Vector2I(0, -1),
			new Vector2I(-1, -1),
			new Vector2I(-1, 0),
		});
	}

	public void Explore(Vector2I coords)
	{
		if (!_tiles.ContainsKey(coords) || _tiles[coords].IsExplored) return;

		var tileInfo = _deck?.DrawTile();
		if (tileInfo == null)
			return;

		_tiles[coords].Initialize(coords, tileInfo);
		ValidateTile(coords);
		AddTilesToExplore();
	}

	private void AddAndValidateTiles(List<Vector2I> coords)
	{
		foreach (var coord in coords)
		{
			AddTile(coord);
			ValidateTile(coord);
		}
		AddTilesToExplore();
	}

	private void AddTilesToExplore()
	{
		var exploredTiles = _tiles.Where(kvp => kvp.Value.IsExplored).ToList();

		foreach (var kvp in exploredTiles)
		{
			var position = kvp.Key;
			var neighborOffsets = position.X % 2 == 0 ? EvenColNeighbors : OddColNeighbors;
			var neighborCoordsByDirection = neighborOffsets.Select((offset, index) => (position + offset, index)).ToDictionary(x => x.Item2 + 1, x => x.Item1);

			foreach (var (direction, neighbor) in neighborCoordsByDirection) {
				if (!_tiles.ContainsKey(neighbor) && !_tiles[position].HasWallInDirection(direction))
				{
					Tile tile = _tileScene.Instantiate<Tile>();
					AddChild(tile);
					tile.InitializeEmpty(neighbor);
					tile.Position = GetPositionFromCoordinates(neighbor);
					_tiles[neighbor] = tile;
				}
			}
		}
	}

	private void ValidateTile(Vector2I coord)
	{
		var isValid = IsTileValid(coord);
		var attempts = 0;
		while (!isValid && attempts < 6)
		{
			_tiles[coord].RotateCW();
			isValid = IsTileValid(coord);
			attempts++;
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
			var reverse = ((kvp.Key - 1 + 3) % 6) + 1;
			var neighborCoords = kvp.Value;
			if (!_tiles.ContainsKey(neighborCoords) || !_tiles[neighborCoords].IsExplored) return false;
			var tileWallBlocking = _tiles[coord].HasWallInDirection(direction);
			var neighborWallBlocking = _tiles[neighborCoords].HasWallInDirection(reverse);
			return !tileWallBlocking && !neighborWallBlocking;
		});
	}

	private void AddTile(Vector2I coords, bool isPortal = false)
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
			var tileInfo = _deck?.DrawTile();
			if (tileInfo == null)
				return;

			tile.Initialize(coords, tileInfo);
		}

		tile.Position = GetPositionFromCoordinates(coords);
		_tiles[coords] = tile;
	}

	private Vector2 GetPositionFromCoordinates(Vector2I coords)
	{
		// Flat-top hex: width=700, height=606, odd columns shifted down by height/2
		float x = coords.X * (700f * 0.75f);
		float y = -(coords.Y * 606f + (Math.Abs(coords.X) % 2 != 0 ? 303f : 0f));
		return new Vector2(x, y);
	}
}
