using Godot;
using System;
using System.Collections.Generic;

public partial class Main : Node
{
	public override void _Ready()
	{
		var rng = new Random();
		var tileDeck = new TileDeck(rng);
	}
}
