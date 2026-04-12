using Godot;
using System;
using System.Collections.Generic;

public partial class Main : Node
{
	private Grid? _grid;

	public override void _Ready()
	{
		var rng = new Random();
		var tileDeck = new TileDeck(rng);
		_grid = GetNode<Grid>("World/Grid");
		_grid.GenerateGrid(tileDeck);
	}
}
