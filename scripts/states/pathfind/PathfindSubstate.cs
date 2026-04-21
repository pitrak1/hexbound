using System.Collections.Generic;

public abstract class PathfindSubstate(PathfindState stateInstance)
{
    // protected SelfExploreState _stateInstance = stateInstance;

    // private Dictionary<SelfExploreState.States, string> _stateNames = new Dictionary<SelfExploreState.States, string>()
    // {
    //     { SelfExploreState.States.SpaceSelection, "SpaceSelection" },
    //     { SelfExploreState.States.Placement, "Placement" },
    // };

    public abstract void Enter();
    public abstract void Exit();
    // protected void EnterUpdateGUI(SelfExploreState.States state)
    // {
    //     if (_stateInstance.MainInstance.SubstateLabel is not null)
    //         _stateInstance.MainInstance.SubstateLabel.Text = _stateNames[state];

    //     if (_stateInstance.MainInstance.HUDButtons.TryGetValue("RotateCWButton", out var rotateCWButton))
    //     {
    //         rotateCWButton.Visible = state == SelfExploreState.States.Placement;
    //     }

    //     if (_stateInstance.MainInstance.HUDButtons.TryGetValue("RotateCCWButton", out var rotateCCWButton))
    //     {
    //         rotateCCWButton.Visible = state == SelfExploreState.States.Placement;
    //     }

    //     if (_stateInstance.MainInstance.HUDButtons.TryGetValue("ConfirmButton", out var confirmButton))
    //     {
    //         confirmButton.Visible = state == SelfExploreState.States.Placement;
    //     }
    // }

    // protected void ExitUpdateGUI(SelfExploreState.States state)
    // {
    //     if (_stateInstance.MainInstance.HUDButtons.TryGetValue("RotateCWButton", out var rotateCWButton))
    //     {
    //         rotateCWButton.Visible = false;
    //     }
        
    //     if (_stateInstance.MainInstance.HUDButtons.TryGetValue("RotateCCWButton", out var rotateCCWButton))
    //     {
    //         rotateCCWButton.Visible = false;
    //     }

    //     if (_stateInstance.MainInstance.HUDButtons.TryGetValue("ConfirmButton", out var confirmButton))
    //     {
    //         confirmButton.Visible = false;
    //     }
    // }
}