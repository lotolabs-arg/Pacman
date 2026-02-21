namespace Pacman.Services.Audio.Observer;

/// <summary>
/// Provides strongly-typed constant identifiers for all observable game audio events.
/// Using constants prevents magic strings from propagating across the codebase.
/// </summary>
public static class AudioEvents
{
    /// <summary>A super pellet was consumed, triggering ghost frightened mode.</summary>
    public const string SuperPelletEaten = "SuperPelletEaten";

    /// <summary>A frightened ghost was consumed by the player.</summary>
    public const string GhostEaten = "GhostEaten";

    /// <summary>A fruit item was consumed for standard points.</summary>
    public const string FruitEaten = "FruitEaten";

    /// <summary>A fruit item was consumed triggering a bonus effect.</summary>
    public const string FruitEatenExtra = "FruitEatenExtra";

    /// <summary>The player lost a life.</summary>
    public const string PlayerDied = "PlayerDied";

    /// <summary>The game ended (all lives lost).</summary>
    public const string GameOver = "GameOver";
}
