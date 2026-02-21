using System;

namespace Pacman.Models.Core;

/// <summary>
/// Global static settings for the game application.
/// Provides centralized access to configuration states like audio and gameplay constants.
/// </summary>
public static class GameSettings
{
    private static bool _isMuted = false;

    /// <summary>
    /// Event triggered whenever the global audio mute state is toggled.
    /// Broadcasts the new boolean state to all subscribers.
    /// </summary>
    public static event Action<bool>? OnMuteStateChanged;

    /// <summary>
    /// Gets a value indicating whether the game audio is muted.
    /// </summary>
    public static bool IsMuted
    {
        get => _isMuted;
        private set => _isMuted = value;
    }

    /// <summary>
    /// Toggles the audio is muted value and fires the state change event.
    /// </summary>
    public static void ToggleMuted()
    {
        IsMuted = !IsMuted;
        OnMuteStateChanged?.Invoke(IsMuted);
    }
}