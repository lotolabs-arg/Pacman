using CommunityToolkit.Mvvm.ComponentModel;
using Pacman.Models.Enums;
using Pacman.Services;
using Pacman.Services.Audio.States;

namespace Pacman.ViewModels;

/// <summary>
/// Root ViewModel for the application window. 
/// Orchestrates global navigation between views (Menu, Playing) and manages application-wide keyboard state.
/// </summary>
public partial class MainWindowViewModel : ObservableObject
{
    [ObservableProperty] private AppState _currentState = AppState.Menu;

    [ObservableProperty] private object? _currentViewModel;
    [ObservableProperty] private SettingsViewModel? _settingsViewModel;

    [ObservableProperty] private bool _isWPressed;
    [ObservableProperty] private bool _isAPressed;
    [ObservableProperty] private bool _isSPressed;
    [ObservableProperty] private bool _isDPressed;
    [ObservableProperty] private bool _isUpPressed;
    [ObservableProperty] private bool _isDownPressed;
    [ObservableProperty] private bool _isLeftPressed;
    [ObservableProperty] private bool _isRightPressed;
    [ObservableProperty] private bool _isSpacePressed;
    [ObservableProperty] private bool _isEnterPressed;
    [ObservableProperty] private bool _isEscPressed;
    [ObservableProperty] private bool _isMPressed;

    private MenuViewModel? _menuViewModel;
    private GameViewModel? _gameViewModel;
    private readonly AudioService _audioService = new();

    private MenuViewModel? MenuViewModel
    {
        get => _menuViewModel;
        set => _menuViewModel = value;
    }

    private GameViewModel? GameViewModel
    {
        get => _gameViewModel;
        set => _gameViewModel = value;
    }

    /// <summary>
    /// Initializes the root view model and sets the default view to the main menu.
    /// </summary>
    public MainWindowViewModel()
    {
        MenuViewModel = new MenuViewModel(this);
        UpdateCurrentViewModel();
    }

    /// <summary>
    /// Swaps the currently active user control based on the application's lifecycle state.
    /// </summary>
    private void UpdateCurrentViewModel()
    {
        CurrentViewModel = CurrentState switch
        {
            AppState.Menu => MenuViewModel,
            AppState.Playing => GameViewModel,
            AppState.GameOver => GameViewModel,
            AppState.Settings => SettingsViewModel,
            _ => MenuViewModel
        };
    }
    
    /// <summary>
    /// Updates observable boolean flags for the visual keyboard overlay and routes input commands to the active game state.
    /// </summary>
    /// <param name="keyName">The standardized string representation of the key pressed.</param>
    /// <param name="isPressed">True if the key is pressed down; false if released.</param>
    public void UpdateKeyState(string keyName, bool isPressed)
    {
        switch (keyName)
        {
            case "W": IsWPressed = isPressed; break;
            case "A": IsAPressed = isPressed; break;
            case "S": IsSPressed = isPressed; break;
            case "D": IsDPressed = isPressed; break;
            case "UP": IsUpPressed = isPressed; break;
            case "DOWN": IsDownPressed = isPressed; break;
            case "LEFT": IsLeftPressed = isPressed; break;
            case "RIGHT": IsRightPressed = isPressed; break;
            case "SPACE": IsSpacePressed = isPressed; break;
            case "ENTER": IsEnterPressed = isPressed; break;
            case "ESC": IsEscPressed = isPressed; break;
            case "M" : IsMPressed = isPressed; break;
        }

        if (!isPressed || (GameViewModel is null))
        {
            return;
        }
        
        switch (CurrentState)
        {
            case AppState.GameOver when (keyName != "SPACE" && keyName != "ENTER"):
                return;
            case AppState.GameOver:
                GameViewModel!.StopLoop();
                ReturnToMenu();
                return;
                
            case AppState.Playing when (keyName == "ESC"):
                GameViewModel!.Context.TogglePause();
                return;
                
            case AppState.Playing when (GameViewModel!.Context.IsPaused):
            {
                if (keyName != "SPACE" && keyName != "ENTER")
                {
                    return;
                }
                GameViewModel.StopLoop();
                ReturnToMenu();
                return;
            }
            
            case AppState.Playing:
                GameViewModel!.SetDirectionFromInput(keyName);
                break;
        }
    }

    /// <summary>
    /// Initializes a new game instance, wires up the game over event, and transitions the UI to the playing state.
    /// </summary>
    public void StartGame()
    {
        GameViewModel = new GameViewModel();
        
        GameViewModel.Context.OnGameOver += EndGame;
        
        CurrentState = AppState.Playing;
        UpdateCurrentViewModel();
    }
    
    private void EndGame()
    {
        CurrentState = AppState.GameOver;
    }
    
    /// <summary>
    /// Instantiates the configuration interface, subscribes to its exit event, 
    /// and transitions the application state to Settings.
    /// </summary>
    public void OpenSettings()
    {
        SettingsViewModel = new SettingsViewModel();
        SettingsViewModel?.OnBackRequested += ReturnToMenuFromSettings;
        
        CurrentState = AppState.Settings;
        UpdateCurrentViewModel();
    }

    /// <summary>
    /// Destroys the active gameplay instance, resets the application state to the main menu,
    /// and restarts background music by transitioning the audio context to the menu state.
    /// </summary>
    private void ReturnToMenu()
    {
        GameViewModel = null;
        CurrentState = AppState.Menu;
        UpdateCurrentViewModel();
        
        _audioService.StopAll();
        _audioService.Context.TransitionTo(new MenuAudioState());
    }
    
    /// <summary>
    /// Destroys the settings instance and transitions the application state back to the main menu.
    /// </summary>
    private void ReturnToMenuFromSettings()
    {
        if (SettingsViewModel is null)
        {
            SettingsViewModel?.OnBackRequested -= ReturnToMenuFromSettings;
            SettingsViewModel = null;
        }
        
        CurrentState = AppState.Menu;
        UpdateCurrentViewModel();
    }
}
