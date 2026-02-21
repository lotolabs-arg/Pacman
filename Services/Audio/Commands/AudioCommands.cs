namespace Pacman.Services.Audio.Commands;

/// <summary>
/// Concrete Command that triggers a one-shot sound effect playback.
/// Blocks the calling thread until the audio library confirms playback has begun,
/// consistent with the existing Producer-Consumer pipeline behavior.
/// </summary>
public class PlaySfxCommand : IAudioCommand
{
    /// <summary>
    /// Executes the play operation on the provided player, targeting the resolved asset path.
    /// </summary>
    /// <param name="player">The NetCoreAudio player instance assigned to this worker thread.</param>
    /// <param name="resolvedPath">The absolute, thread-isolated path to the sound file.</param>
    public void Execute(NetCoreAudio.Player player, string resolvedPath)
    {
        player.Play(resolvedPath).Wait();
    }
}