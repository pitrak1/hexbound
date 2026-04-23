using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class Grid : Node
{
	// q axis is left to right
	// r axis is top right to bottom left
	// s axis is bottom right to top left
	// q + r + s = 0

	private PackedScene Tilescene = GD.Load<PackedScene>("res://scenes/Tile.tscn");
	public Dictionary<Vector2I, Tile> Tiles = new Dictionary<Vector2I, Tile>();

	private TileDeck? _deck;

	public void Initialize(TileDeck deck)
	{
		_deck = deck;

		AddTile(new Vector2I(0, 0), true);

		AddAndValidateTiles(Directions.ToList());
	}

	public void Explore(Vector2I coords)
	{
		if (!Tiles.ContainsKey(coords) || Tiles[coords].IsExplored) return;

		var tileInfo = _deck?.DrawTile();
		if (tileInfo == null)
			return;

		Tiles[coords].Initialize(coords, tileInfo);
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
		var exploredTiles = Tiles.Where(kvp => kvp.Value.IsExplored).ToList();
		var coordinatesToAdd = new List<Vector2I>();

		foreach (var kvp in exploredTiles)
		{
			var coordinates = kvp.Key;
			for (var direction = 0; direction < 6; direction++)
			{
				var neighborCoords = coordinates + Directions[direction];
				if (!Tiles.ContainsKey(neighborCoords) &&
					!Tiles[coordinates].HasWallInDirection(direction) &&
					!coordinatesToAdd.Contains(neighborCoords))
				{
					coordinatesToAdd.Add(neighborCoords);
				}
			}
		}

		foreach (var coord in coordinatesToAdd)
		{
			Tile tile = Tilescene.Instantiate<Tile>();
			AddChild(tile);
			tile.InitializeEmpty(coord);
			tile.Position = GetPositionFromCoordinates(coord);
			Tiles[coord] = tile;
		}
	}

	private void ValidateTile(Vector2I coord)
	{
		var isValid = IsTileValid(coord);
		var attempts = 0;
		while (!isValid && attempts < 6)
		{
			Tiles[coord].RotateCW();
			isValid = IsTileValid(coord);
			attempts++;
		}
	}

	private static readonly Vector2I[] Directions = {
		new Vector2I(0, 1),  // N
		new Vector2I(1, 1),  // NE
		new Vector2I(1, 0),  // SE
		new Vector2I(0, -1),  // S
		new Vector2I(-1, -1),  // SW
		new Vector2I(-1, 0),  // NW
	};

	public bool IsTileValid(Vector2I coord)
	{
		for (var direction = 0; direction < 6; direction++)
		{
			var neighborCoords = coord + Directions[direction];
			if (IsTilePresentAndExplored(neighborCoords) && !IsWallBlockingNeighbor(coord, direction))
				return true;
		}
		return false;
	}

	private bool IsTilePresentAndExplored(Vector2I coord)
	{
		return Tiles.ContainsKey(coord) && Tiles[coord].IsExplored;
	}

	private bool IsWallBlockingNeighbor(Vector2I coord, int direction)
	{
		var neighborCoords = coord + Directions[direction];

		if (!IsTilePresentAndExplored(neighborCoords)) return false;

		var tileWallBlocking = Tiles[coord].HasWallInDirection(direction);
		var neighborWallBlocking = Tiles[neighborCoords].HasWallInDirection(GetOppositeDirection(direction));
		return tileWallBlocking || neighborWallBlocking;
	}

	private int GetOppositeDirection(int direction)
	{
		return (direction + 3) % 6;
	}

	private void AddTile(Vector2I coords, bool isPortal = false)
	{
		if (Tiles.ContainsKey(coords))
			return;

		Tile tile = Tilescene.Instantiate<Tile>();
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
		Tiles[coords] = tile;
	}

	private Vector2 GetPositionFromCoordinates(Vector2I coords)
	{
		// flat top hexes, 700x606
		var q = coords.X;
		var r = coords.Y;
		// Horizontal distance beween adjacent hex centers
		var horizontalDistance = 525;
		// Vertical distance between adjacent hex centers
		var verticalDistance = 303;

		var x = q * horizontalDistance;
		var y = (q + -r * 2) * verticalDistance;
		return new Vector2(x, y);
	}
}
