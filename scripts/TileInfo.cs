public class TileInfo
{
    public string? Icon { get; set;}
    public int? Number { get; set; }
    public string Walls { get; set; }

    public TileInfo(int? number, string? icon, string walls)
    {
        Number = number;
        Icon = icon;
        Walls = walls;
    }
}