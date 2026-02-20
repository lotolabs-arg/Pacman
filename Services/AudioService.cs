using System;
using System.Collections.Concurrent;
using System.IO;
using System.Threading;
using NetCoreAudio;
using Pacman.Models.Core;

namespace Pacman.Services;

/// <summary>
/// Event-driven audio service utilizing an explicit, manual Producer-Consumer Thread Pool.
/// Guarantees zero UI latency and absolute sound overlap by assigning dedicated background 
/// threads to individual playback executions, preventing any sound from cutting off another.
/// </summary>
public class AudioService
{
    private static readonly Player _bgmPlayer = new();
    private static bool _isLoopingMenuMusic;

    private const int MaxConcurrentSounds = 16;
    private static readonly Player[] _sfxPlayers = new Player[MaxConcurrentSounds];
    private static readonly Thread[] _sfxWorkerThreads = new Thread[MaxConcurrentSounds];
    
    private static readonly ConcurrentQueue<string> _audioQueue = new();
    private static readonly bool _isRunning = true;

    private readonly string _basePath = Path.Combine(AppContext.BaseDirectory, "Assets", "sounds");
    private readonly Random _random = new();

    /// <summary>
    /// Static constructor initializes the persistent SFX thread pool.
    /// Spins up multiple independent worker threads that constantly poll the queue for playback.
    /// </summary>
    static AudioService()
    {
        for (uint i = 0; i < MaxConcurrentSounds; i++)
        {
            uint threadIndex = i;
            _sfxPlayers[threadIndex] = new Player();
            
            _sfxWorkerThreads[threadIndex] = new Thread(() => SfxWorkerLoop(threadIndex))
            {
                IsBackground = true,
                Name = $"SfxWorkerThread_{threadIndex}"
            };
            _sfxWorkerThreads[threadIndex].Start();
        }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AudioService"/> class.
    /// Hooks into the background music playback finished event to manage manual looping.
    /// </summary>
    public AudioService()
    {
        _bgmPlayer.PlaybackFinished -= OnBgmFinished;
        _bgmPlayer.PlaybackFinished += OnBgmFinished;
    }

    /// <summary>
    /// The core execution loop for each individual SFX worker thread.
    /// Dequeues an audio path, plays it to completion blocking only its specific thread, 
    /// ensuring zero interruptions to other currently playing sounds.
    /// </summary>
    /// <param name="workerIndex">The index of the player and thread in the pool.</param>
    private static void SfxWorkerLoop(uint workerIndex)
    {
        var player = _sfxPlayers[workerIndex];

        while (_isRunning)
        {
            if (_audioQueue.TryDequeue(out string? path))
            {
                try
                {
                    player.Play(path).Wait();
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
            }
            else
            {
                Thread.Sleep(10);
            }
        }
    }

    /// <summary>
    /// Event handler triggered when the BGM track reaches its conclusion.
    /// Evaluates loop conditions and delegates the restart to a new background thread.
    /// </summary>
    /// <param name="sender">The source player firing the event.</param>
    /// <param name="e">Event arguments containing playback details.</param>
    private void OnBgmFinished(object? sender, EventArgs e)
    {
        if (_isLoopingMenuMusic && !GameSettings.IsMuted)
        {
            Thread loopThread = new Thread(PlayRandomMenuMusicInternal)
            {
                IsBackground = true,
                Name = "BgmLoopWorker"
            };
            loopThread.Start();
        }
    }

    /// <summary>
    /// Public entry point to initiate the random menu music loop.
    /// Delegates execution to prevent locking the UI thread.
    /// </summary>
    public void PlayRandomMenuMusic()
    {
        _isLoopingMenuMusic = true;

        Thread bgmThread = new Thread(PlayRandomMenuMusicInternal)
        {
            IsBackground = true,
            Name = "BgmStartWorker"
        };
        bgmThread.Start();
    }

    /// <summary>
    /// Internal logic to calculate the random track and command the BGM player.
    /// </summary>
    private void PlayRandomMenuMusicInternal()
    {
        if (GameSettings.IsMuted)
        {
            return;
        }

        byte trackNumber = (byte)_random.Next(1, 6);
        string path = Path.Combine(_basePath, "menu", $"menu-{trackNumber}.wav");

        if (File.Exists(path))
        {
            try
            {
                _bgmPlayer.Play(path).Wait();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }
    }

    /// <summary>
    /// Enqueues a randomized pellet consumption sound for immediate processing by the thread pool.
    /// </summary>
    public void PlayRandomPelletSound()
    {
        if (GameSettings.IsMuted)
        {
            return;
        }

        int variant = _random.Next(0, 2);
        string path = Path.Combine(_basePath, "in-game", $"eat-pellet-{variant}.wav");
        
        _audioQueue.Enqueue(path);
    }

    /// <summary>
    /// Enqueues a specific sound effect ensuring strict path validation before queuing.
    /// </summary>
    /// <param name="folder">The subfolder classification (e.g., "in-game", "menu").</param>
    /// <param name="fileName">The exact file name containing the extension.</param>
    /// <exception cref="FileNotFoundException">Thrown if the provided audio file path does not exist in the output directory.</exception>
    public void PlaySfx(string folder, string fileName)
    {
        if (GameSettings.IsMuted)
        {
            return;
        }

        string path = Path.Combine(_basePath, folder, fileName);
        
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Audio asset not found at path: {path}");
        }

        _audioQueue.Enqueue(path);
    }

    /// <summary>
    /// Halts all active audio cleanly. Overrides loop conditions, clears the pending queue, 
    /// and invokes a manual stop command across the entire player pool.
    /// </summary>
    public void StopAll()
    {
        _isLoopingMenuMusic = false;
        _audioQueue.Clear();
        
        Thread stopThread = new Thread(() => 
        {
            try
            {
                _bgmPlayer.Stop().Wait();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            
            foreach (var player in _sfxPlayers)
            {
                try
                {
                    player.Stop().Wait();
                } 
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
            }
        })
        {
            IsBackground = true,
            Name = "AudioStopWorker"
        };
        stopThread.Start();
    }
}