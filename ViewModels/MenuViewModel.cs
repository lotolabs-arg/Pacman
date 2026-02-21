using System;
using Avalonia.Media;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Pacman.Models.Enums;
using Pacman.Services;
using Pacman.Services.Audio.States;

namespace Pacman.ViewModels;

/// <summary>
/// Manages the state, commands, and logic of the main menu interface.
/// Includes dispatcher timers to drive UI animations independent of the core game loop.
/// </summary>
public partial class MenuViewModel : ObservableObject
{
    private readonly MainWindowViewModel _mainWindowViewModel;

    private readonly DispatcherTimer _textAnimationTimer;

    private readonly DispatcherTimer _pulseTimer;
    
    private readonly AudioService _audioService = new();

    [ObservableProperty] private string _startButtonText = "INSERT COIN";

    [ObservableProperty] private IBrush _messageColor = Brushes.Yellow;

    [ObservableProperty] private float _messageScale = 1.0f;

    [ObservableProperty] private MenuIndex _selectedMenuIndex = MenuIndex.Start;

    private bool _isColorLatched;
    private bool _isTextToggled;

    private bool IsColorLatched
    {
        get => _isColorLatched;
        set => _isColorLatched = value;
    }

    private bool IsTextToggled
    {
        get => _isTextToggled;
        set => _isTextToggled = value;
    }

    /// <summary>
    /// Initializes the MenuViewModel, wiring it to the main window controller and starting background UI animations.
    /// Transitions the audio context to the menu state, which activates BGM looping via <see cref="MenuAudioState.OnEnter"/>.
    /// </summary>
    /// <param name="mainWindowViewModel">Reference to the root ViewModel for executing global navigation commands.</param>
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

        _audioService.Context.TransitionTo(new MenuAudioState());
    }

    /// <summary>
    /// Toggles the start button text to create a retro arcade blinking effect.
    /// </summary>
    private void OnTextAnimationTick(object? sender, EventArgs e)
    {
        IsTextToggled = !IsTextToggled;
        StartButtonText = IsTextToggled ? "START GAME" : "INSERT COIN";
    }

    /// <summary>
    /// Alternates the scale and color properties to create a pulsing heartbeat effect on the UI.
    /// </summary>
    private void OnPulseTick(object? sender, EventArgs e)
    {
        IsColorLatched = !IsColorLatched;
        MessageColor = IsColorLatched ? Brushes.Red : Brushes.Yellow;
        MessageScale = IsColorLatched ? 1.1f : 1.0f;
    }

    /// <summary>
    /// Processes directional input to update the selected menu index.
    /// </summary>
    /// <param name="key">The standardized string representation of the pressed key.</param>
    public void HandleMenuNavigation(string key)
    {
        switch (key)
        {
            case "UP":
            case "W":
                _audioService.PlaySfx("menu", "navigation.wav");
                SelectedMenuIndex = (SelectedMenuIndex == MenuIndex.Start)
                    ? MenuIndex.Exit
                    : SelectedMenuIndex - 1;
                break;

            case "DOWN":
            case "S":
                _audioService.PlaySfx("menu", "navigation.wav");
                SelectedMenuIndex = (SelectedMenuIndex == MenuIndex.Exit)
                    ? MenuIndex.Start
                    : SelectedMenuIndex + 1;
                break;

            case "ESC":
                _audioService.PlaySfx("menu", "navigation.wav");
                SelectedMenuIndex = MenuIndex.Exit;
                break;

            case "ENTER":
            case "SPACE":
                _audioService.PlaySfx("menu", "confirmation.wav");
                ExecuteSelectedMenuItem();
                break;
        }
    }

    /// <summary>
    /// Triggers the command associated with the currently highlighted menu option.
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
    /// Halts menu animations, stops all menu audio, and instructs the main window controller 
    /// to transition into the gameplay state.
    /// </summary>
    [RelayCommand]
    private void StartGame()
    {
        _textAnimationTimer.Stop();
        _pulseTimer.Stop();
        
        _audioService.StopAll();
        
        _mainWindowViewModel.StartGame();
    }

    /// <summary>
    /// Opens the application settings screen.
    /// </summary>
    [RelayCommand]
    private void Settings()
    {
        _mainWindowViewModel.OpenSettings();
    }

    /// <summary>
    /// Terminates the application instance.
    /// </summary>
    [RelayCommand]
    private static void ExitGame()
    {
        Environment.Exit(0);
    }
}
