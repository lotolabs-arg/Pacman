using CommunityToolkit.Mvvm.ComponentModel;
using Pacman.Models.Enums;

namespace Pacman.ViewModels;

/// <summary>
/// Root ViewModel for the application. Manages navigation between Menu and Game views
/// through state transitions (Menu → Playing → GameOver → Menu).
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
    /// Initializes the MainWindowViewModel and creates the initial MenuViewModel.
    /// </summary>
    public MainWindowViewModel()
    {
        _menuViewModel = new MenuViewModel(this);
        UpdateCurrentViewModel();
    }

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
    /// Public method to update keyboard key state.
    /// Called from MainWindow code-behind when KeyDown/KeyUp events occur.
    /// </summary>
    /// <param name="keyName">The mapped key name (e.g., "W", "SPACE", "ESC")</param>
    /// <param name="isPressed">True if key is pressed, False if released.</param>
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

        if (isPressed && _gameViewModel != null)
        {
            if (CurrentState == AppState.GameOver)
            {
                if (keyName == "SPACE" || keyName == "ENTER")
                {
                    _gameViewModel.StopLoop();
                    ReturnToMenu();
                }
                
                return; 
            }
            
            if (CurrentState == AppState.Playing)
            {
                if (keyName == "ESC")
                {
                    _gameViewModel.TogglePause();
                    return;
                }

                if (_gameViewModel.IsPaused)
                {
                    if (keyName == "SPACE" || keyName == "ENTER")
                    {
                        _gameViewModel.StopLoop();
                        ReturnToMenu();
                    }
                    return; 
                }

                _gameViewModel.SetDirectionFromInput(keyName);
            }
        }
    }

    /// <summary>
    /// Transitions the application from Menu to Playing state.
    /// Creates a new GameViewModel instance and updates the current view.
    /// Called by MenuViewModel when user selects "Start Game".
    /// </summary>
    public void StartGame()
    {
        _gameViewModel = new GameViewModel();
        
        _gameViewModel.OnGameOver += EndGame; 
        
        CurrentState = AppState.Playing;
        UpdateCurrentViewModel();
    }

    /// <summary>
    /// Transitions the application from Playing to GameOver state.
    /// Keeps the current GameViewModel active (shows game over screen).
    /// Called by GameViewModel when game ends (all lives lost or all pellets eaten).
    /// </summary>
    public void EndGame()
    {
        CurrentState = AppState.GameOver;
    }

    /// <summary>
    /// Transitions the application back to the Menu state.
    /// Disposes the GameViewModel and resets navigation.
    /// Called by GameViewModel when user presses ESC during game over.
    /// </summary>
    public void ReturnToMenu()
    {
        _gameViewModel = null;
        CurrentState = AppState.Menu;
        UpdateCurrentViewModel();
    }
}