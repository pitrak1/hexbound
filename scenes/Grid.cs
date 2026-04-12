using Godot;
using System;
using System.Collections.Generic;

public partial class Grid : Node
{
	private PackedScene _tileScene = GD.Load<PackedScene>("res://scenes/Tile.tscn");
	private Dictionary<Vector2I, Tile> _tiles = new Dictionary<Vector2I, Tile>();

	public override void _Ready()
	{
		// GenerateGrid();
	}

	private void GenerateGrid()
	{
		Random rng = new Random();

		AddTile(rng, new Vector2I(0, 0), true);
		AddTile(rng, new Vector2I(1, 0));
		AddTile(rng, new Vector2I(0, 1));
		AddTile(rng, new Vector2I(-1, -1));
		AddTile(rng, new Vector2I(-1, 0));
		AddTile(rng, new Vector2I(0, -1));
		AddTile(rng, new Vector2I(1, -1));
	}

	private void AddTile(Random rng, Vector2I coords, bool isPortal = false)
	{
		
		if (_tiles.ContainsKey(coords))
			return;

		var tile = _tileScene.Instantiate<Tile>();
		AddChild(tile);
		tile.Initialize(coords, rng, isPortal);		
		_tiles[coords] = tile;
		tile.Position = GetPositionFromCoordinates(coords);
	}

	private Vector2 GetPositionFromCoordinates(Vector2I coords)
	{
		// Flat-top hex: width=700, height=606, odd columns shifted down by height/2
		float x = coords.X * (700f * 0.75f);
		float y = coords.Y * 606f + (Math.Abs(coords.X) % 2 != 0 ? 303f : 0f);
		return new Vector2(x, y);
	}
}
