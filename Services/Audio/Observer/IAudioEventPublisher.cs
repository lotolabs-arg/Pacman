namespace Pacman.Services.Audio.Observer;

/// <summary>
/// Defines the contract for a game event publisher that maintains a list of audio observers.
/// Provides registration, de-registration, and notification capabilities.
/// </summary>
public interface IAudioEventPublisher
{
    /// <summary>
    /// Registers an observer to receive future game event notifications.
    /// </summary>
    /// <param name="observer">The <see cref="IAudioEventObserver"/> to subscribe.</param>
    void Subscribe(IAudioEventObserver observer);

    /// <summary>
    /// Removes a previously registered observer from the notification list.
    /// </summary>
    /// <param name="observer">The <see cref="IAudioEventObserver"/> to unsubscribe.</param>
    void Unsubscribe(IAudioEventObserver observer);

    /// <summary>
    /// Broadcasts a game event to all currently registered observers.
    /// </summary>
    /// <param name="gameEvent">The normalized event identifier to broadcast.</param>
    /// <param name="context">The active <see cref="AudioContext"/> passed to each observer.</param>
    void Notify(string gameEvent, AudioContext context);
}
