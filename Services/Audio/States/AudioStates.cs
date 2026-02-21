using Pacman.Services.Audio.Commands;

namespace Pacman.Services.Audio.States;

/// <summary>
/// Audio state active during the main menu and application intro sequence.
/// Manages continuous background music looping and full SFX availability.
/// </summary>
public class MenuAudioState : IAudioState
{
    /// <summary>
    /// Initiates random background music looping upon entering the menu context.
    /// </summary>
    /// <param name="context">The owning <see cref="AudioContext"/>.</param>
    public void OnEnter(AudioContext context)
    {
        context.StartBgmLoop();
    }

    /// <summary>
    /// Halts background music looping when leaving the menu context.
    /// </summary>
    /// <param name="context">The owning <see cref="AudioContext"/>.</param>
    public void OnExit(AudioContext context)
    {
        context.StopBgm();
    }

    /// <summary>
    /// Forwards all SFX requests unmodified during the menu state.
    /// </summary>
    /// <param name="context">The owning <see cref="AudioContext"/> used to dispatch commands.</param>
    /// <param name="command">The audio command to execute.</param>
    /// <param name="fileName">The filename to resolve and enqueue.</param>
    public void HandlePlayRequest(AudioContext context, IAudioCommand command, string fileName)
    {
        context.EnqueueCommand(command, fileName);
    }
}