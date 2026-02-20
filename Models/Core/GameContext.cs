using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using Pacman.Factories;
using Pacman.Models.Board;
using Pacman.Models.Board.Cells;
using Pacman.Models.Board.Cells.Entities;
using Pacman.Models.Board.Cells.Entities.Ghosts;
using Pacman.Models.Board.Cells.Food;
using Pacman.Models.Enums;
using Pacman.Strategies.GhostsStates;

namespace Pacman.Models.Core;

/// <summary>
/// Core Game Engine. Manages logical board state, entities, scoring, and win/loss conditions.
/// Acts as the single source of truth for the game rules, completely decoupled from the UI.
/// </summary>
public partial class GameContext : ObservableObject
{
    /// <summary>
    /// The player's current score.
    /// </summary>
    [ObservableProperty]
    private ushort _score;

    /// <summary>
    /// Indicates whether the game loop is currently paused.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsPlaying))]
    private bool _isPaused;

    /// <summary>
    /// Indicates whether the player has won the game by consuming all pellets.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsLost))]
    private bool _isWon;

    /// <summary>
    /// Indicates whether the game has ended, either by winning or losing all lives.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsPlaying))]
    [NotifyPropertyChangedFor(nameof(IsLost))]
    private bool _isGameOver;
    
    /// <summary>
    /// The player entity instance.
    /// </summary>
    [ObservableProperty]
    private Player? _playerr;

    /// <summary>
    /// Evaluates if the game is currently active (not paused and not over).
    /// </summary>
    public bool IsPlaying => !IsPaused && !IsGameOver;
    
    /// <summary>
    /// Evaluates if the game has been lost (game over condition met without winning).
    /// </summary>
    public bool IsLost => IsGameOver && !IsWon;

    private Cell[,] _logicalBoard;
    private List<Ghost> _ghosts = new();
    
    /// <summary>
    /// The 2D array representing the static layout and walkable areas of the map.
    /// </summary>
    public Cell[,] LogicalBoard
    {
        get => _logicalBoard;
        private set => _logicalBoard =  value;
    }

    /// <summary>
    /// A collection of all active ghost entities on the board.
    /// </summary>
    public List<Ghost> Ghosts
    {
        get => _ghosts;
        private set => _ghosts = value;
    }
    
    private readonly Dictionary<Ghost, (byte X, byte Y)> _ghostStartPositions = new();

    /// <summary>
    /// Event triggered when the game concludes (win or loss).
    /// </summary>
    public event Action? OnGameOver;
    
    /// <summary>
    /// Event triggered when a food item is consumed, providing the food instance and its coordinates.
    /// </summary>
    public event Action<Food, byte, byte>? OnFoodConsumed; 
    
    /// <summary>
    /// Event triggered when entities (player and ghosts) are reset to their starting positions after a life is lost.
    /// </summary>
    public event Action? OnEntitiesReset;

    /// <summary>
    /// Initializes a new instance of the <see cref="GameContext"/> class.
    /// Constructs the logical board from the static layout and wires up necessary entity events.
    /// </summary>
    public GameContext()
    {
        LogicalBoard = BoardFactory.CreateBoard(GameMap.Layout);
        byte rows = (byte) LogicalBoard.GetLength(0);
        byte cols = (byte) LogicalBoard.GetLength(1);

        for (byte y = 0; y < rows; y++)
        {
            for (byte x = 0; x < cols; x++)
            {
                Cell cell = LogicalBoard[y, x];
                if (cell is Player playerIn)
                {
                    Playerr = playerIn;
                    Playerr.OnGameOver += HandlePlayerGameOver;
                    Playerr.OnDied += ResetGhostsToStart;
                }
                else if (cell is Ghost ghostIn)
                {
                    Ghosts.Add(ghostIn);
                    _ghostStartPositions[ghostIn] = (x, y);
                }
                else if (cell is Food foodItem)
                {
                    foodItem.OnConsumed += HandleFoodConsumed;
                }
            }
        }
    }

    private void HandleFoodConsumed(ushort points)
    {
        Score += points;
    }

    /// <summary>
    /// Toggles the paused state of the game loop.
    /// </summary>
    public void TogglePause() => IsPaused = !IsPaused;

    /// <summary>
    /// Advances the logical state of the game by one tick.
    /// Handles movement updates for the player and ghosts, and resolves resulting collisions.
    /// </summary>
    public void Update()
    {
        if (IsPaused || IsGameOver || Playerr == null)
        {
            return;
        }

        Playerr.Update(LogicalBoard);
        
        CheckGhostCollisions();
        
        foreach (var ghost in Ghosts)
        {
            ghost.Update(LogicalBoard, Playerr!, Ghosts); 
        }
        
        CheckFoodCollisions();
        CheckGhostCollisions();
    }

    /// <summary>
    /// Validates if the player's current position intersects with consumable food.
    /// If ghosts are currently in a frightened state, SuperPellets are ignored and remain on the board.
    /// Also handles global state changes and triggers win conditions.
    /// </summary>
    private void CheckFoodCollisions()
    {
        byte x = Playerr!.X;
        byte y = Playerr.Y;

        if (LogicalBoard[y, x] is not Food food || food.Eaten)
        {
            return;
        }
        
        if (food is SuperPellet)
        {
            bool isAnyGhostFrightened = Ghosts.Any(g => g.State is FrightenedState);
            if (isAnyGhostFrightened)
            {
                return; 
            }
        }

        food.Consume();
        LogicalBoard[y, x] = new Empty(x, y);
        OnFoodConsumed?.Invoke(food, x, y); 
            
        if (food is SuperPellet)
        {
            foreach (var ghost in Ghosts)
            {
                if (ghost.State is NormalState)
                {
                    ghost.ChangeState(new FrightenedState());
                }
            }
        }

        if (food is Pellet or SuperPellet)
        {
            CheckWinCondition();
        }
    }
    
    /// <summary>
    /// Scans the logical board to determine if any consumable pellets remain.
    /// Triggers the win condition if the board is cleared.
    /// </summary>
    private void CheckWinCondition()
    {
        bool remainingPellets = LogicalBoard.Cast<Cell>().Any(cell => cell is Pellet or SuperPellet);

        if (remainingPellets)
        {
            return;
        }
        
        IsWon = true;
        IsGameOver = true;
        OnGameOver?.Invoke();
    }

    /// <summary>
    /// Validates if the player intersects with any ghost entity.
    /// Determines the outcome based on the ghost's current state (Player dies vs. Ghost is eaten).
    /// </summary>
    private void CheckGhostCollisions()
    {
        foreach (var ghost in Ghosts)
        {
            if (ghost.X == Playerr!.X && ghost.Y == Playerr.Y)
            {
                switch (ghost.State)
                {
                    case FrightenedState:
                        Score += 200;
                        ghost.ChangeState(new EatenState());
                        break;
                    case NormalState:
                        Playerr!.Die();
                        break;
                }
            }
        }
    }
    
    private void HandlePlayerGameOver()
    {
        IsWon = false;
        IsGameOver = true;
        OnGameOver?.Invoke();
    }

    /// <summary>
    /// Resets all ghosts to their original spawn coordinates and normalizes their behavior state.
    /// </summary>
    private void ResetGhostsToStart()
    {
        foreach (var ghost in Ghosts)
        {
            if (_ghostStartPositions.TryGetValue(ghost, out var startPos))
            {
                ghost.X = startPos.X;
                ghost.Y = startPos.Y;
                ghost.CurrentDirection = Direction.None;
            }
            
            ghost.ChangeState(new NormalState());
        }

        OnEntitiesReset?.Invoke();
    }
}