using System;
using CommunityToolkit.Mvvm.ComponentModel;
using Pacman.Models.Enums;

namespace Pacman.Models.Board.Cells.Entities;

/// <summary>
/// Represents the player-controlled Pac-Man entity.
/// Encapsulates its own movement logic, life count, and collision reactions.
/// </summary>
public partial class Player : Entity
{
    [ObservableProperty] 
    private int _lives = 3;

    private Direction _currentDirection = Direction.None;
    private Direction _nextDirection = Direction.None;

    public Direction CurrentDirection
    {
        get => _currentDirection; 
        private set => _currentDirection = value;
    }

    public Direction NextDirection
    {
        get => _nextDirection;
        private set => _nextDirection = value;
    }

    private readonly int _startX;
    private readonly int _startY;

    public event Action? OnDied;
    public event Action? OnGameOver;

    public Player(int x, int y) : base(x, y)
    {
        _startX = x;
        _startY = y;
    }

    public void SetNextDirection(Direction direction)
    {
        NextDirection = direction;
    }

    /// <summary>
    /// Calculates and applies the next valid movement based on player input and board constraints.
    /// </summary>
    public void Update(Cell[,] logicalBoard)
    {
        int intendedX = X;
        int intendedY = Y;

        switch (NextDirection)
        {
            case Direction.Up: intendedY--; break;
            case Direction.Down: intendedY++; break;
            case Direction.Left: intendedX--; break;
            case Direction.Right: intendedX++; break;
        }

        if (NextDirection != Direction.None && IsValidMove(intendedX, intendedY, logicalBoard))
        {
            CurrentDirection = NextDirection;
            X = intendedX;
            Y = intendedY;
        }
        else if (CurrentDirection != Direction.None)
        {
            int currentX = X;
            int currentY = Y;

            switch (CurrentDirection)
            {
                case Direction.Up: currentY--; break;
                case Direction.Down: currentY++; break;
                case Direction.Left: currentX--; break;
                case Direction.Right: currentX++; break;
            }

            if (IsValidMove(currentX, currentY, logicalBoard))
            {
                X = currentX;
                Y = currentY;
            }
        }
    }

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
    /// Reduces lives and resets position. Triggers Game Over if lives reach 0.
    /// </summary>
    public void Die()
    {
        Lives--;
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

    private void ResetPosition()
    {
        X = _startX;
        Y = _startY;
        CurrentDirection = Direction.None;
        NextDirection = Direction.None;
    }
}