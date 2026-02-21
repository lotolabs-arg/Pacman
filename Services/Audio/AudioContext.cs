using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using NetCoreAudio;
using Pacman.Models.Core;
using Pacman.Services.Audio.Commands;
using Pacman.Services.Audio.Observer;
using Pacman.Services.Audio.States;

namespace Pacman.Services.Audio;

/// <summary>
/// Central audio engine that combines the State, Command, and Observer patterns into a unified pipeline.
/// Acts as the Context in the State pattern, the Invoker in the Command pattern, and the Publisher
/// in the Observer pattern.
/// <para>
/// Implemented as a singleton to guarantee exactly one set of worker threads, one BGM player,
/// and one asset cache exist across the entire application lifetime.
/// </para>
/// <para>
/// Mute safety is enforced at the point of actual playback in all three audio paths (SFX workers,
/// BGM loop, pellet loop), not only at the dispatch entry point. This prevents sounds that were
/// already in-flight or mid-track from bypassing a mute that was activated after they were enqueued.
/// </para>
/// </summary>
public class AudioContext : IAudioEventPublisher
{
    private static readonly Lazy<AudioContext> _instance =
        new(() => new AudioContext(), LazyThreadSafetyMode.ExecutionAndPublication);

    /// <summary>Gets the single application-wide <see cref="AudioContext"/> instance.</summary>
    public static AudioContext Instance => _instance.Value;

    private const int MaxConcurrentSounds = 8;

    private readonly AudioAssetCache _assetCache;

    private readonly Player _bgmPlayer = new();
    private volatile bool _isLoopingBgm;

    private readonly Player _pelletLoopPlayer = new();
    private volatile bool _isLoopingPellets;
    private readonly object _pelletLock = new();

    private readonly Player[] _sfxPlayers = new Player[MaxConcurrentSounds];
    private readonly Thread[] _sfxWorkerThreads = new Thread[MaxConcurrentSounds];
    private readonly ConcurrentQueue<(IAudioCommand Command, string FileName)> _commandQueue = new();

    private readonly List<IAudioEventObserver> _observers = new();
    private IAudioState _currentState;
    private readonly bool _isRunning = true;
    private readonly Random _random = new();
    
    /// <summary>Gets the <see cref="AudioAssetCache"/> instance for path resolution and validation.</summary>
    public AudioAssetCache AssetCache => _assetCache;

    /// <summary>Gets the currently active <see cref="IAudioState"/> managing this context's behavior.</summary>
    public IAudioState CurrentState => _currentState;
    
    /// <summary>
    /// Initializes the singleton audio engine: builds the asset cache, provisions the SFX
    /// thread pool, wires loop callbacks, and subscribes to global mute state changes.
    /// </summary>
    private AudioContext()
    {
        _assetCache = new AudioAssetCache(MaxConcurrentSounds);
        _currentState = new MenuAudioState();

        for (int i = 0; i < MaxConcurrentSounds; i++)
        {
            int threadIndex = i;
            _sfxPlayers[threadIndex] = new Player();

            _sfxWorkerThreads[threadIndex] = new Thread(() => SfxWorkerLoop(threadIndex))
            {
                IsBackground = true,
                Name = $"SfxWorkerThread_{threadIndex}"
            };
            _sfxWorkerThreads[threadIndex].Start();
        }

        _bgmPlayer.PlaybackFinished += OnBgmFinished;
        _pelletLoopPlayer.PlaybackFinished += OnPelletLoopFinished;
        GameSettings.OnMuteStateChanged += HandleMuteStateChanged;
    }

    /// <summary>
    /// Transitions the audio context to a new <see cref="IAudioState"/>.
    /// Invokes <see cref="IAudioState.OnExit"/> on the outgoing state and
    /// <see cref="IAudioState.OnEnter"/> on the incoming state.
    /// </summary>
    /// <param name="newState">The new state to activate.</param>
    public void TransitionTo(IAudioState newState)
    {
        _currentState.OnExit(this);
        _currentState = newState;
        _currentState.OnEnter(this);
    }
    
    /// <summary>
    /// Routes an audio command through the active state's filtering logic.
    /// Silently discards the request if the global mute state is active.
    /// </summary>
    /// <param name="command">The <see cref="IAudioCommand"/> to execute.</param>
    /// <param name="fileName">The filename of the audio asset to resolve.</param>
    public void Dispatch(IAudioCommand command, string fileName)
    {
        if (GameSettings.IsMuted)
        {
            return;
        }
        _currentState.HandlePlayRequest(this, command, fileName);
    }

