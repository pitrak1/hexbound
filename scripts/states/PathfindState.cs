using Godot;
using System;
using System.Collections.Generic;

public class PathfindState(Main main) : MainSubstate(main)
{
    public enum States
    {
        PathTypeSelection,
        SourceSelection,
        DestinationSelection,
        Result,
    }

    private PathfindSubstate? _currentStateInstance;

     private Dictionary<States, Func<PathfindState, PathfindSubstate>> _stateMap = new Dictionary<States, Func<PathfindState, PathfindSubstate>>()
     {
        { States.PathTypeSelection, (_pathfindState) => new PathTypeSelectionState(_pathfindState) },
        { States.SourceSelection, (_pathfindState) => new SourceSelectionState(_pathfindState) },
        { States.DestinationSelection, (_pathfindState) => new DestinationSelectionState(_pathfindState) },
        { States.Result, (_pathfindState) => new ResultState(_pathfindState) }
     };

    public string? PathType { get; set; }
    public Tile? SourceTile { get; set; }
    public Tile? DestinationTile { get; set; }

    public bool? IsValidPath { get; set;}

    public void ChangeState(States newState)
    {
        _currentStateInstance?.Exit();
        _currentStateInstance = _stateMap[newState](this);
        _currentStateInstance.Enter();
    }

    public override void Enter()
    {
        EnterUpdateGUI(Main.States.Pathfind);
        ChangeState(States.PathTypeSelection);
    }

    public override void Exit()
    {
        ExitUpdateGUI(Main.States.Pathfind);
    }
}