using Godot;

public class SpaceSelectionState(SelfExploreState stateInstance) : SelfExploreSubstate(stateInstance)
{
    public override void Enter()
    {
        EnterUpdateGUI(SelfExploreState.States.SpaceSelection);
        EventBus.Instance!.TileClicked += OnTileClicked;
    } 

    public override void Exit()
    {   
        ExitUpdateGUI(SelfExploreState.States.SpaceSelection);
        EventBus.Instance!.TileClicked -= OnTileClicked;
    }

    private void OnTileClicked(Vector2I coordinates)
	{
		if (_stateInstance.MainInstance.MainGrid is null) return;
		_stateInstance.MainInstance.MainGrid.Explore(coordinates);
        _stateInstance.SelectedTile = _stateInstance.MainInstance.MainGrid.Tiles[coordinates];
        _stateInstance.ChangeState(SelfExploreState.States.Placement);
	}
}