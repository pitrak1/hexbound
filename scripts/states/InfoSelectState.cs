using Godot;

public class InfoSelectState(Main main) : State(main)
{
    public override void Enter()
    {
        if (_main.StateLabel is not null)
            _main.StateLabel.Text = "InfoSelect";

        EventBus.Instance!.TileClicked += OnTileClicked;
    }

    public override void Exit()
    {
        EventBus.Instance!.TileClicked -= OnTileClicked;
    }

    private void OnTileClicked(Vector2I coordinates)
	{
		if (_main.MainGrid is null) return;
		_main.MainGrid.Explore(coordinates);
	}
}