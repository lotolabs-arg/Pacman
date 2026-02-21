using System;
using Pacman.Services.Audio;
using Pacman.Services.Audio.Commands;
using Pacman.Services.Audio.Observer;
using Pacman.Services.Audio.States;

namespace Pacman.Services;

/// <summary>
/// Public facade for the audio system. Provides a convenient API over the singleton
/// <see cref="AudioContext"/>. All instances of this class share the same underlying
/// engine, so constructing multiple <see cref="AudioService"/> instances in different
/// ViewModels is safe and carries no additional overhead.
/// </summary>
public class AudioService
{
    private static readonly GameAudioObserver _sharedObserver = new();
    private static readonly AudioContext _context = AudioContext.Instance;

    /// <summary>
    /// Gets the singleton <see cref="AudioContext"/> instance shared across the application.
    /// </summary>
    public AudioContext Context => _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="AudioService"/> class.
    /// Registers the shared <see cref="GameAudioObserver"/> on the singleton context if not already registered.
    /// </summary>
    public AudioService()
    {
        _context.Subscribe(_sharedObserver);
    }

    /// <summary>
    /// Transitions the audio context to the menu state, which starts BGM looping via
    /// <see cref="MenuAudioState.OnEnter"/>.
    /// </summary>
    public void PlayRandomMenuMusic()
    {
        _context.TransitionTo(new MenuAudioState());
    }

    /// <summary>
    /// Starts the continuous pellet-eating audio loop on its dedicated isolated player.
    /// Should be called in response to <see cref="GameContext.OnPelletStreakStarted"/>.
    /// </summary>
    public void StartPelletLoop()
    {
        _context.StartPelletLoop();
    }

    /// <summary>
    /// Stops the continuous pellet-eating audio loop.
    /// Should be called in response to <see cref="GameContext.OnPelletStreakEnded"/>.
    /// </summary>
    public void StopPelletLoop()
    {
        _context.StopPelletLoop();
    }

    /// <summary>
    /// Validates the asset's existence against the original bundle directory, then dispatches
    /// a <see cref="PlaySfxCommand"/> through the active state's filtering logic.
    /// </summary>
    /// <param name="folder">The asset sub-folder (e.g., <c>"in-game"</c>, <c>"menu"</c>).</param>
    /// <param name="fileName">The filename of the audio asset (e.g., <c>"eat-ghost.wav"</c>).</param>
    public void PlaySfx(string folder, string fileName)
    {
        if (!_context.AssetCache.OriginalExists(folder, fileName))
        {
            Console.WriteLine($"[AudioService Warning]: Asset not found: {folder}/{fileName}");
            return;
        }

        _context.Dispatch(new PlaySfxCommand(), fileName);
    }

    /// <summary>
    /// Halts all active and queued audio — SFX queue, BGM, and pellet loop.
    /// </summary>
    public void StopAll()
    {
        _context.StopAll();
    }
}