using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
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
    [ObservableProperty] private uint _score;

    /// <summary>
    /// Indicates whether the game loop is currently paused.
    /// </summary>
    [ObservableProperty] [NotifyPropertyChangedFor(nameof(IsPlaying))]
    private bool _isPaused;

    /// <summary>
    /// Indicates whether the player has won the game by consuming all pellets.
    /// </summary>
    [ObservableProperty] [NotifyPropertyChangedFor(nameof(IsLost))]
    private bool _isWon;

    /// <summary>
    /// Indicates whether the game has ended, either by winning or losing all lives.
    /// </summary>
    [ObservableProperty] [NotifyPropertyChangedFor(nameof(IsPlaying))] [NotifyPropertyChangedFor(nameof(IsLost))]
    private bool _isGameOver;

    /// <summary>
    /// The player entity instance.
    /// </summary>
    [ObservableProperty] private Player? _playerr;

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
        private set => _logicalBoard = value;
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
    /// Event triggered when a new cell (fruit or respawned food) is placed on the logical board.
    /// </summary>
    public event Action<Cell, byte, byte>? OnCellSpawned;

    /// <summary>
    /// Triggered when the player consumes a ghost that is currently in the frightened state.
    /// </summary>
    public event Action? OnGhostEaten;

    /// <summary>
    /// Triggered the first time Pacman consumes a pellet after a period of silence.
    /// Signals that a continuous pellet-eating streak has begun and audio looping should start.
    /// </summary>
    public event Action? OnPelletStreakStarted;

    /// <summary>
    /// Triggered when Pacman has not consumed a pellet for at least <see cref="PelletStreakTimeoutMs"/> milliseconds.
    /// Signals that the pellet-eating streak has ended and audio looping should stop.
    /// </summary>
    public event Action? OnPelletStreakEnded;

    /// <summary>
    /// The number of milliseconds without a pellet consumption before the streak is considered ended.
    /// Set to match the game loop tick interval (150 ms) plus a small tolerance buffer.
    /// </summary>
    private const int PelletStreakTimeoutMs = 400;

    private Timer? _pelletStreakTimer;
    private bool _isPelletStreakActive;

    private bool IsPelletStreakActive
    {
        get => _isPelletStreakActive;
        set => _isPelletStreakActive = value;
    }

    private uint _lastCherryScore;
    private uint _lastAppleScore;
    private bool _cherryActive;
    private bool _appleActive;

    private uint LastCherryScore
    {
        get => _lastCherryScore;
        set => _lastCherryScore = value;
    }

    private uint LastAppleScore
    {
        get => _lastAppleScore;
        set => _lastAppleScore = value;
    }

    private bool CherryActive
    {
        get => _cherryActive;
        set => _cherryActive = value;
    }

    private bool AppleActive
    {
        get => _appleActive;
        set => _appleActive = value;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="GameContext"/> class.
    /// Constructs the logical board from the static layout and wires up necessary entity events.
    /// </summary>
    public GameContext()
    {
        LogicalBoard = BoardFactory.CreateBoard(GameMap.Layout);
        byte rows = (byte)LogicalBoard.GetLength(0);
        byte cols = (byte)LogicalBoard.GetLength(1);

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
        if (IsPaused || IsGameOver || Playerr is null)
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

        if (food is Pellet)
        {
            HandlePelletStreakTick();
        }

        switch (food)
        {
            case Cherry:
            {
                CherryActive = false;

                if (Playerr!.Lives < 3)
                {
                    Playerr.Lives++;
                }

                uint scoreMod = Score % 10000;
                if (scoreMod >= 7000 && scoreMod <= 9000)
                {
                    RespawnFood<Pellet>();
                }

                break;
            }
            case Apple:
            {
                AppleActive = false;

                RespawnFood<SuperPellet>();

                uint miles = Score / 1000;
                uint centenas = Score % 1000;
                if (miles > 0 && miles % 3 == 0 && centenas >= 300 && centenas <= 700)
                {
                    Playerr!.Lives = 3;
                }

                break;
            }
            case SuperPellet:
            {
                foreach (var ghost in Ghosts)
                {
                    if (ghost.State is NormalState)
                    {
                        ghost.ChangeState(new FrightenedState());
                    }
                }

                break;
            }
        }

        if (food is Pellet or SuperPellet)
        {
            CheckWinCondition();
        }
    }

    /// <summary>
    /// Manages the pellet streak state machine.
    /// On the first pellet of a new streak, fires <see cref="OnPelletStreakStarted"/> and arms the
    /// timeout timer. On each subsequent pellet, resets the timer to extend the streak window.
    /// When the timer eventually fires without a new pellet, it triggers <see cref="OnPelletStreakEnded"/>.
    /// </summary>
    private void HandlePelletStreakTick()
    {
        if (!IsPelletStreakActive)
        {
            IsPelletStreakActive = true;
            OnPelletStreakStarted?.Invoke();
        }

        _pelletStreakTimer?.Dispose();
        _pelletStreakTimer = new Timer(_ =>
        {
            IsPelletStreakActive = false;
            _pelletStreakTimer?.Dispose();
            _pelletStreakTimer = null;
            OnPelletStreakEnded?.Invoke();
        }, null, PelletStreakTimeoutMs, Timeout.Infinite);
    }

    /// <summary>
    /// Forces the pellet streak to end immediately, firing <see cref="OnPelletStreakEnded"/> if active.
    /// Called when the player dies or the game ends to prevent dangling loops.
    /// </summary>
    private void ForceEndPelletStreak()
    {
        if (!IsPelletStreakActive)
        {
            return;
        }

        _pelletStreakTimer?.Dispose();
        _pelletStreakTimer = null;
        IsPelletStreakActive = false;
        OnPelletStreakEnded?.Invoke();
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
                        OnGhostEaten?.Invoke();
                        break;

                    case NormalState:
                        Playerr!.Die();
                        break;
                }
            }
        }
    }

    /// <summary>
    /// Evaluates the current score to determine if a new Cherry or Apple should be spawned.
    /// </summary>
    private void CheckFruitSpawns()
    {
        if (Score / 1000 > LastCherryScore / 1000)
        {
            LastCherryScore = Score;
            if (!CherryActive)
            {
                SpawnFruit((x, y) => new Cherry(x, y), ref _cherryActive);
            }
        }

        if (Score / 3000 > LastAppleScore / 3000)
        {
            LastAppleScore = Score;
            if (!AppleActive)
            {
                SpawnFruit((x, y) => new Apple(x, y), ref _appleActive);
            }
        }
    }

    /// <summary>
    /// Locates a random empty cell on the logical board to spawn the specified fruit entity.
    /// Explicitly excludes the ghost house coordinates to prevent unreachable fruits,
    /// while allowing spawns in empty walkable areas like tunnels.
    /// </summary>
    /// <param name="fruitFactory">A delegate that takes the generated X and Y grid coordinates and instantiates the specific <see cref="Food"/> entity to spawn (e.g., Cherry or Apple).</param>
    /// <param name="activeFlag">A reference to the boolean state tracking whether this specific fruit type is currently active on the board. It is set to <c>true</c> upon successful spawning.</param>
    private void SpawnFruit(Func<byte, byte, Food> fruitFactory, ref bool activeFlag)
    {
        var emptyCells = new List<(byte X, byte Y)>();
        byte rows = (byte)LogicalBoard.GetLength(0);
        byte cols = (byte)LogicalBoard.GetLength(1);

        byte ghostHouseMinX = 11;
        byte ghostHouseMaxX = 18;
        byte ghostHouseMinY = 12;
        byte ghostHouseMaxY = 16;

        for (byte y = 0; y < rows; y++)
        {
            for (byte x = 0; x < cols; x++)
            {
                if (LogicalBoard[y, x] is Empty)
                {
                    bool isInsideGhostHouse = x >= ghostHouseMinX && x <= ghostHouseMaxX &&
                                              y >= ghostHouseMinY && y <= ghostHouseMaxY;

                    if (!isInsideGhostHouse)
                    {
                        emptyCells.Add((x, y));
                    }
                }
            }
        }

        if (emptyCells.Count > 0)
        {
            var random = new Random();
            var (x, y) = emptyCells[random.Next(emptyCells.Count)];
            var fruit = fruitFactory(x, y);

            fruit.OnConsumed += HandleFoodConsumed;
            LogicalBoard[y, x] = fruit;
            activeFlag = true;

            OnCellSpawned?.Invoke(fruit, x, y);
        }
    }

    /// <summary>
    /// Uses a clean reference board to determine original food positions and respawns them on the current board.
    /// </summary>
    private void RespawnFood<T>() where T : Food
    {
        var referenceBoard = BoardFactory.CreateBoard(GameMap.Layout);
        byte rows = (byte)LogicalBoard.GetLength(0);
        byte cols = (byte)LogicalBoard.GetLength(1);

        for (byte y = 0; y < rows; y++)
        {
            for (byte x = 0; x < cols; x++)
            {
                if (referenceBoard[y, x] is T && LogicalBoard[y, x] is Empty)
                {
                    Food newFood = typeof(T) == typeof(Pellet) ? new Pellet(x, y) : new SuperPellet(x, y);
                    newFood.OnConsumed += HandleFoodConsumed;
                    LogicalBoard[y, x] = newFood;

                    OnCellSpawned?.Invoke(newFood, x, y);
                }
            }
        }
    }

    private void HandlePlayerGameOver()
    {
        ForceEndPelletStreak();
        IsWon = false;
        IsGameOver = true;
        OnGameOver?.Invoke();
    }

    private void HandleFoodConsumed(uint points)
    {
        Score += points;
        CheckFruitSpawns();
    }

    /// <summary>
    /// Resets all ghosts to their original spawn coordinates and normalizes their behavior state.
    /// Also forces the pellet streak to end to prevent a dangling audio loop after death.
    /// </summary>
    private void ResetGhostsToStart()
    {
        ForceEndPelletStreak();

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
