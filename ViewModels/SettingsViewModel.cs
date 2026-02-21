using System;
using CommunityToolkit.Mvvm.ComponentModel;
using Pacman.Models.Core;
using Pacman.Services;

namespace Pacman.ViewModels;

/// <summary>
/// Orchestrates the logic and visual state for the configuration interface.
/// Encapsulates its own input handling strictly following the application's local routing pattern.
/// </summary>
public partial class SettingsViewModel : ObservableObject
{
    [ObservableProperty]
    private string _muteText = string.Empty;

    private readonly AudioService _audioService = new();

    /// <summary>
    /// Event triggered when the user requests to return to the main menu.
    /// </summary>
    public event Action? OnBackRequested;

    /// <summary>
    /// Initializes a new instance of the <see cref="SettingsViewModel"/> class.
    /// Synchronizes the initial visual state with the global configuration data.
    /// </summary>
    public SettingsViewModel()
    {
        UpdateMuteText();
    }

    /// <summary>
    /// Evaluates the global mute state and applies the corresponding informational string to the bound UI property.
    /// </summary>
    private void UpdateMuteText()
    {
        MuteText = GameSettings.IsMuted ? "M TO UNMUTE THE GAME" : "M TO MUTE THE GAME";
    }

    /// <summary>
    /// Processes alphanumeric key inputs strictly mapped to configuration interactions.
    /// </summary>
    /// <param name="keyName">The standardized uppercase string representation of the keyboard key.</param>
    public void HandleInput(string keyName)
    {
        switch (keyName)
        {
            case "Mute": // Definido en tu KeyboardInputService
                GameSettings.ToggleMuted();
                UpdateMuteText();
                
                if (!GameSettings.IsMuted)
                {
                    _audioService.PlaySfx("menu", "navigation.wav");
                }
                break;
                
            case "ESC":
            case "ENTER":
            case "SPACE":
                _audioService.PlaySfx("menu", "confirmation.wav");
                OnBackRequested?.Invoke();
                break;
        }
    }
}