using System;
using CommunityToolkit.Mvvm.ComponentModel;
using Pacman.Models.Enums;

namespace Pacman.Models.Board.Cells.Entities;

/// <summary>
/// Represents the player-controlled Pac-Man entity.
/// Handles life management, position tracking, and buffered input movement logic.
/// </summary>
public partial class Player : Entity
{
    /// <summary>
    /// The number of lives the player currently has remaining.
    /// </summary>
    [ObservableProperty] private byte _lives = 3;

    private Direction _currentDirection = Direction.None;
    private Direction _nextDirection = Direction.None;

    /// <summary>
    /// Gets the direction the player is currently moving.
    /// </summary>
    public Direction CurrentDirection
    {
        get => _currentDirection;
        private set => _currentDirection = value;
    }

    /// <summary>
    /// Gets the buffered next direction requested by the user.
    /// </summary>
    public Direction NextDirection
    {
        get => _nextDirection;
        private set => _nextDirection = value;
    }

    private readonly byte _startX;
    private readonly byte _startY;

    /// <summary>
    /// Triggered when the player loses a life but has remaining lives to continue playing.
    /// </summary>
    public event Action? OnDied;
    
    /// <summary>
    /// Triggered when the player loses their final life, resulting in a game over state.
    /// </summary>
    public event Action? OnGameOver;

    /// <summary>
    /// Initializes a new instance of the <see cref="Player"/> class and stores the starting coordinates for respawning.
    /// </summary>
    /// <param name="x">The initial X coordinate.</param>
    /// <param name="y">The initial Y coordinate.</param>
    public Player(byte x, byte y) : base(x, y)
    {
        _startX = x;
        _startY = y;
    }

    /// <summary>
    /// Buffers the next intended movement direction received from user input.
    /// </summary>
    /// <param name="direction">The direction the player wants to turn towards.</param>
    public void SetNextDirection(Direction direction)
    {
        NextDirection = direction;
    }

    /// <summary>
    /// Attempts to move the player based on buffered input. 
    /// If the buffered next direction is blocked by a wall, it falls back to continuing in the current direction.
    /// </summary>
    /// <param name="logicalBoard">The current layout of the game board.</param>
    public void Update(Cell[,] logicalBoard)
    {
        byte intendedX = X;
        byte intendedY = Y;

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

        if (NextDirection != Direction.None && IsValidMove(intendedX, intendedY, logicalBoard))
        {
            CurrentDirection = NextDirection;
            X = intendedX;
            Y = intendedY;
        }
        else if (CurrentDirection != Direction.None)
        {
            byte currentX = X;
            byte currentY = Y;

            switch (CurrentDirection)
            {
                case Direction.Up: 
                    currentY--; break;
                case Direction.Down:
                    currentY++; break;
                case Direction.Left:
                    currentX--;
                    break;
                case Direction.Right:
                    currentX++; 
                    break;
            }

            if (IsValidMove(currentX, currentY, logicalBoard))
            {
                X = currentX;
                Y = currentY;
            }
        }
    }

    /// <summary>
    /// Validates whether a specific coordinate pair is within board limits and can be walked on by the player.
    /// </summary>
    /// <param name="targetX">The X coordinate to check.</param>
    /// <param name="targetY">The Y coordinate to check.</param>
    /// <param name="logicalBoard">The current layout of the game board.</param>
    /// <returns>True if the move is valid; otherwise, false.</returns>
    private bool IsValidMove(int targetX, int targetY, Cell[,] logicalBoard)
    {
        if (targetY < 0 || targetY >= logicalBoard.GetLength(0) ||
            targetX < 0 || targetX >= logicalBoard.GetLength(1))
        {
            return false;
        }

        return logicalBoard[targetY, targetX].IsPacmanWalkable;
    }

    /// <summary>
    /// Handles the logic for when the player is caught by a ghost.
    /// Decrements lives and triggers the appropriate state events.
    /// </summary>
    public void Die()
    {
        if (Lives > 0) Lives--;

        if (Lives <= 0)
        {
            OnGameOver?.Invoke();
        }
        else
        {
            ResetPosition();
            OnDied?.Invoke();
        }
    }

    /// <summary>
    /// Resets the player to their initial starting position and clears movement directions.
    /// Automatically called after losing a life.
    /// </summary>
    private void ResetPosition()
    {
        X = _startX;
        Y = _startY;
        CurrentDirection = Direction.None;
        NextDirection = Direction.None;
    }
}