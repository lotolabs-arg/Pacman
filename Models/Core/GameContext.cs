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
    [ObservableProperty] private int _score = 0;
    
    [ObservableProperty] 
    [NotifyPropertyChangedFor(nameof(IsPlaying))]
    private bool _isPaused = false;
    
    [ObservableProperty] 
    [NotifyPropertyChangedFor(nameof(IsLost))]
    private bool _isWon = false;
    
    [ObservableProperty] 
    [NotifyPropertyChangedFor(nameof(IsPlaying))]
    [NotifyPropertyChangedFor(nameof(IsLost))] 
    private bool _isGameOver = false;
    
    [ObservableProperty] private Player? _playerr;

    public bool IsPlaying => !IsPaused && !IsGameOver;
    public bool IsLost => IsGameOver && !IsWon;

    public Cell[,] LogicalBoard { get; private set; }
    public List<Ghost> Ghosts { get; } = new();
    
    private readonly Dictionary<Ghost, (int X, int Y)> _ghostStartPositions = new();

    public event Action? OnGameOver;
    public event Action<Food, int, int>? OnFoodConsumed; 
    public event Action? OnEntitiesReset;

    public GameContext()
    {
        LogicalBoard = BoardFactory.CreateBoard(GameMap.Layout);
        int rows = LogicalBoard.GetLength(0);
        int cols = LogicalBoard.GetLength(1);

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < cols; x++)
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

    private void HandleFoodConsumed(int points) => Score += points;

    public void TogglePause() => IsPaused = !IsPaused;

    /// <summary>
    /// Avanza un turno lógico del juego.
    /// </summary>
    public void Update()
    {
        if (IsPaused || IsGameOver || Playerr == null) return;

        Playerr.Update(LogicalBoard);
        
        foreach (var ghost in Ghosts)
        {
            ghost.Update(LogicalBoard, Playerr!, Ghosts); 
        }
        
        CheckFoodCollisions();
        CheckGhostCollisions();
    }

    private void CheckFoodCollisions()
    {
        int x = Playerr!.X;
        int y = Playerr.Y;
        
        if (LogicalBoard[y, x] is Food food && !food.Eaten)
        {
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
    }

    private void CheckWinCondition()
    {
        bool remainingPellets = LogicalBoard.Cast<Cell>().Any(cell => cell is Pellet or SuperPellet);

        if (!remainingPellets)
        {
            IsWon = true;
            IsGameOver = true;
            OnGameOver?.Invoke();
        }
    }

    private void CheckGhostCollisions()
    {
        foreach (var ghost in Ghosts)
        {
            if (ghost.X == Playerr!.X && ghost.Y == Playerr.Y)
            {
                if (ghost.State is FrightenedState)
                {
                    Score += 200;
                    ghost.ChangeState(new EatenState());
                }
                else if (ghost.State is NormalState)
                {
                    Playerr!.Die();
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