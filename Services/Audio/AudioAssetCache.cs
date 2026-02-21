using System;
using System.IO;

namespace Pacman.Services.Audio;

/// <summary>
/// Manages the physical isolation of audio assets into per-thread directories within the system's
/// temporary storage. Implements the Flyweight pattern by sharing a single logical asset definition
/// while producing N isolated physical copies — one per worker thread — to bypass Windows MCI
/// concurrency limitations and prevent alias collisions.
/// This class is consumed exclusively by <see cref="AudioContext"/>, which is itself a singleton,
/// guaranteeing that <see cref="BuildCache"/> runs exactly once per application lifetime.
/// </summary>
public class AudioAssetCache
{
    private readonly string _originalBasePath;
    private readonly string _safeCachePath;
    private readonly int _threadCount;

    /// <summary>
    /// Initializes a new instance of the <see cref="AudioAssetCache"/> class and builds
    /// the isolated directory structure if it does not already exist.
    /// </summary>
    /// <param name="threadCount">
    /// The number of independent per-thread cache directories to provision.
    /// This must match the size of the SFX worker thread pool in <see cref="AudioContext"/>.
    /// </param>
    public AudioAssetCache(int threadCount)
    {
        _threadCount = threadCount;
        _originalBasePath = Path.Combine(AppContext.BaseDirectory, "Assets", "sounds");
        _safeCachePath = Path.Combine(Path.GetTempPath(), "PacmanAudioIsolated");

        BuildCache();
    }

    /// <summary>
    /// Resolves the absolute, thread-safe path for a given audio filename within the
    /// specified worker thread's isolated directory.
    /// </summary>
    /// <param name="threadIndex">The zero-based index of the worker thread requesting the path.</param>
    /// <param name="fileName">The filename of the audio asset (e.g., "eat-ghost.wav").</param>
    /// <returns>
    /// The fully qualified absolute path to the isolated copy of the audio asset for that thread.
    /// </returns>
    public string ResolveThreadPath(int threadIndex, string fileName)
    {
        return Path.Combine(_safeCachePath, $"Thread_{threadIndex}", fileName);
    }

    /// <summary>
    /// Resolves the absolute path for a background music asset within the shared BGM cache directory.
    /// </summary>
    /// <param name="fileName">The filename of the music track (e.g., "menu-3.wav").</param>
    /// <returns>The fully qualified absolute path to the BGM asset in the isolated cache.</returns>
    public string ResolveBgmPath(string fileName)
    {
        return Path.Combine(_safeCachePath, "BGM", fileName);
    }

    /// <summary>
    /// Validates whether a given filename exists in the original source asset directory.
    /// Used to guard against enqueuing nonexistent assets before they reach the worker threads.
    /// </summary>
    /// <param name="subFolder">The asset sub-folder name (e.g., "in-game", "menu").</param>
    /// <param name="fileName">The filename to validate (e.g., "eat-ghost.wav").</param>
    /// <returns><c>true</c> if the file exists in the original bundle; otherwise <c>false</c>.</returns>
    public bool OriginalExists(string subFolder, string fileName)
    {
        return File.Exists(Path.Combine(_originalBasePath, subFolder, fileName));
    }

    /// <summary>
    /// Constructs the complete isolated cache structure by cloning all audio assets
    /// into thread-specific and BGM-specific subdirectories within the temp folder.
    /// Files that already exist in the destination are skipped to avoid Windows file-lock
    /// conflicts when a previous application session left them open.
    /// </summary>
    private void BuildCache()
    {
        try
        {
            Directory.CreateDirectory(_safeCachePath);

            string bgmDir = Path.Combine(_safeCachePath, "BGM");
            Directory.CreateDirectory(bgmDir);
            CopyFolderSafe(Path.Combine(_originalBasePath, "menu"), bgmDir);

            for (int i = 0; i < _threadCount; i++)
            {
                string threadDir = Path.Combine(_safeCachePath, $"Thread_{i}");
                Directory.CreateDirectory(threadDir);
                CopyFolderSafe(Path.Combine(_originalBasePath, "in-game"), threadDir);
                CopyFolderSafe(Path.Combine(_originalBasePath, "menu"), threadDir);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[AudioAssetCache Init Warning]: {ex.Message}");
        }
    }

    /// <summary>
    /// Copies files from a source directory to a destination directory, skipping any file
    /// that already exists at the destination. This prevents <see cref="IOException"/> caused
    /// by attempting to overwrite a file still locked by a previous MCI playback session.
    /// </summary>
    /// <param name="sourceDir">The absolute path of the directory to copy from.</param>
    /// <param name="destinationDir">The absolute path of the target directory.</param>
    private static void CopyFolderSafe(string sourceDir, string destinationDir)
    {
        if (!Directory.Exists(sourceDir))
        {
            return;
        }

        foreach (string file in Directory.GetFiles(sourceDir))
        {
            string destination = Path.Combine(destinationDir, Path.GetFileName(file));

            // Skip files already present; overwriting a file locked by MCI throws an IOException.
            // Since these are static read-only assets, skipping is always safe.
            if (!File.Exists(destination))
            {
                File.Copy(file, destination);
            }
        }
    }
}