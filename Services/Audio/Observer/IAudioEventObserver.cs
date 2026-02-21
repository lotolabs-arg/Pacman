namespace Pacman.Services.Audio.Observer;

/// <summary>
/// Defines the contract for any object that reacts to in-game audio events.
/// Implementations receive a normalized event notification and decide which 
/// sound to trigger via the <see cref="AudioContext"/>.
/// </summary>
public interface IAudioEventObserver
{
    /// <summary>
    /// Invoked by the publisher when a relevant game event occurs.
    /// </summary>
    /// <param name="gameEvent">The normalized event identifier (e.g., "PelletEaten", "GhostEaten").</param>
    /// <param name="context">The active <see cref="AudioContext"/> used to dispatch audio commands.</param>
    void OnGameEvent(string gameEvent, AudioContext context);
}