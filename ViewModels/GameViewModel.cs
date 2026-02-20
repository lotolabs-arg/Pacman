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
/// Visual projection of the <see cref="GameContext"/>. 
/// Responsible strictly for rendering board items, handling the UI game loop, and managing animation frames.
/// </summary>
public partial class GameViewModel : ObservableObject
{
    [ObservableProperty] 
    private ObservableCollection<GridItemViewModel> _boardItems;
    
    private readonly Dictionary<Ghost, GridItemViewModel> _ghostVisuals = new();
    private readonly DispatcherTimer _gameLoopTimer;
    private const int TileSize = 16;
    
    private GameContext _context;
    private GridItemViewModel? _playerVisual;
    private int _pacmanAnimationFrame = 1;
    private bool _pacmanAnimationForward = true;

    /// <summary>
    /// The core logical engine instance this ViewModel observes and renders.
    /// </summary>
    public GameContext Context
    {
        get => _context;
        private set => _context = value;
    }

    private GridItemViewModel? PlayerVisual {
        get => _playerVisual;
        set => _playerVisual = value;
    }

    private int PacmanAnimationFrame
    {
        get => _pacmanAnimationFrame;
        set => _pacmanAnimationFrame = value;
    }

    private bool PacmanAnimationForward
    {
        get => _pacmanAnimationForward;
        set => _pacmanAnimationForward = value;
    }

    /// <summary>
    /// Initializes the rendering engine, subscribes to logical game events, and starts the visual update loop.
    /// </summary>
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

    /// <summary>
    /// Halts the visual rendering loop. Usually called upon game over or pausing.
    /// </summary>
    public void StopLoop()
    {
        _gameLoopTimer.Stop();
    }

    /// <summary>
    /// Generates the initial visual representation of the logical board.
    /// Maps each logical cell and entity to a <see cref="GridItemViewModel"/>.
    /// </summary>
    private void InitializeVisuals()
    {
        var logicalBoard = Context.LogicalBoard;
        byte rows = (byte) logicalBoard.GetLength(0);
        byte cols = (byte) logicalBoard.GetLength(1);

        for (byte y = 0; y < rows; y++)
        {
            for (byte x = 0; x < cols; x++)
            {
                Cell cell = logicalBoard[y, x];
                Bitmap? sprite = GetSpriteForCell(cell);
                byte zIndex = (byte) GetZIndexForCell(cell);

                GridItemViewModel item = new GridItemViewModel(
                    (short) (x * TileSize), (short) (y * TileSize), TileSize, TileSize, sprite, zIndex);

                if (cell is Player)
                {
                    PlayerVisual = item;
                }
                else if (cell is Ghost ghostIn)
                {
                    _ghostVisuals.Add(ghostIn, item);
                }

                BoardItems.Add(item);
            }
        }
    }

    /// <summary>
    /// Advances both the logical game state and synchronizes the visual UI components on each timer tick.
    /// </summary>
    private void GameLoopTick(object? sender, EventArgs e)
    {
        Context.Update(); 
        
        SyncEntitiesVisuals(); 
        UpdatePlayerSprite(); 
    }

    /// <summary>
    /// Locates and removes the visual sprite of a consumed food item from the UI canvas.
    /// </summary>
    /// <param name="food">The logical food instance consumed.</param>
    /// <param name="x">The grid X coordinate.</param>
    /// <param name="y">The grid Y coordinate.</param>
    private void HandleVisualFoodConsumed(Food food, byte x, byte y)
    {
        var foodVisual = BoardItems.FirstOrDefault(item => 
            item.X == x * TileSize && item.Y == y * TileSize && item.ZIndex == 1); 

        if (foodVisual != null)
        {
            BoardItems.Remove(foodVisual);
        }
    }

    /// <summary>
    /// Alternates the player's sprite frames to create a chomping animation based on current direction.
    /// </summary>
    private void UpdatePlayerSprite()
    {
        if (PlayerVisual == null || Context.Playerr == null)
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

        if (PacmanAnimationForward)
        {
            PacmanAnimationFrame++;
            if (PacmanAnimationFrame >= 3)
            {
                PacmanAnimationForward = false;
            }
        }
        else
        {
            PacmanAnimationFrame--;
            if (PacmanAnimationFrame <= 1)
            {
                PacmanAnimationForward = true;
            }
        }

        PlayerVisual.Sprite = Helpers.ImageHelper.LoadFromAssets($"{folder}/{PacmanAnimationFrame}.png");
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
    /// Routes standard keyboard input strings directly into the logical player's movement buffer.
    /// </summary>
    /// <param name="keyName">The mapped key string (e.g., "UP", "W").</param>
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
    
    /// <summary>
    /// Translates logical grid coordinates of moving entities (Player, Ghosts) into pixel coordinates on the UI canvas.
    /// Also updates ghost sprites based on their current logical state (e.g., Frightened, Eaten).
    /// </summary>
    private void SyncEntitiesVisuals()
    {
        if (PlayerVisual != null && Context.Playerr != null)
        {
            PlayerVisual.X = (short)(Context.Playerr.X * TileSize);
            PlayerVisual.Y = (short)(Context.Playerr.Y * TileSize);
        }

        foreach (var ghost in Context.Ghosts)
        {
            if (!_ghostVisuals.TryGetValue(ghost, out var visual))
            {
                continue;
            }
            visual.X = (short)(ghost.X * TileSize);
            visual.Y = (short)(ghost.Y * TileSize);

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

            visual.Sprite = Helpers.ImageHelper.LoadFromAssets(spritePath);
        }
    }
}