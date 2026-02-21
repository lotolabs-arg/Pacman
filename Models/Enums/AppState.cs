namespace Pacman.Models.Enums;

/// <summary>
/// Defines the high-level application states used to manage UI rendering and game loop execution.
/// </summary>
public enum AppState
{
    /// <summary>
    /// The application is displaying the main menu.
    /// </summary>
    Menu,

    /// <summary>
    /// The core game loop is active.
    /// </summary>
    Playing,

    /// <summary>
    /// The game has concluded (either by winning or losing) and is displaying the results screen.
    /// </summary>
    GameOver,
    
    

    /// <summary>
    /// The application is displaying the setting screen.
    /// </summary>
    Settings
}
