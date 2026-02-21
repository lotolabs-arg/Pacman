using Avalonia.Input;

namespace Pacman.Services;

/// <summary>
/// Service to standardize keyboard key mapping and key state management.
/// Maps hardware keys to a unified set of input strings for the game.
/// </summary>
public static class KeyboardInputService
{
    /// <summary>
    /// Maps Avalonia Key codes to simplified game input strings.
    /// Supports both WASD and Arrow keys for movement.
    /// </summary>
    /// <param name="key">The raw hardware key pressed.</param>
    /// <returns>A standardized string representation of the key (e.g., "UP", "ESC"), or null if unmapped.</returns>
    public static string? MapKeyToInputName(Key key)
    {
        return key switch
        {
            Key.W => "W",
            Key.A => "A",
            Key.S => "S",
            Key.D => "D",
            Key.Up => "UP",
            Key.Down => "DOWN",
            Key.Left => "LEFT",
            Key.Right => "RIGHT",
            Key.Space => "SPACE",
            Key.Enter => "ENTER",
            Key.Escape => "ESC",
            Key.M => "Mute",
            _ => null
        };
    }
}