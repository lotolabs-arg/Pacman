using CommunityToolkit.Mvvm.ComponentModel;
using Pacman.Models.Enums;

namespace Pacman.ViewModels;

/// <summary>
/// Root ViewModel for the application window. 
/// Orchestrates global navigation between views (Menu, Playing) and manages application-wide keyboard state.
/// </summary>
public partial class MainWindowViewModel : ObservableObject
{
    [ObservableProperty] private AppState _currentState = AppState.Menu;

    [ObservableProperty] private object? _currentViewModel;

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

    private MenuViewModel? _menuViewModel;
    private GameViewModel? _gameViewModel;

    /// <summary>
    /// Initializes the root view model and sets the default view to the main menu.
    /// </summary>
    public MainWindowViewModel()
    {
        _menuViewModel = new MenuViewModel(this);
        UpdateCurrentViewModel();
    }

    /// <summary>
    /// Swaps the currently active user control based on the application's lifecycle state.
    /// </summary>
    private void UpdateCurrentViewModel()
    {
        CurrentViewModel = CurrentState switch
        {
            AppState.Menu => _menuViewModel,
            AppState.Playing => _gameViewModel,
            AppState.GameOver => _gameViewModel,
            _ => _menuViewModel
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
        }

        if (!isPressed || _gameViewModel == null)
        {
            return;
        }
        switch (CurrentState)
        {
            case AppState.GameOver when (keyName != "SPACE" && keyName != "ENTER"):
                return;
            case AppState.GameOver:
                _gameViewModel.StopLoop();
                ReturnToMenu();
                return;
            case AppState.Playing when (keyName == "ESC"):
                _gameViewModel.Context.TogglePause();
                return;
            case AppState.Playing when (_gameViewModel.Context.IsPaused):
            {
                if (keyName != "SPACE" && keyName != "ENTER")
                {
                    return;
                }
                _gameViewModel.StopLoop();
                ReturnToMenu();
                return;
            }
            case AppState.Playing:
                _gameViewModel.SetDirectionFromInput(keyName);
                break;
        }
    }

    /// <summary>
    /// Initializes a new game instance, wires up the game over event, and transitions the UI to the playing state.
    /// </summary>
    public void StartGame()
    {
        _gameViewModel = new GameViewModel();
        
        _gameViewModel.Context.OnGameOver += EndGame;
        
        CurrentState = AppState.Playing;
        UpdateCurrentViewModel();
    }
    
    private void EndGame()
    {
        CurrentState = AppState.GameOver;
    }
    
    private void ReturnToMenu()
    {
        _gameViewModel = null;
        CurrentState = AppState.Menu;
        UpdateCurrentViewModel();
    }
}