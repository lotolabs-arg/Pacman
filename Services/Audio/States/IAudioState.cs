using Pacman.Services.Audio.Commands;

namespace Pacman.Services.Audio.States;

/// <summary>
/// Defines the contract for a discrete audio context state.
/// Each state encapsulates the specific audio logic appropriate for a given gameplay phase,
/// delegating playback decisions to the concrete <see cref="IAudioCommand"/> implementations.
/// </summary>
public interface IAudioState
{
    /// <summary>
    /// Invoked when the audio system transitions into this state.
    /// Implementations should initiate any looping or ambient audio required for this context.
    /// </summary>
    /// <param name="context">The owning <see cref="AudioContext"/> that manages the active state.</param>
    void OnEnter(AudioContext context);

    /// <summary>
    /// Invoked when the audio system transitions away from this state.
    /// Implementations should clean up any looping audio or pending resources.
    /// </summary>
    /// <param name="context">The owning <see cref="AudioContext"/> that manages the active state.</param>
    void OnExit(AudioContext context);

    /// <summary>
    /// Handles a discrete audio playback request within the rules of this specific state.
    /// Implementations decide whether to enqueue, suppress, or modify the request.
    /// </summary>
    /// <param name="context">The owning <see cref="AudioContext"/> used to dispatch commands.</param>
    /// <param name="command">The <see cref="IAudioCommand"/> representing the audio operation.</param>
    /// <param name="fileName">The filename of the audio asset to resolve and play.</param>
    void HandlePlayRequest(AudioContext context, IAudioCommand command, string fileName);
}
