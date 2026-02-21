namespace Pacman.Services.Audio.Commands;

/// <summary>
/// Defines the contract for all executable audio operations within the Command pattern.
/// Encapsulates a single audio request as a self-contained object, enabling deferred
/// execution and decoupled invocation through the audio pipeline.
/// </summary>
public interface IAudioCommand
{
    /// <summary>
    /// Executes the encapsulated audio operation using the provided playback infrastructure.
    /// </summary>
    /// <param name="player">The NetCoreAudio player instance responsible for physical playback.</param>
    /// <param name="resolvedPath">The absolute, thread-safe file path to the audio asset.</param>
    void Execute(NetCoreAudio.Player player, string resolvedPath);
}
