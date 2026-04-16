using Godot;

public partial class EventBus : Node
{
    public static EventBus? Instance { get; private set; }

    [Signal]
    public delegate void TileClickedEventHandler(Vector2I coordinates);

    public override void _Ready()
    {
        Instance = this;
    }
}