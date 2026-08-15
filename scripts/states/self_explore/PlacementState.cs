using Godot;

public class PlacementState(SelfExploreState stateInstance) : SelfExploreSubstate(stateInstance)
{
    public override void Enter()
    {
        EnterUpdateGUI(SelfExploreState.States.Placement);

        if (_stateInstance.MainInstance.HUDButtons.TryGetValue("RotateCWButton", out var rotateCWButton))
        {
            rotateCWButton.Visible = true;
            rotateCWButton.Pressed += OnRotateCWPressed;
        }

        if (_stateInstance.MainInstance.HUDButtons.TryGetValue("RotateCCWButton", out var rotateCCWButton))
        {
            rotateCCWButton.Visible = true;
            rotateCCWButton.Pressed += OnRotateCCWPressed;
        }

        var tile = _stateInstance.SelectedTile;
        var isValid = _stateInstance.MainInstance.MainGrid?.IsTileValid(tile?.Coordinates ?? Vector2I.Zero) ?? false;

        if (_stateInstance.MainInstance.HUDButtons.TryGetValue("ConfirmButton", out var confirmButton))
        {
            confirmButton.Visible = true;
            confirmButton.Disabled = !isValid;
            confirmButton.Pressed += OnConfirmPressed;
        }
    } 

    public override void Exit()
    {   
        ExitUpdateGUI(SelfExploreState.States.Placement);

        if (_stateInstance.MainInstance.HUDButtons.TryGetValue("RotateCWButton", out var rotateCWButton))
        {
            rotateCWButton.Visible = false;
            rotateCWButton.Pressed -= OnRotateCWPressed;
        }

        if (_stateInstance.MainInstance.HUDButtons.TryGetValue("RotateCCWButton", out var rotateCCWButton))
        {
            rotateCCWButton.Visible = false;
            rotateCCWButton.Pressed -= OnRotateCCWPressed;
        }

        if (_stateInstance.MainInstance.HUDButtons.TryGetValue("ConfirmButton", out var confirmButton))
        {
            confirmButton.Visible = false;
            confirmButton.Pressed -= OnConfirmPressed;
        }
    }

    private void OnRotateCWPressed()
    {
        var tile = _stateInstance.SelectedTile;
        tile!.RotateCW();
        var isValid = _stateInstance.MainInstance.MainGrid?.IsTileValid(tile?.Coordinates ?? Vector2I.Zero) ?? false;
        if (_stateInstance.MainInstance.HUDButtons.TryGetValue("ConfirmButton", out var confirmButton))
        {
            confirmButton.Disabled = !isValid;
        }
    }

    private void OnRotateCCWPressed()
    {
        var tile = _stateInstance.SelectedTile;
        tile!.RotateCCW();
        var isValid = _stateInstance.MainInstance.MainGrid?.IsTileValid(tile?.Coordinates ?? Vector2I.Zero) ?? false;
        if (_stateInstance.MainInstance.HUDButtons.TryGetValue("ConfirmButton", out var confirmButton))
        {
            confirmButton.Disabled = !isValid;
        }
     }
    
    private void OnConfirmPressed()
    {
        ExitUpdateGUI(SelfExploreState.States.Placement);
        _stateInstance.MainInstance.ChangeState(Main.States.Info);
    }
}