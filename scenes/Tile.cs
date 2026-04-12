using Godot;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.Marshalling;

public partial class Tile : Sprite2D
{
	private Vector2I _coordinates;
	private TileInfo? _tileInfo;

	private Sprite2D? _icon;
	private Label? _coordinatesLabel;
	private Label? _tileNumberLabel;
	private Sprite2D[] _walls = new Sprite2D[6];

	public override void _Ready()
	{
		_icon = GetNode<Sprite2D>("Icon");
		_coordinatesLabel = GetNode<Label>("Coordinates");
		_tileNumberLabel = GetNode<Label>("Number");
		
		for (var i = 1; i <= 6; i++)
		{
			var wall = GetNode<Sprite2D>($"Wall{i}");
			_walls[i - 1] = wall;
		}
	}

	public void Initialize(Vector2I coords, TileInfo info)
	{
		SetCoordinates(coords);
		SetTileInfo(info);
	}

	public void CreatePortal()
	{
		SetCoordinates(new Vector2I(0, 0));
		SetTileInfo(new TileInfo(null, null, "000000"));

		Texture = GD.Load<Texture2D>("res://assets/tiles/Portal.png");
	}

	private void SetCoordinates(Vector2I coords)
	{
		if (_coordinatesLabel == null)
			return;

		_coordinates = coords;
		_coordinatesLabel.Text = $"{coords.X}, {coords.Y}";
	}

	private void SetTileInfo(TileInfo info)
	{
		_tileInfo = info;
		SetTileNumber(info.Number);
		SetIcon(info.Icon);
		SetWalls(info.Walls);
	}

	private void SetTileNumber(int? number)
	{
		if (_tileNumberLabel == null)
			return;

		_tileNumberLabel.Text = number?.ToString() ?? "";
	}

	private void SetIcon(string? icon)
	{
		if (_icon == null)
			return;

		if (icon is not null)
		{
			_icon.Texture = GD.Load<Texture2D>($"res://assets/tiles/{icon}.png");
			_icon.Visible = true;
		}
		else
		{
			_icon.Visible = false;
		}
	}

	private void SetWalls(string walls)
	{
		for (int i = 0; i < 6; i++)
		{
			if (_walls[i] is null)
				continue;
			_walls[i].Visible = walls[i] == '1';
		}
	}

	public bool HasWallInDirection(int direction)
	{
		if (_tileInfo is null)
			return false;

		return _tileInfo.Walls[direction - 1] == '1';
	}

	public void RotateCW()
	{
		if (_tileInfo is null) return;

		var newWalls = _tileInfo.Walls[^1] + _tileInfo.Walls[..^1];
		_tileInfo.Walls = newWalls;
		SetWalls(newWalls);
	}
}
