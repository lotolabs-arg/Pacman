using System;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.Interactivity;
using Pacman.Models.Enums;
using Pacman.Services;
using Pacman.ViewModels;

namespace Pacman.Views;

/// <summary>
/// Code-behind for the main menu view.
/// Manages visual UI animations (pulsing effects and text blinking) and routes local keyboard navigation.
/// </summary>
public partial class MenuView : UserControl
{
    private readonly DispatcherTimer _heartbeatTimer;
    private readonly DispatcherTimer _textAnimationTimer;

    private bool _isPulseState;
    private bool _isTextToggled;

    /// <summary>
    /// Initializes a new instance of the <see cref="MenuView"/> class and configures animation timers.
    /// </summary>
    public MenuView()
    {
        InitializeComponent();

        _heartbeatTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(400)
        };
        _heartbeatTimer.Tick += OnHeartbeatTick;

        _textAnimationTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _textAnimationTimer.Tick += OnTextAnimationTick;
    }

    /// <summary>
    /// Triggers when the control is added to the visual tree.
    /// Ensures the view can accept keyboard focus and starts UI animations.
    /// </summary>
    /// <param name="e">The routed event arguments.</param>
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        Focusable = true;
        Focus();

        _heartbeatTimer.Start();
        _textAnimationTimer.Start();
    }

    /// <summary>
    /// Triggers when the control is removed from the visual tree.
    /// Safely halts animation timers to prevent memory leaks and background processing.
    /// </summary>
    /// <param name="e">The routed event arguments.</param>
    protected override void OnUnloaded(RoutedEventArgs e)
    {
        base.OnUnloaded(e);
        _heartbeatTimer.Stop();
        _textAnimationTimer.Stop();
    }

    /// <summary>
    /// Captures keyboard events specifically for menu selection navigation.
    /// </summary>
    /// <param name="e">The keyboard event arguments.</param>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        string? keyName = KeyboardInputService.MapKeyToInputName(e.Key);
        if (keyName != null && DataContext is MenuViewModel viewModel)
        {
            viewModel.HandleMenuNavigation(keyName);
            UpdateVisualClasses();
        }
    }

    /// <summary>
    /// Executes the scaling and color-shifting logic for the start button's heartbeat effect.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The event arguments.</param>
    private void OnHeartbeatTick(object? sender, EventArgs e)
    {
        Button? startBtn = this.FindControl<Button>("StartBtn");

        if (startBtn is null)
        {
            return;
        }
        _isPulseState = !_isPulseState;

        IBrush pulseColor = _isPulseState ? Brushes.Red : Brushes.Yellow;
        startBtn.Foreground = pulseColor;
        startBtn.BorderBrush = pulseColor;

        if (DataContext is MenuViewModel viewModel && viewModel.SelectedMenuIndex == MenuIndex.Start)
        {
            if (_isPulseState)
            {
                startBtn.RenderTransform = new ScaleTransform(1.05, 1.05);
            }
            else
            {
                startBtn.RenderTransform = new ScaleTransform(1.0, 1.0);
            }
        }
        else
        {
            startBtn.RenderTransform = new ScaleTransform(1.0, 1.0);
        }
    }

    /// <summary>
    /// Toggles the text value of the start button to create a classic arcade blinking effect.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The event arguments.</param>
    private void OnTextAnimationTick(object? sender, EventArgs e)
    {
        if (DataContext is not MenuViewModel viewModel)
        {
            return;
        }
        _isTextToggled = !_isTextToggled;
        viewModel.StartButtonText = _isTextToggled ? "START GAME" : "INSERT COIN";
    }

    /// <summary>
    /// Synchronizes the visual state (highlighting) of buttons based on the current menu selection.
    /// Applies the "Selected" class dynamically.
    /// </summary>
    private void UpdateVisualClasses()
    {
        Button? startBtn = this.FindControl<Button>("StartBtn");
        Button? settingsBtn = this.FindControl<Button>("SettingsBtn");
        Button? exitBtn = this.FindControl<Button>("ExitBtn");

        if (startBtn is null || settingsBtn is null || exitBtn is null || DataContext is not MenuViewModel viewModel)
        {
            return;
        }
        startBtn.Classes.Remove("Selected");
        settingsBtn.Classes.Remove("Selected");
        exitBtn.Classes.Remove("Selected");

        switch (viewModel.SelectedMenuIndex)
        {
            case MenuIndex.Start:
                startBtn.Classes.Add("Selected");
                break;

            case MenuIndex.Settings:
                settingsBtn.Classes.Add("Selected");
                break;

            case MenuIndex.Exit:
                exitBtn.Classes.Add("Selected");
                break;
        }
    }
}