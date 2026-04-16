using System.Collections.Generic;

public abstract class State(Main main)
{
    protected Main _main = main;

    public abstract void Enter();
    public abstract void Exit();

    private Dictionary<Main.States, string> _stateNames = new Dictionary<Main.States, string>()
    {
        { Main.States.Info, "Info" },
        { Main.States.Explore, "Explore" },
        { Main.States.SelfExplore, "SelfExplore" }
    };

    protected void EnterUpdateGUI(Main.States state)
    {
        if (_main.StateLabel is not null)
            _main.StateLabel.Text = _stateNames[state];

        if (_main.InfoButton is not null)
        {
            if (state == Main.States.Info)
                _main.InfoButton.Disabled = true;
            else
                _main.InfoButton.Disabled = false;
                _main.InfoButton.Pressed += OnInfoButtonPressed;
        }

        if (_main.ExploreButton is not null)
        {
            if (state == Main.States.Explore)
                _main.ExploreButton.Disabled = true;
            else
                _main.ExploreButton.Disabled = false;
                _main.ExploreButton.Pressed += OnExploreButtonPressed;
        }

        if (_main.SelfExploreButton is not null)
        {
            if (state == Main.States.SelfExplore)
                _main.SelfExploreButton.Disabled = true;
            else
                _main.SelfExploreButton.Disabled = false;
                _main.SelfExploreButton.Pressed += OnSelfExploreButtonPressed;
        }
    }

    protected void ExitUpdateGUI(Main.States state)
    {
        if (_main.InfoButton is not null)
            _main.InfoButton.Pressed -= OnInfoButtonPressed;

        if (_main.ExploreButton is not null)
            _main.ExploreButton.Pressed -= OnExploreButtonPressed;

        if (_main.SelfExploreButton is not null)
            _main.SelfExploreButton.Pressed -= OnSelfExploreButtonPressed;
    }

    private void OnInfoButtonPressed()
	{
        _main.ChangeState(Main.States.Info);
	}

    private void OnExploreButtonPressed()
	{
        _main.ChangeState(Main.States.Explore);
	}

    private void OnSelfExploreButtonPressed()
    {
        _main.ChangeState(Main.States.SelfExplore);
    }
}