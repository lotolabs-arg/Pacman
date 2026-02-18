using System;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Pacman.Factories;
using Pacman.Models.Board;
using Pacman.Models.Board.Cells;
using Pacman.Models.Board.Cells.Entities;
using Pacman.Models.Board.Cells.Food;
using Pacman.Models.Enums;

namespace Pacman.ViewModels;

/// <summary>
/// Manages the game board state and prepares visual data for rendering.
/// Parses the game map layout and creates observable GridItemViewModel objects
/// that represent each cell on the board.
/// </summary>
public partial class GameViewModel : ObservableObject
{
    [ObservableProperty] private ObservableCollection<GridItemViewModel> _boardItems;

    [ObservableProperty] private Player? _playerr;

    [ObservableProperty] private Direction _currentDirection = Direction.None;

    [ObservableProperty] private Direction _nextDirection = Direction.None;

    [ObservableProperty] private int _score = 0;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(IsPlaying))]
    private bool _isPaused = false;

    public event Action? OnGameOver;

    [ObservableProperty] 
    [NotifyPropertyChangedFor(nameof(IsPlaying))]
    private bool _isGameOver = false;

    public bool IsPlaying => !IsPaused && !IsGameOver;
    
    private GridItemViewModel? _playerVisual;
    private readonly DispatcherTimer _gameLoopTimer;

    private int _pacmanAnimationFrame = 1;
    private bool _pacmanAnimationForward = true;

    private Cell[,] _logicalBoard;

    private const int TileSize = 16;

    public void TogglePause()
    {
        IsPaused = !IsPaused;
    }

    public void StopLoop()
    {
        _gameLoopTimer.Stop();
    }

    /// <summary>
    /// Initializes the GameViewModel and sets up the game board.
    /// </summary>
    public GameViewModel()
    {
        BoardItems = new ObservableCollection<GridItemViewModel>();
        InitializeBoard();

        _gameLoopTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(150)
        };
        _gameLoopTimer.Tick += GameLoopTick;
        _gameLoopTimer.Start();
    }

    /// <summary>
    /// Parses the game map layout using BoardFactory and populates BoardItems.
    /// Each cell type (Wall, Pellet, Empty, etc.) is converted to a GridItemViewModel
    /// with appropriate color and positioning.
    /// Private because it's only called during initialization.
    /// </summary>
    private void InitializeBoard()
    {
        _logicalBoard = BoardFactory.CreateBoard(GameMap.Layout);
        int rows = _logicalBoard.GetLength(0);
        int cols = _logicalBoard.GetLength(1);

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < cols; x++)
            {
                Cell cell = _logicalBoard[y, x];
                Bitmap? sprite = GetSpriteForCell(cell);
                int zIndex = GetZIndexForCell(cell);

                GridItemViewModel item = new GridItemViewModel(
                    x * TileSize,
                    y * TileSize,
                    TileSize,
                    TileSize,
                    sprite,
                    zIndex
                );

                if (cell is Player playerIn)
                {
                    Playerr = playerIn;
                    _playerVisual = item;
                }
                else if (cell is Food foodItem)
                {
                    foodItem.OnConsumed += HandleFoodConsumed;
                }

                BoardItems.Add(item);
            }
        }
    }

    /// <summary>
    /// Evento central del Game Loop. Se ejecuta continuamente.
    /// </summary>
    private void GameLoopTick(object? sender, EventArgs e)
    {
        if (IsPaused) return;

        if (Playerr == null || _playerVisual == null)
        {
            return;
        }

        int intendedX = Playerr.X;
        int intendedY = Playerr.Y;

        switch (NextDirection)
        {
            case Direction.Up:
                intendedY--;
                break;
            case Direction.Down:
                intendedY++;
                break;
            case Direction.Left:
                intendedX--;
                break;
            case Direction.Right:
                intendedX++;
                break;
        }

        if (NextDirection != Direction.None && IsValidMove(intendedX, intendedY))
        {
            CurrentDirection = NextDirection;
            Playerr.X = intendedX;
            Playerr.Y = intendedY;
        }
        else if (CurrentDirection != Direction.None)
        {
            int currentX = Playerr.X;
            int currentY = Playerr.Y;

            switch (CurrentDirection)
            {
                case Direction.Up:
                    currentY--;
                    break;
                case Direction.Down:
                    currentY++;
                    break;
                case Direction.Left:
                    currentX--;
                    break;
                case Direction.Right:
                    currentX++;
                    break;
            }

            if (IsValidMove(currentX, currentY))
            {
                Playerr.X = currentX;
                Playerr.Y = currentY;
            }
        }

        _playerVisual.X = Playerr.X * TileSize;
        _playerVisual.Y = Playerr.Y * TileSize;

        UpdatePlayerSprite();
        CheckFoodCollisions();
    }

    /// <summary>
    /// Determines the visual sprite for each cell type using the ImageHelper.
    /// Walls and Empty cells return null because the background map image handles them.
    /// </summary>
    private Bitmap? GetSpriteForCell(Cell cell)
    {
        return cell switch
        {
            Pellet => Helpers.ImageHelper.LoadFromAssets("other/pellet.png"),
            SuperPellet => Helpers.ImageHelper.LoadFromAssets("other/super-pellet.png"),
            Player => Helpers.ImageHelper.LoadFromAssets("pacman-right/1.png"),
            _ => null
        };
    }

    /// <summary>
    /// Updates the intended movement direction based on global keyboard input.
    /// Called by MainWindowViewModel.
    /// </summary>
    public void SetDirectionFromInput(string keyName)
    {
        NextDirection = keyName switch
        {
            "UP" or "W" => Direction.Up,
            "DOWN" or "S" => Direction.Down,
            "LEFT" or "A" => Direction.Left,
            "RIGHT" or "D" => Direction.Right,
            _ => NextDirection
        };
    }

    /// <summary>
    /// Check if the destination coordination is valid for Pac-Man.
    /// </summary>
    private bool IsValidMove(int targetX, int targetY)
    {
        if (targetY < 0 || targetY >= _logicalBoard.GetLength(0) ||
            targetX < 0 || targetX >= _logicalBoard.GetLength(1))
        {
            return false;
        }

        return _logicalBoard[targetY, targetX].IsPacmanWalkable;
    }

    /// <summary>
    /// Determines the drawing priority (Z-Index)
    /// so that entities are not hidden behind the food.
    /// </summary>
    private int GetZIndexForCell(Cell cell)
    {
        return cell switch
        {
            Player => 3,
            SuperPellet => 1,
            Pellet => 1,
            _ => 0
        };
    }

    /// <summary>
    /// Updates the player's sprite based on current direction and animation frame.
    /// </summary>
    private void UpdatePlayerSprite()
    {
        if (_playerVisual == null) return;

        string folder = CurrentDirection switch
        {
            Direction.Up => "pacman-up",
            Direction.Down => "pacman-down",
            Direction.Left => "pacman-left",
            Direction.Right => "pacman-right",
            _ => "pacman-right"
        };

        if (_pacmanAnimationForward)
        {
            _pacmanAnimationFrame++;
            if (_pacmanAnimationFrame >= 3) _pacmanAnimationForward = false;
        }
        else
        {
            _pacmanAnimationFrame--;
            if (_pacmanAnimationFrame <= 1) _pacmanAnimationForward = true;
        }

        string spritePath = $"{folder}/{_pacmanAnimationFrame}.png";
        _playerVisual.Sprite = Helpers.ImageHelper.LoadFromAssets(spritePath);
    }
    
    /// <summary>
    /// Event handler for the Observer pattern. Adds points when food is consumed.
    /// </summary>
    private void HandleFoodConsumed(int points)
    {
        Score += points;
    }
    
    /// <summary>
    /// Checks if Pac-Man is standing on food.
    /// If so, calls Consume() (triggering the Observer) and removes it from the board.
    /// </summary>
    private void CheckFoodCollisions()
    {
        int x = Playerr.X;
        int y = Playerr.Y;
        
        if (_logicalBoard[y, x] is Food food && !food.Eaten)
        {
            food.Consume();

            _logicalBoard[y, x] = new Empty(x, y);

            var foodVisual = BoardItems.FirstOrDefault(item => 
                item.X == x * TileSize && 
                item.Y == y * TileSize && 
                item.ZIndex == 1); 

            if (foodVisual != null)
            {
                BoardItems.Remove(foodVisual);
            }
            
            if (food is Pellet or SuperPellet)
            {
                CheckWinCondition();
            }
        }
    }
    
    /// <summary>
    /// Check if there are any Pellets or Super Pellets left on the
    /// logic map. If there are none, trigger the end of the game.
    /// </summary>
    private void CheckWinCondition()
    {
        bool remainingPellets = _logicalBoard.Cast<Cell>().Any(cell => cell is Pellet or SuperPellet);

        if (!remainingPellets)
        {
            StopLoop();
            IsGameOver = true;
            OnGameOver?.Invoke();
        }
    }
}