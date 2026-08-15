using Godot;

public class ExploreState(Main main) : MainSubstate(main)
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
		if (MainInstance.MainGrid is null) return;
		MainInstance.MainGrid.Explore(coordinates);
	}
}