using Godot;
using System;
using System.Collections.Generic;

public partial class Main : Node
{
	public enum States
    {
        InfoSelect
    }

	private State? _currentStateInstance;

	public Grid? MainGrid { get; private set; }
	public Label? StateLabel { get; private set; }

	private Dictionary<States, Func<Main, State>> _stateMap = new Dictionary<States, Func<Main, State>>()
	{
		{ States.InfoSelect, (_main) => new InfoSelectState(_main) }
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
		MainGrid = GetNode<Grid>("World/Grid");
		MainGrid.Initialize(tileDeck);
		ChangeState(States.InfoSelect);
	}
}
