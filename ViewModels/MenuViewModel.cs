using System;
using Avalonia.Media;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Pacman.Models.Enums;

namespace Pacman.ViewModels;

/// <summary>
/// Manages the state and logic of the main menu screen.
/// Handles animations (blinking text, pulsing color) and user commands (Start, Settings, Exit).
/// </summary>
public partial class MenuViewModel : ObservableObject
{
    private readonly MainWindowViewModel _mainWindowViewModel;

    private readonly DispatcherTimer _textAnimationTimer;

    private readonly DispatcherTimer _pulseTimer;

    [ObservableProperty] private string _startButtonText = "INSERT COIN";

    [ObservableProperty] private IBrush _messageColor = Brushes.Yellow;

    [ObservableProperty] private double _messageScale = 1.0;

    [ObservableProperty] private MenuIndex _selectedMenuIndex = MenuIndex.Start;

    private bool _isColorLatched = false;
    private bool _isTextToggled = false;

    /// <summary>
    /// Initializes the MenuViewModel with animation timers.
    /// Starts both text and pulse timers immediately.
    /// </summary>
    /// <param name="mainWindowViewModel">Reference to root ViewModel for navigation.</param>
    public MenuViewModel(MainWindowViewModel mainWindowViewModel)
    {
        _mainWindowViewModel = mainWindowViewModel;

        _textAnimationTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _textAnimationTimer.Tick += OnTextAnimationTick;
        _textAnimationTimer.Start();

        _pulseTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(400)
        };
        _pulseTimer.Tick += OnPulseTick;
        _pulseTimer.Start();
    }

    private void OnTextAnimationTick(object? sender, EventArgs e)
    {
        _isTextToggled = !_isTextToggled;
        StartButtonText = _isTextToggled ? "START GAME" : "INSERT COIN";
    }

    /// <summary>
    /// Updates the START button color (yellow ↔ red) and scale (1.0 ↔ 1.1).
    /// Called by _pulseTimer every 400ms.
    /// Private because it's only called internally.
    /// </summary>
    private void OnPulseTick(object? sender, EventArgs e)
    {
        _isColorLatched = !_isColorLatched;
        MessageColor = _isColorLatched ? Brushes.Red : Brushes.Yellow;
        MessageScale = _isColorLatched ? 1.1 : 1.0;
    }

    /// <summary>
    /// Handles menu navigation via keyboard input.
    /// Up/W moves selection up, Down/S moves selection down, ESC selects Exit.
    /// Called from MenuView code-behind when arrow keys are pressed.
    /// </summary>
    /// <param name="key">The key name to process (e.g., "UP", "DOWN", "ESC")</param>
    public void HandleMenuNavigation(string key)
    {
        switch (key)
        {
            case "UP":
            case "W":
                SelectedMenuIndex = (SelectedMenuIndex == MenuIndex.Start)
                    ? MenuIndex.Exit
                    : SelectedMenuIndex - 1;
                break;

            case "DOWN":
            case "S":
                SelectedMenuIndex = (SelectedMenuIndex == MenuIndex.Exit)
                    ? MenuIndex.Start
                    : SelectedMenuIndex + 1;
                break;

            case "ESC":
                SelectedMenuIndex = MenuIndex.Exit;
                break;

            case "ENTER":
            case "SPACE":
                ExecuteSelectedMenuItem();
                break;
        }
    }

    /// <summary>
    /// Executes the action associated with the currently selected menu item.
    /// Private because it's only called from HandleMenuNavigation.
    /// </summary>
    private void ExecuteSelectedMenuItem()
    {
        switch (SelectedMenuIndex)
        {
            case MenuIndex.Start:
                StartGame();
                break;

            case MenuIndex.Settings:
                Settings();
                break;

            case MenuIndex.Exit:
                ExitGame();
                break;
        }
    }


    /// <summary>
    /// Command executed when user presses START GAME.
    /// Stops all animations and transitions to the Playing state.
    /// </summary>
    [RelayCommand]
    private void StartGame()
    {
        _textAnimationTimer.Stop();
        _pulseTimer.Stop();
        _mainWindowViewModel.StartGame();
    }

    [RelayCommand]
    private void Settings()
    {
    }

    [RelayCommand]
    private void ExitGame()
    {
        Environment.Exit(0);
    }
}