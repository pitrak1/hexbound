using Godot;

public class SelfExploreState(Main main) : State(main)
{
    public override void Enter()
    {
        EnterUpdateGUI(Main.States.SelfExplore);
        EventBus.Instance!.TileClicked += OnTileClicked;
    }

    public override void Exit()
    {
        ExitUpdateGUI(Main.States.SelfExplore);
        EventBus.Instance!.TileClicked -= OnTileClicked;
    }

    private void OnTileClicked(Vector2I coordinates)
	{
		if (_main.MainGrid is null) return;
		_main.MainGrid.Explore(coordinates);
	}
}