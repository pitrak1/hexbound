public abstract class State(Main main)
{
    protected Main _main = main;

    public abstract void Enter();
    public virtual void Exit() {}
}