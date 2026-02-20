using System;
using System.Collections.Generic;
using Pacman.Models.Enums;
using Pacman.Strategies;
using Pacman.Strategies.GhostsStates;

namespace Pacman.Models.Board.Cells.Entities.Ghosts.Ghosts_AI;

/// <summary>
/// Provides the foundational pathfinding and movement logic for all ghost AI strategies.
/// </summary>
public abstract class BaseAI : IMovementStrategy
{
    /// <summary>
    /// Determines the next move for the ghost based on its specific AI personality.
    /// </summary>
    /// <param name="ghost">The ghost entity executing the movement.</param>
    /// <param name="logicalBoard">The current state of the game board.</param>
    /// <param name="targetPlayer">The player entity to track or avoid.</param>
    /// <param name="allGhosts">A list of all ghosts on the board, used for complex AI calculations (e.g., Inky).</param>
    public abstract void Move(Ghost ghost, Cell[,] logicalBoard, Player targetPlayer, List<Ghost> allGhosts);

    /// <summary>
    /// Calculates the shortest path to a specific target tile using straight-line (Euclidean) distance 
    /// and applies the best valid movement direction. Prevents the ghost from reversing its current direction.
    /// </summary>
    /// <param name="ghost">The ghost entity executing the movement.</param>
    /// <param name="logicalBoard">The current state of the game board.</param>
    /// <param name="targetX">The X coordinate of the target destination.</param>
    /// <param name="targetY">The Y coordinate of the target destination.</param>
    protected static void ExecuteMovement(Ghost ghost, Cell[,] logicalBoard, byte targetX, byte targetY)
    {
        byte gx = ghost.X;
        byte gy = ghost.Y;

        var validMoves = new List<(Direction Dir, byte X, byte Y)>();

        if (gy > 0 && IsValidMove(ghost, logicalBoard[gy - 1, gx], Direction.Up) &&
            ghost.CurrentDirection != Direction.Down)
        {
            validMoves.Add((Direction.Up, gx, (byte)(gy - 1)));
        }

        if (gx > 0 && 
            IsValidMove(ghost, logicalBoard[gy, gx - 1], Direction.Left) &&
            ghost.CurrentDirection != Direction.Right)
        {
            validMoves.Add((Direction.Left, (byte)(gx - 1), gy));
        }

        if (gy < logicalBoard.GetLength(0) - 1 &&
            IsValidMove(ghost, logicalBoard[gy + 1, gx], Direction.Down) &&
            ghost.CurrentDirection != Direction.Up)
        {
            validMoves.Add((Direction.Down, gx, (byte)(gy + 1)));
        }

        if (gx < logicalBoard.GetLength(1) - 1 &&
            IsValidMove(ghost, logicalBoard[gy, gx + 1], Direction.Right) &&
            ghost.CurrentDirection != Direction.Left)
        {
            validMoves.Add((Direction.Right, (byte)(gx + 1), gy));
        }

        if (validMoves.Count == 0)
        {
            ReverseDirection(ghost);
            return;
        }

        Direction bestDirection = ghost.CurrentDirection;
        double minDistance = double.MaxValue;

        foreach (var move in validMoves)
        {
            double distance = Math.Pow(move.X - targetX, 2) + Math.Pow(move.Y - targetY, 2);

            if (distance < minDistance)
            {
                minDistance = distance;
                bestDirection = move.Dir;
            }
        }

        ghost.CurrentDirection = bestDirection;
        ApplyMovement(ghost, bestDirection);
    }

    /// <summary>
    /// Checks if the ghost is currently inside the central spawn area (the ghost house).
    /// </summary>
    /// <param name="ghost">The ghost to check.</param>
    /// <returns>True if the ghost is within the house boundaries; otherwise, false.</returns>
    private static bool IsInHouse(Ghost ghost)
    {
        return ghost.Y >= 12 &&
               ghost.Y <= 16 &&
               ghost.X >= 11 &&
               ghost.X <= 18;
    }

    /// <summary>
    /// Validates if a target cell can be walked on by a ghost. 
    /// Enforces the rule that ghosts cannot move down into a GhostGate unless they are in an EatenState returning home.
    /// </summary>
    /// <param name="ghost">The ghost attempting to move.</param>
    /// <param name="cell">The target cell to validate.</param>
    /// <param name="intendedDirection">The direction the ghost intends to travel to reach the cell.</param>
    /// <returns>True if the move is legal; otherwise, false.</returns>
    private static bool IsValidMove(Ghost ghost, Cell cell, Direction intendedDirection)
    {
        if (!cell.IsGhostWalkable)
        {
            return false;
        }
        
        bool isEaten = ghost.State is EatenState;
        if (cell is GhostGate && intendedDirection == Direction.Down && !isEaten)
        {
            return false;
        }
        
        return true;
    }

    private static void ReverseDirection(Ghost ghost)
    {
        Direction nextDir = ghost.CurrentDirection switch
        {
            Direction.Up => Direction.Down,
            Direction.Down => Direction.Up,
            Direction.Left => Direction.Right,
            Direction.Right => Direction.Left,
            _ => Direction.None
        };
        ghost.CurrentDirection = nextDir;
        ApplyMovement(ghost, nextDir);
    }

    private static void ApplyMovement(Ghost ghost, Direction dir)
    {
        switch (dir)
        {
            case Direction.Up:
                ghost.Y--;
                break;
            case Direction.Down:
                ghost.Y++;
                break;
            case Direction.Left:
                ghost.X--;
                break;
            case Direction.Right:
                ghost.X++;
                break;
        }
    }

    /// <summary>
    /// Evaluates if a ghost is trapped in the spawn house and forces its movement towards the exit if so.
    /// </summary>
    /// <param name="ghost">The ghost to evaluate.</param>
    /// <param name="logicalBoard">The current state of the game board.</param>
    /// <returns>True if the ghost was in the house and its movement was overridden; otherwise, false.</returns>
    protected static bool CheckHouse(Ghost ghost, Cell[,] logicalBoard)
    {
        if (IsInHouse(ghost))
        {
            ExecuteMovement(ghost, logicalBoard, 15, 11);
            return true; 
        }
        return false;
    }
}