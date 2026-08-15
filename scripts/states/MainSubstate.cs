using System;
using System.Collections.Generic;

public abstract class MainSubstate(Main main)
{
    public Main MainInstance { get; private set; } = main;

    public abstract void Enter();
    public abstract void Exit();

    private Dictionary<Main.States, string> _stateNames = new Dictionary<Main.States, string>()
    {
        { Main.States.Info, "Info" },
        { Main.States.Explore, "Explore" },
        { Main.States.SelfExplore, "SelfExplore" },
        { Main.States.Pathfind, "Pathfind" },
    };

    protected void UpdateStateLabel(Main.States state)
    {
        if (MainInstance.StateLabel is not null)
            MainInstance.StateLabel.Text = _stateNames[state];
    }

    protected void ConnectButton(string buttonName, Action handler)
    {
        if (MainInstance.HUDButtons.TryGetValue(buttonName, out var button))
        {
            button.Visible = true;
            button.Pressed += handler;
        }
    }

    protected void DisableButton(string buttonName)
    {
        if (MainInstance.HUDButtons.TryGetValue(buttonName, out var button))
        {
            button.Disabled = true;
        }
    }

    protected void EnableButton(string buttonName)
    {
        if (MainInstance.HUDButtons.TryGetValue(buttonName, out var button))
        {
            button.Disabled = false;
        }
    }

    protected void DisconnectButton(string buttonName, Action handler)
    {
        if (MainInstance.HUDButtons.TryGetValue(buttonName, out var button))
        {
            button.Visible = false;
            button.Pressed -= handler;
        }
    }

    protected void EnterUpdateGUI(Main.States state)
    {
        if (MainInstance.StateLabel is not null)
            MainInstance.StateLabel.Text = _stateNames[state];

        if (MainInstance.HUDButtons.TryGetValue("InfoButton", out var infoButton))
        {
            if (state == Main.States.Info)
                infoButton.Disabled = true;
            else
                infoButton.Disabled = false;
                infoButton.Pressed += OnInfoButtonPressed;
        }

        if (MainInstance.HUDButtons.TryGetValue("ExploreButton", out var exploreButton))
        {
            if (state == Main.States.Explore)
                exploreButton.Disabled = true;
            else
                exploreButton.Disabled = false;
                exploreButton.Pressed += OnExploreButtonPressed;
        }

        if (MainInstance.HUDButtons.TryGetValue("SelfExploreButton", out var selfExploreButton))
        {
            if (state == Main.States.SelfExplore)
                selfExploreButton.Disabled = true;
            else
                selfExploreButton.Disabled = false;
                selfExploreButton.Pressed += OnSelfExploreButtonPressed;
        }
    }

    protected void ExitUpdateGUI(Main.States state)
    {
        if (MainInstance.HUDButtons.TryGetValue("InfoButton", out var infoButton))
            infoButton.Pressed -= OnInfoButtonPressed;

        if (MainInstance.HUDButtons.TryGetValue("ExploreButton", out var exploreButton))
            exploreButton.Pressed -= OnExploreButtonPressed;

        if (MainInstance.HUDButtons.TryGetValue("SelfExploreButton", out var selfExploreButton))
            selfExploreButton.Pressed -= OnSelfExploreButtonPressed;
    }

    protected void OnInfoButtonPressed()
	{
        MainInstance.ChangeState(Main.States.Info);
	}

    protected void OnExploreButtonPressed()
	{
        MainInstance.ChangeState(Main.States.Explore);
	}

    protected void OnSelfExploreButtonPressed()
    {
        MainInstance.ChangeState(Main.States.SelfExplore);
    }
}