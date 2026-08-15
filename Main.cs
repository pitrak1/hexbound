using Godot;
using System;
using System.Collections.Generic;

public partial class Main : Node
{
	public enum States
    {
        Info,
		Explore,
		SelfExplore,
		Pathfind
    }

	private MainSubstate? _currentStateInstance;

	public Grid? MainGrid { get; private set; }
	public Label? StateLabel { get; private set; }
	public Label? SubstateLabel { get; private set; }

	public Dictionary<string, Button> HUDButtons { get; private set; } = new Dictionary<string, Button>();

	private Dictionary<States, Func<Main, MainSubstate>> _stateMap = new Dictionary<States, Func<Main, MainSubstate>>()
	{
		{ States.Info, (_main) => new InfoState(_main) },
		{ States.Explore, (_main) => new ExploreState(_main) },
		{ States.SelfExplore, (_main) => new SelfExploreState(_main) },
		{ States.Pathfind, (_main) => new PathfindState(_main) }
	};

	public void ChangeState(States newState)
	{
		_currentStateInstance?.Exit();
		_currentStateInstance = _stateMap[newState](this);
		_currentStateInstance.Enter();
	}

	public override void _Ready()
	{
		var rng = new Random();
		var tileDeck = new TileDeck(rng);
		StateLabel = GetNode<Label>("UI/State");

		LoadHUDButton("InfoButton");
		LoadHUDButton("ExploreButton");
		LoadHUDButton("SelfExploreButton");
		LoadHUDButton("RotateCWButton");
		LoadHUDButton("RotateCCWButton");
		LoadHUDButton("ConfirmButton");
		
		MainGrid = GetNode<Grid>("World/Grid");
		MainGrid.Initialize(tileDeck);
		ChangeState(States.Info);
	}

	private void LoadHUDButton(string name)
	{
		HUDButtons[name] = GetNode<Button>($"UI/HUD/{name}");
	}
}
