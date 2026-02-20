using System;
using CommunityToolkit.Mvvm.ComponentModel;
using Pacman.Services;

namespace Pacman.ViewModels;

/// <summary>
/// ViewModel responsible for handling the Game Over screen, capturing the player's pseudonym,
/// validating it (1-5 characters), and saving the final score to a text file.
/// </summary>
public partial class GameOverViewModel : ObservableObject
{
    [ObservableProperty]
    private string _pseudonym = string.Empty;

    [ObservableProperty]
    private uint _finalScore;

    private readonly ScoreManager _scoreManager;

    /// <summary>
    /// Event triggered when a valid score is successfully saved. 
    /// The main window or game view should listen to this to hide the overlay.
    /// </summary>
    public event Action? OnScoreSaved;

    /// <summary>
    /// Initializes a new instance of the <see cref="GameOverViewModel"/> class.
    /// </summary>
    /// <param name="finalScore">The score the player achieved before the game ended.</param>
    public GameOverViewModel(uint finalScore)
    {
        FinalScore = finalScore;
        _scoreManager = new ScoreManager();
    }

    /// <summary>
    /// Validates the length of the pseudonym and saves the score if it meets the 1-5 character requirement.
    /// </summary>
    private void ConfirmAndSave()
    {
        string trimmedName = Pseudonym.Trim();

        if (trimmedName.Length < 1 || trimmedName.Length > 5)
        {
            return;
        }
        _scoreManager.SaveScore(trimmedName, FinalScore);
        OnScoreSaved?.Invoke();
    }

    /// <summary>
    /// Intercepts keyboard inputs from the View. If Enter or Space is pressed, attempts to save.
    /// </summary>
    /// <param name="keyName">The name of the key pressed (e.g., "ENTER", "SPACE").</param>
    public void HandleInput(string keyName)
    {
        if (keyName == "ENTER" || keyName == "SPACE")
        {
            ConfirmAndSave();
        }
    }
    
    
}