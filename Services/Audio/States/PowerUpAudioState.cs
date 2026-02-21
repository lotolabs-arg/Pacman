using Pacman.Services.Audio.Commands;

namespace Pacman.Services.Audio.States;

/// <summary>
/// Audio state active when ghosts are in the frightened (Power-Up) phase.
/// Forwards all SFX requests normally — the power-up state does not suppress sounds.
/// </summary>
public class PowerUpAudioState : IAudioState
{
    /// <summary>
    /// No automatic audio on entry; the super pellet sound is dispatched by the Observer pipeline.
    /// </summary>
    /// <param name="context">The owning <see cref="AudioContext"/>.</param>
    public void OnEnter(AudioContext context) { }

    /// <summary>
    /// No specific cleanup required when the power-up phase ends.
    /// </summary>
    /// <param name="context">The owning <see cref="AudioContext"/>.</param>
    public void OnExit(AudioContext context) { }

    /// <summary>
    /// Forwards all playback requests normally.
    /// </summary>
    /// <param name="context">The owning <see cref="AudioContext"/> used to dispatch commands.</param>
    /// <param name="command">The audio command to execute.</param>
    /// <param name="fileName">The filename to resolve and enqueue.</param>
    public void HandlePlayRequest(AudioContext context, IAudioCommand command, string fileName)
    {
        context.EnqueueCommand(command, fileName);
    }
}
