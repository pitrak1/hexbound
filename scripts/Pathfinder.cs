using System.Collections.Generic;
using Godot;

public static class Pathfinder
{
    public static bool IsValidPath(Tile source, Tile destination, string pathType, Dictionary<Vector2I, Tile> tiles)
    {
        // Implement pathfinding logic here based on the pathType (e.g., "Shortest", "Safest", etc.)
        // Return true if a valid path exists, false otherwise.
        return true; // Placeholder return value
    }

    public static bool IsWithinRange(Vector2I sourceCoords, Vector2I destCoords, int range)
    {
        // Implement logic to check if the destination tile is within the specified range from the source tile.
        // This could be based on Manhattan distance, Euclidean distance, or another metric depending on your game's mechanics.
        return true; // Placeholder return value
    }
}