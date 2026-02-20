namespace Pacman.Models.Core;

/// <summary>
/// Global static settings for the game application.
/// Provides centralized access to configuration states like audio and gameplay constants.
/// </summary>
public static class GameSettings
{
    private static bool _isMuted = false;

    /// <summary>
    /// Gets a value indicating whether the game audio is muted.
    /// </summary>
    public static bool IsMuted
    {
        get => _isMuted;
        private set => _isMuted = value;
    }

    /// <summary>
    /// Toggle the audio is muted value.
    /// </summary>
    public static void ToggleMuted()
    {
        IsMuted = !IsMuted;
    }
}