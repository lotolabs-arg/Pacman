using System;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.Input;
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
    
    [ObservableProperty]
    private Direction _currentDirection = Direction.None;

    [ObservableProperty]
    private Direction _nextDirection = Direction.None;
    
    private GridItemViewModel? _playerVisual;
    private readonly DispatcherTimer _gameLoopTimer;
    
    private Cell[,] _logicalBoard;

    private const int TileSize = 16;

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
                IBrush color = GetColorForCell(cell);

                GridItemViewModel item = new GridItemViewModel(
                    x * TileSize,
                    y * TileSize,
                    TileSize,
                    TileSize,
                    color
                );

                if (cell is Player playerIn)
                {
                    Playerr =  playerIn;
                    _playerVisual = item;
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
    }

    /// <summary>
    /// Determines the visual color for each cell type.
    /// Used to render the static board layout.
    /// Private because it's only called from InitializeBoard.
    /// </summary>
    /// <param name="cell">The cell model to get the color for.</param>
    /// <returns>An IBrush color matching the cell type.</returns>
    private IBrush GetColorForCell(Cell cell)
    {
        return cell switch
        {
            Wall => Brushes.Blue,
            Pellet => Brushes.White,
            SuperPellet => Brushes.Yellow,
            Player => Brushes.Red,
            GhostGate => Brushes.HotPink,
            Empty => Brushes.Black,
            _ => Brushes.Black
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
}