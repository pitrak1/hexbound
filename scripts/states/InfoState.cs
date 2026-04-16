using Godot;

public class InfoState(Main main) : State(main)
{
    public override void Enter()
    {
        EnterUpdateGUI(Main.States.Info);
    } 

    public override void Exit()
    {   
        ExitUpdateGUI(Main.States.Info);
    }
}