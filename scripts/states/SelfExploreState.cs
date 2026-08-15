using Godot;
using System;
using System.Collections.Generic;

public class SelfExploreState(Main main) : MainSubstate(main)
{
    public enum States
    {
        SpaceSelection,
		Placement,
    }

    private SelfExploreSubstate? _currentStateInstance;

     private Dictionary<States, Func<SelfExploreState, SelfExploreSubstate>> _stateMap = new Dictionary<States, Func<SelfExploreState, SelfExploreSubstate>>()
     {
        { States.SpaceSelection, (_selfExploreState) => new SpaceSelectionState(_selfExploreState) },
        { States.Placement, (_selfExploreState) => new PlacementState(_selfExploreState) }
     };

     public Tile? SelectedTile { get; set; }

    public void ChangeState(States newState)
    {
        _currentStateInstance?.Exit();
        _currentStateInstance = _stateMap[newState](this);
        _currentStateInstance.Enter();
    }

    public override void Enter()
    {
        EnterUpdateGUI(Main.States.SelfExplore);
        ChangeState(States.SpaceSelection);
    }

    public override void Exit()
    {
        ExitUpdateGUI(Main.States.SelfExplore);
    }
}