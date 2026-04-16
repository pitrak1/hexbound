using Godot;
using System;
using System.Collections.Generic;

public partial class Main : Node
{
	public enum States
    {
        Info,
		Explore,
		SelfExplore
    }

	private State? _currentStateInstance;

	public Grid? MainGrid { get; private set; }
	public Label? StateLabel { get; private set; }
	public Button? InfoButton { get; private set; }
	public Button? ExploreButton { get; private set; }
	public Button? SelfExploreButton { get; private set; }

	private Dictionary<States, Func<Main, State>> _stateMap = new Dictionary<States, Func<Main, State>>()
	{
		{ States.Info, (_main) => new InfoState(_main) },
		{ States.Explore, (_main) => new ExploreState(_main) },
		{ States.SelfExplore, (_main) => new SelfExploreState(_main) }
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
		InfoButton = GetNode<Button>("UI/HUD/InfoButton");
		ExploreButton = GetNode<Button>("UI/HUD/ExploreButton");
		SelfExploreButton = GetNode<Button>("UI/HUD/SelfExploreButton");
		MainGrid = GetNode<Grid>("World/Grid");
		MainGrid.Initialize(tileDeck);
		ChangeState(States.Info);
	}
}
