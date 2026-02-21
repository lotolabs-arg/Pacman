using System.Threading;
using Pacman.Services.Audio.Commands;

namespace Pacman.Services.Audio.States;

/// <summary>
/// Audio state active during the player death animation sequence.
/// Suppresses all incoming SFX to prevent audio conflicts during the death sound,
/// then automatically transitions back to <see cref="PlayingAudioState"/> once the
/// death sound has been dispatched, so the next life begins with full audio.
/// </summary>
public class DeathAudioState : IAudioState
{
    /// <summary>
    /// Clears any pending audio, waits briefly for MCI to finish processing any active
    /// <c>Stop</c> commands, enqueues the death sound, then immediately transitions back
    /// to <see cref="PlayingAudioState"/> so subsequent SFX are not permanently suppressed.
    /// </summary>
    /// <param name="context">The owning <see cref="AudioContext"/>.</param>
    public void OnEnter(AudioContext context)
    {
        context.ClearQueue();

        // Brief delay prevents an 'Object reference not set' race condition in NetCoreAudio
        // that occurs when Play() is called before the preceding MCI Stop() fully completes.
        new Thread(() =>
        {
            Thread.Sleep(150);
            context.EnqueueCommand(new PlaySfxCommand(), "death-1.wav");

            // Immediately restore normal gameplay audio so the next life has full SFX.
            // This must happen AFTER the enqueue so the death sound is not swallowed by
            // PlayingAudioState, which does not suppress anything but needs to be current.
            context.TransitionTo(new PlayingAudioState());
        })
        {
            IsBackground = true,
            Name = "DeathStateWorker"
        }.Start();
    }

    /// <summary>
    /// No cleanup required; the transition back to <see cref="PlayingAudioState"/> is
    /// handled internally by <see cref="OnEnter"/> after the death sound is dispatched.
    /// </summary>
    /// <param name="context">The owning <see cref="AudioContext"/>.</param>
    public void OnExit(AudioContext context) { }

    /// <summary>
    /// Suppresses all incoming SFX requests for the brief window while this state is active.
    /// </summary>
    /// <param name="context">The owning <see cref="AudioContext"/> used to dispatch commands.</param>
    /// <param name="command">The audio command that has been suppressed.</param>
    /// <param name="fileName">The filename of the suppressed asset.</param>
    public void HandlePlayRequest(AudioContext context, IAudioCommand command, string fileName)
    {
        // Intentionally suppressed for the duration of the death animation window.
    }
}