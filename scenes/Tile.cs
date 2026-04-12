using Godot;
using System;

public partial class Tile : Sprite2D
{
	private Vector2I _coordinates;
	private Label _label;

	public override void _Ready()
	{
		_label = GetNode<Label>("Label");
	}

	public void Initialize(Vector2I coords, Random rng, bool isPortal = false)
	{
		SetCoordinates(coords);
		SetTexture(rng, isPortal);
	}

	private void SetCoordinates(Vector2I coords)
	{
		_coordinates = coords;
		_label.Text = $"{coords.X}, {coords.Y}";
	}

	private void SetTexture(Random rng, bool isPortal)
	{
		if (isPortal)
		{
			Texture = GD.Load<Texture2D>("res://assets/tiles/561Portal.png");
		}
		else
		{
			int n = rng.Next(562, 591);
			Texture = GD.Load<Texture2D>("res://assets/tiles/" + n + "Stone.png");
		}
	}	
}
