using Godot;

public class ExploreState(Main main) : State(main)
{
    public override void Enter()
    {
        EnterUpdateGUI(Main.States.Explore);
        EventBus.Instance!.TileClicked += OnTileClicked;
    }

    public override void Exit()
    {
        ExitUpdateGUI(Main.States.Explore);
        EventBus.Instance!.TileClicked -= OnTileClicked;
    }

    private void OnTileClicked(Vector2I coordinates)
	{
		if (_main.MainGrid is null) return;
		_main.MainGrid.Explore(coordinates);
	}
}