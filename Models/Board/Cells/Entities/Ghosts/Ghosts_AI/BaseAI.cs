using System;
using System.Collections.Generic;
using Pacman.Models.Enums;
using Pacman.Strategies;
using Pacman.Strategies.GhostsStates;

namespace Pacman.Models.Board.Cells.Entities.Ghosts.Ghosts_AI;

public abstract class BaseAI : IMovementStrategy
{
    public abstract void Move(Ghost ghost, Cell[,] logicalBoard, Player targetPlayer, List<Ghost> allGhosts);

    /// <summary>
    /// Core method that calculates and applies movement towards a target (Target X, Y).
    /// </summary>
    protected static void ExecuteMovement(Ghost ghost, Cell[,] logicalBoard, int targetX, int targetY)
    {
        int gx = ghost.X;
        int gy = ghost.Y;

        var validMoves = new List<(Direction Dir, int X, int Y)>();

        if (gy > 0 && IsValidMove(ghost, logicalBoard[gy - 1, gx], Direction.Up) &&
            ghost.CurrentDirection != Direction.Down)
        {
            validMoves.Add((Direction.Up, gx, gy - 1));
        }

        if (gx > 0 && IsValidMove(ghost, logicalBoard[gy, gx - 1], Direction.Left) &&
            ghost.CurrentDirection != Direction.Right)
        {
            validMoves.Add((Direction.Left, gx - 1, gy));
        }

        if (gy < logicalBoard.GetLength(0) - 1 &&
            IsValidMove(ghost, logicalBoard[gy + 1, gx], Direction.Down) &&
            ghost.CurrentDirection != Direction.Up)
        {
            validMoves.Add((Direction.Down, gx, gy + 1));
        }

        if (gx < logicalBoard.GetLength(1) - 1 &&
            IsValidMove(ghost, logicalBoard[gy, gx + 1], Direction.Right) &&
            ghost.CurrentDirection != Direction.Left)
        {
            validMoves.Add((Direction.Right, gx + 1, gy));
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
    /// Helper para detectar si un fantasma está atrapado dentro de la casa.
    /// Basado en las coordenadas del mapa original.
    /// </summary>
    private static bool IsInHouse(Ghost ghost)
    {
        return ghost.Y >= 12 &&
               ghost.Y <= 16 &&
               ghost.X >= 11 &&
               ghost.X <= 18;
    }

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