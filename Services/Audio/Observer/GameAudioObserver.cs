using Pacman.Services.Audio.Commands;

namespace Pacman.Services.Audio.Observer;

/// <summary>
/// Concrete Observer that translates normalized game event strings into specific audio playback commands.
/// Serves as the bridge between the game logic layer and the audio playback infrastructure.
/// <para>
/// Pellet audio is intentionally absent from this observer. Pellet sounds are managed by a
/// dedicated continuous loop in <see cref="AudioContext"/> driven by
/// <see cref="GameContext.OnPelletStreakStarted"/> and <see cref="GameContext.OnPelletStreakEnded"/>,
/// avoiding the MCI concurrency issues caused by firing one command per pellet consumed.
/// </para>
/// </summary>
public class GameAudioObserver : IAudioEventObserver
{
    /// <summary>
    /// Reacts to a game event notification by resolving the appropriate audio asset
    /// and dispatching the corresponding <see cref="IAudioCommand"/> to the audio context.
    /// </summary>
    /// <param name="gameEvent">
    /// The normalized event identifier. Supported values:
    /// <list type="bullet">
    ///   <item><description><c>SuperPelletEaten</c> — power-up activation sound.</description></item>
    ///   <item><description><c>GhostEaten</c> — ghost consumption sound.</description></item>
    ///   <item><description><c>FruitEaten</c> — standard fruit consumption sound.</description></item>
    ///   <item><description><c>FruitEatenExtra</c> — bonus fruit consumption sound.</description></item>
    ///   <item><description><c>PlayerDied</c> — transitions context to the death audio state.</description></item>
    ///   <item><description><c>GameOver</c> — final death sound on last life lost.</description></item>
    /// </list>
    /// </param>
    /// <param name="context">The active <see cref="AudioContext"/> used to dispatch the resolved command.</param>
    public void OnGameEvent(string gameEvent, AudioContext context)
    {
        switch (gameEvent)
        {
            case AudioEvents.SuperPelletEaten:
                context.Dispatch(new PlaySfxCommand(), "eat-superpellet.wav");
                break;

            case AudioEvents.GhostEaten:
                context.Dispatch(new PlaySfxCommand(), "eat-ghost.wav");
                break;

            case AudioEvents.FruitEaten:
                context.Dispatch(new PlaySfxCommand(), "eat-fruit.wav");
                break;

            case AudioEvents.FruitEatenExtra:
                context.Dispatch(new PlaySfxCommand(), "eat-fruit-extra.wav");
                break;

            case AudioEvents.PlayerDied:
                context.TransitionTo(new States.DeathAudioState());
                break;

            case AudioEvents.GameOver:
                context.Dispatch(new PlaySfxCommand(), "death-0.wav");
                break;
        }
    }
}