using Pacman.Services.Audio.Commands;
using Pacman.ViewModels;

namespace Pacman.Services.Audio.States;

/// <summary>
/// Audio state active during core gameplay.
/// Permits all in-game SFX. The game start jingle is NOT played automatically on
/// <see cref="OnEnter"/> to allow the caller to control exactly when it fires
/// (e.g., only on a fresh game start, not on respawn after death).
/// </summary>
public class PlayingAudioState : IAudioState
{
    /// <summary>
    /// No automatic audio on entry. The caller is responsible for playing the start jingle
    /// when appropriate (see <see cref="GameViewModel"/>).
    /// </summary>
    /// <param name="context">The owning <see cref="AudioContext"/>.</param>
    public void OnEnter(AudioContext context) { }

    /// <summary>
    /// No cleanup required when leaving the playing state.
    /// </summary>
    /// <param name="context">The owning <see cref="AudioContext"/>.</param>
    public void OnExit(AudioContext context) { }

    /// <summary>
    /// Forwards all SFX requests unmodified during active gameplay.
    /// </summary>
    /// <param name="context">The owning <see cref="AudioContext"/> used to dispatch commands.</param>
    /// <param name="command">The audio command to execute.</param>
    /// <param name="fileName">The filename to resolve and enqueue.</param>
    public void HandlePlayRequest(AudioContext context, IAudioCommand command, string fileName)
    {
        context.EnqueueCommand(command, fileName);
    }
}
