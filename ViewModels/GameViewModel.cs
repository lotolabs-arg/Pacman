using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using Pacman.Models.Board.Cells;
using Pacman.Models.Board.Cells.Entities;
using Pacman.Models.Board.Cells.Entities.Ghosts;
using Pacman.Models.Board.Cells.Food;
using Pacman.Models.Core;
using Pacman.Models.Enums;
using Pacman.Strategies.GhostsStates;

namespace Pacman.ViewModels;

/// <summary>
/// Visual projection of the GameContext. 
/// Responsible ONLY for rendering the board items and animation frames.
/// </summary>
public partial class GameViewModel : ObservableObject
{
    public GameContext Context { get; }

    [ObservableProperty] 
    private ObservableCollection<GridItemViewModel> _boardItems;
    
    private GridItemViewModel? _playerVisual;
    private readonly Dictionary<Ghost, GridItemViewModel> _ghostVisuals = new();
    private readonly DispatcherTimer _gameLoopTimer;

    private int _pacmanAnimationFrame = 1;
    private bool _pacmanAnimationForward = true;
    private const int TileSize = 16;

    public GameViewModel()
    {
        Context = new GameContext();
        BoardItems = new ObservableCollection<GridItemViewModel>();
        
        InitializeVisuals();

        Context.OnFoodConsumed += HandleVisualFoodConsumed;
        Context.OnEntitiesReset += SyncEntitiesVisuals;
        Context.OnGameOver += () => StopLoop();

        _gameLoopTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(150) };
        _gameLoopTimer.Tick += GameLoopTick;
        _gameLoopTimer.Start();
    }

    public void StopLoop() => _gameLoopTimer.Stop();

    private void InitializeVisuals()
    {
        var logicalBoard = Context.LogicalBoard;
        int rows = logicalBoard.GetLength(0);
        int cols = logicalBoard.GetLength(1);

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < cols; x++)
            {
                Cell cell = logicalBoard[y, x];
                Bitmap? sprite = GetSpriteForCell(cell);
                int zIndex = GetZIndexForCell(cell);

                GridItemViewModel item = new GridItemViewModel(
                    x * TileSize, y * TileSize, TileSize, TileSize, sprite, zIndex);

                if (cell is Player)
                {
                    _playerVisual = item;
                }
                else if (cell is Ghost ghostIn)
                {
                    _ghostVisuals.Add(ghostIn, item);
                }

                BoardItems.Add(item);
            }
        }
    }

    private void GameLoopTick(object? sender, EventArgs e)
    {
        Context.Update(); 
        
        SyncEntitiesVisuals(); 
        UpdatePlayerSprite(); 
    }

    private void HandleVisualFoodConsumed(Food food, int x, int y)
    {
        var foodVisual = BoardItems.FirstOrDefault(item => 
            item.X == x * TileSize && item.Y == y * TileSize && item.ZIndex == 1); 

        if (foodVisual != null)
        {
            BoardItems.Remove(foodVisual);
        }
    }

    private void UpdatePlayerSprite()
    {
        if (_playerVisual == null || Context.Playerr == null)
        {
            return;
        }

        string folder = Context.Playerr.CurrentDirection switch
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
            if (_pacmanAnimationFrame >= 3)
            {
                _pacmanAnimationForward = false;
            }
        }
        else
        {
            _pacmanAnimationFrame--;
            if (_pacmanAnimationFrame <= 1)
            {
                _pacmanAnimationForward = true;
            }
        }

        _playerVisual.Sprite = Helpers.ImageHelper.LoadFromAssets($"{folder}/{_pacmanAnimationFrame}.png");
    }

    private Bitmap? GetSpriteForCell(Cell cell)
    {
        return cell switch
        {
            Pellet => Helpers.ImageHelper.LoadFromAssets("other/pellet.png"),
            SuperPellet => Helpers.ImageHelper.LoadFromAssets("other/super-pellet.png"),
            Player => Helpers.ImageHelper.LoadFromAssets("pacman-right/1.png"),
            Ghost g => Helpers.ImageHelper.LoadFromAssets($"ghosts/{g.Name.ToLower()}/{g.Name.ToLower()}-right.png"),
            
            _ => null
        };
    }

    private int GetZIndexForCell(Cell cell)
    {
        return cell switch
        {
            Player => 3, 
            Ghost => 2, 
            SuperPellet => 1, 
            Pellet => 1, 
            _ => 0
        };
    }

    /// <summary>
    /// Enruta el teclado de la vista directo al motor.
    /// </summary>
    public void SetDirectionFromInput(string keyName)
    {
        if (Context.Playerr == null)
        {
            return;
        }
        
        Direction dir = keyName switch
        {
            "UP" or "W" => Direction.Up,
            "DOWN" or "S" => Direction.Down,
            "LEFT" or "A" => Direction.Left,
            "RIGHT" or "D" => Direction.Right,
            _ => Context.Playerr.NextDirection 
        };
        Context.Playerr.SetNextDirection(dir);
    }
    
    private void SyncEntitiesVisuals()
    {
        if (_playerVisual != null && Context.Playerr != null)
        {
            _playerVisual.X = Context.Playerr.X * TileSize;
            _playerVisual.Y = Context.Playerr.Y * TileSize;
        }

        foreach (var ghost in Context.Ghosts)
        {
            if (_ghostVisuals.TryGetValue(ghost, out var visual))
            {
                visual.X = ghost.X * TileSize;
                visual.Y = ghost.Y * TileSize;

                string spritePath = "";

                if (ghost.State is FrightenedState)
                {
                    spritePath = "ghosts/blue_ghost.png";
                }
                else if (ghost.State is EatenState)
                {
                    string dirString = ghost.CurrentDirection switch
                    {
                        Direction.Up => "up",
                        Direction.Down => "down",
                        Direction.Left => "left",
                        Direction.Right => "right",
                        _ => "right"
                    };
                    spritePath = $"ghosts/eyes/eyes-{dirString}.png";
                }
                else
                {
                    string dirString = ghost.CurrentDirection switch
                    {
                        Direction.Up => "up",
                        Direction.Down => "down",
                        Direction.Left => "left",
                        Direction.Right => "right",
                        _ => "right"
                    };
                    spritePath = $"ghosts/{ghost.Name.ToLower()}/{ghost.Name.ToLower()}-{dirString}.png";
                }

                visual.Sprite = Helpers.ImageHelper.LoadFromAssets(spritePath);            }
        }
    }
}