using Avalonia.Input;
using System.Collections.Generic;

namespace Pacman.Services;

/// <summary>
/// Service to standardize keyboard key mapping and key state management.
/// Maps hardware keys to a unified set of input keys for the game.
/// </summary>
public static class KeyboardInputService
{
    /// <summary>
    /// Maps Avalonia Key codes to simplified game input keys.
    /// Supports both WASD and Arrow keys for movement.
    /// </summary>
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
            _ => null
        };
    }

    /// <summary>
    /// List of all trackable keyboard keys for the game.
    /// </summary>
    public static readonly string[] TrackableKeys = 
    {
        "W", "A", "S", "D",
        "UP", "DOWN", "LEFT", "RIGHT",
        "SPACE", "ENTER", "ESC"
    };
}