using System;
using System.IO;

namespace Pacman.Services;

/// <summary>
/// Manages the persistence of player scores to a local text file.
/// Ensures the file is saved relative to the application's executable directory.
/// </summary>
public class ScoreManager
{
    private readonly string _filePath;

    /// <summary>
    /// Initializes a new instance of the <see cref="ScoreManager"/> class.
    /// Sets the file path strictly to the executable's base directory.
    /// </summary>
    public ScoreManager()
    {
        string baseDirectory = AppContext.BaseDirectory;
        _filePath = Path.Combine(baseDirectory, "scores.txt");
    }

    /// <summary>
    /// Saves the player's pseudonym and final score to the text file.
    /// </summary>
    /// <param name="pseudonym">The player's chosen name (1-5 characters).</param>
    /// <param name="score">The final score achieved in the game.</param>
    public void SaveScore(string pseudonym, uint score)
    {
        string entry = $"{pseudonym.ToUpper()} - {score}{Environment.NewLine}";
        
        File.AppendAllText(_filePath, entry);
    }
}