    /// <summary>
    /// Enqueues a command-filename pair directly into the producer-consumer pipeline,
    /// bypassing state filtering. Intended for use by <see cref="IAudioState"/> implementations.
    /// </summary>
    /// <param name="command">The <see cref="IAudioCommand"/> to enqueue.</param>
    /// <param name="fileName">The filename to pass to the worker thread for path resolution.</param>
    public void EnqueueCommand(IAudioCommand command, string fileName)
    {
        _commandQueue.Enqueue((command, fileName));
    }

    /// <summary>Drains the pending command queue, silencing all queued but unplayed SFX.</summary>
    public void ClearQueue()
    {
        _commandQueue.Clear();
    }

    /// <summary>
    /// Registers an <see cref="IAudioEventObserver"/> to receive future game event notifications.
    /// Duplicate registrations are silently ignored.
    /// </summary>
    /// <param name="observer">The observer to subscribe.</param>
    public void Subscribe(IAudioEventObserver observer)
    {
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
        }
    }

    /// <summary>Removes a previously registered observer from the notification list.</summary>
    /// <param name="observer">The observer to unsubscribe.</param>
    public void Unsubscribe(IAudioEventObserver observer)
    {
        _observers.Remove(observer);
    }

    /// <summary>Broadcasts a game event to all currently registered observers.</summary>
    /// <param name="gameEvent">The normalized event identifier (see <see cref="AudioEvents"/>).</param>
    /// <param name="context">This <see cref="AudioContext"/> instance.</param>
    public void Notify(string gameEvent, AudioContext context)
    {
        foreach (var observer in _observers)
        {
            observer.OnGameEvent(gameEvent, context);
        }
    }

    /// <summary>Activates the BGM loop flag and begins playback of a random menu track.</summary>
    public void StartBgmLoop()
    {
        _isLoopingBgm = true;
        new Thread(PlayRandomBgmTrack)
        {
            IsBackground = true, Name = "BgmStartWorker"
        }.Start();
    }

    /// <summary>
    /// Deactivates the BGM loop flag and halts active BGM playback on a background thread.
    /// For immediate synchronous stopping (e.g. on mute), use <see cref="StopBgmSync"/> instead.
    /// </summary>
    public void StopBgm()
    {
        _isLoopingBgm = false;
        new Thread(StopBgmSync)
        {
            IsBackground = true, Name = "BgmStopWorker"
        }.Start();
    }

    /// <summary>
    /// Stops the BGM player synchronously on the calling thread.
    /// Used internally by <see cref="HandleMuteStateChanged"/> to guarantee the player
    /// is halted before any loop callbacks can fire and re-start playback.
    /// </summary>
    private void StopBgmSync()
    {
        try
        {
            if (_bgmPlayer.Playing)
            {
                _bgmPlayer.Stop().Wait();
            }
        }
        catch
        {
            // ignored
        }
    }
    
    /// <summary>
    /// Starts the continuous pellet-eating audio loop on its dedicated isolated player.
    /// Picks a random track variant and loops until <see cref="StopPelletLoop"/> is called.
    /// Safe to call if a loop is already running — will be ignored.
    /// </summary>
    public void StartPelletLoop()
    {
        lock (_pelletLock)
        {
            if (_isLoopingPellets || GameSettings.IsMuted)
            {
                return;
            }
            _isLoopingPellets = true;
        }

        new Thread(PlayPelletLoopTrack)
        {
            IsBackground = true, Name = "PelletLoopStartWorker"
        }.Start();
    }

    /// <summary>
    /// Stops the continuous pellet-eating audio loop on a background thread.
    /// Safe to call if no loop is currently active.
    /// </summary>
    public void StopPelletLoop()
    {
        lock (_pelletLock)
        {
            if (!_isLoopingPellets)
            {
                return;
            }
            _isLoopingPellets = false;
        }

        new Thread(StopPelletLoopSync)
        {
            IsBackground = true, Name = "PelletLoopStopWorker"
        }.Start();
    }

    /// <summary>
    /// Stops the pellet loop player synchronously on the calling thread.
    /// Used internally by <see cref="HandleMuteStateChanged"/> to guarantee the player
    /// is halted before the finish callback can fire and re-start playback.
    /// </summary>
    private void StopPelletLoopSync()
    {
        try
        {
            if (_pelletLoopPlayer.Playing)
            {
                _pelletLoopPlayer.Stop().Wait();
            }
        }
        catch
        {
            // ignored
        }
    }
    
    /// <summary>
    /// Stops all active and queued audio — SFX queue, BGM, and pellet loop.
    /// Safe to call from any thread.
    /// </summary>
    public void StopAll()
    {
        _isLoopingBgm = false;
        lock (_pelletLock)
        {
            _isLoopingPellets = false;
        }
        _commandQueue.Clear();
        new Thread(() => { StopBgmSync(); StopPelletLoopSync(); })
        {
            IsBackground = true,
            Name = "StopAllWorker"
        }.Start();
    }

    /// <summary>
    /// The core execution loop for each SFX worker thread.
    /// Checks mute state immediately before executing each command so that sounds
    /// enqueued just before a mute toggle do not play through.
    /// </summary>
    /// <param name="workerIndex">The zero-based index of this thread in the pool.</param>
    private void SfxWorkerLoop(int workerIndex)
    {
        var player = _sfxPlayers[workerIndex];

        while (_isRunning)
        {
            if (_commandQueue.TryDequeue(out var entry))
            {
                if (GameSettings.IsMuted)
                {
                    continue;
                }

                try
                {
                    string path = _assetCache.ResolveThreadPath(workerIndex, entry.FileName);
                    if (File.Exists(path))
                    {
                        entry.Command.Execute(player, path);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[AudioContext Error - Worker {workerIndex}]: {ex.Message}");
                }
            }
            else
            {
                Thread.Sleep(10);
            }
        }
    }
    
    private void OnBgmFinished(object? sender, EventArgs e)
    {
        if (_isLoopingBgm && !GameSettings.IsMuted)
        {
            new Thread(PlayRandomBgmTrack)
            {
                IsBackground = true, Name = "BgmLoopWorker"
            }.Start();
        }
    }

    private void PlayRandomBgmTrack()
    {
        if (!_isLoopingBgm || GameSettings.IsMuted)
        {
            return;
        }

        byte trackNumber = (byte)_random.Next(1, 6);
        string path = _assetCache.ResolveBgmPath($"menu-{trackNumber}.wav");

        if (File.Exists(path))
        {
            try
            {
                _bgmPlayer.Play(path).Wait();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AudioContext BGM Error]: {ex.Message}");
            }
        }
    }

    private void OnPelletLoopFinished(object? sender, EventArgs e)
    {
        bool shouldContinue;
        lock (_pelletLock)
        {
            shouldContinue = _isLoopingPellets;
        }

        if (shouldContinue && !GameSettings.IsMuted)
        {
            new Thread(PlayPelletLoopTrack)
            {
                IsBackground = true, Name = "PelletLoopWorker"
            }.Start();
        }
    }

    /// <summary>
    /// Picks a random pellet sound variant and plays it on the dedicated pellet loop player.
    /// Checks mute immediately before calling Play to handle the race between mute activation
    /// and a track that was already mid-playback.
    /// </summary>
    private void PlayPelletLoopTrack()
    {
        bool shouldPlay;
        lock (_pelletLock)
        {
            shouldPlay = _isLoopingPellets;
        }

        if (!shouldPlay || GameSettings.IsMuted)
        {
            return;
        }

        int variant = _random.Next(0, 2);
        string path = _assetCache.ResolveThreadPath(0, $"eat-pellet-{variant}.wav");

        if (!File.Exists(path))
        {
            path = _assetCache.ResolveBgmPath($"eat-pellet-{variant}.wav");
        }

        if (File.Exists(path))
        {
            try
            {
                _pelletLoopPlayer.Play(path).Wait();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AudioContext Pellet Loop Error]: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Reacts immediately to global mute state changes.
    /// When muted: clears the SFX queue, drops both loop flags, then synchronously stops
    /// the BGM and pellet loop players on a dedicated thread — ensuring the stop completes
    /// before any <c>PlaybackFinished</c> callback can fire and re-start playback.
    /// </summary>
    /// <param name="isMuted">The new mute state broadcast by <see cref="GameSettings"/>.</param>
    private void HandleMuteStateChanged(bool isMuted)
    {
        if (!isMuted)
        {
            return;
        }

        _isLoopingBgm = false;
        lock (_pelletLock)
        {
            _isLoopingPellets = false;
        }

        _commandQueue.Clear();

        new Thread(() => { StopBgmSync(); StopPelletLoopSync(); })
        {
            IsBackground = true,
            Name = "MuteStopWorker"
        }.Start();
    }
}
