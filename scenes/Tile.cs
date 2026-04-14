using Godot;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.Marshalling;

public partial class Tile : Area2D
{
	private Vector2I _coordinates;
	private TileInfo? _tileInfo;
	public bool IsExplored = false;

	private Sprite2D? _base;
	private Sprite2D? _icon;
	private Label? _coordinatesLabel;
	private Label? _tileNumberLabel;
	private Sprite2D[] _walls = new Sprite2D[6];
	private Sprite2D? _highlight;

	public override void _Ready()
	{
		_base = GetNode<Sprite2D>("Base");
		_icon = GetNode<Sprite2D>("Icon");
		_coordinatesLabel = GetNode<Label>("Coordinates");
		_tileNumberLabel = GetNode<Label>("Number");
		_highlight = GetNode<Sprite2D>("Highlight");
		
		for (var i = 1; i <= 6; i++)
		{
			var wall = GetNode<Sprite2D>($"Wall{i}");
			_walls[i - 1] = wall;
		}

		MouseEntered += OnMouseEntered;
		MouseExited  += OnMouseExited;
	}
	
	private void OnMouseEntered()
	{
		if (_highlight is null) return;
		_highlight.Visible = true;
	}
	private void OnMouseExited()
	{
		if (_highlight is null) return;
		_highlight.Visible = false;
	}

	public void Initialize(Vector2I coords, TileInfo info)
	{
		SetCoordinates(coords);
		SetTileInfo(info);
		SetVisibility(true);
		IsExplored = true;
	}

	public void InitializeEmpty(Vector2I coords)
	{
		SetCoordinates(coords);
		SetVisibility(false);
	}

	private void SetVisibility(bool visibility)
	{
		if (_base is null) return;
		_base.Visible = visibility;
		
		if (_icon is null) return;
		_icon.Visible = visibility;

		if (visibility)
		{
			if (_tileInfo is null) return;
			SetWalls(_tileInfo.Walls);
		}
		else
		{
			for (var i = 0; i < _walls.Length; i++)
			{
				if (_walls[i] is null) continue;
				_walls[i].Visible = false;
			}
		}

		
	}

	public void CreatePortal()
	{
		SetCoordinates(new Vector2I(0, 0));
		SetTileInfo(new TileInfo(null, null, "000000"));
		IsExplored = true;

		if (_base is null) return;

		_base.Texture = GD.Load<Texture2D>("res://assets/tiles/Portal.png");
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
