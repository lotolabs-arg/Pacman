using System;
using System.Collections.Generic;
using Pacman.Models.Board.Cells;
using Pacman.Models.Board.Cells.Entities;
using Pacman.Models.Board.Cells.Entities.Ghosts;
using Pacman.Models.Board.Cells.Entities.Ghosts.Ghosts_AI;

namespace Pacman.Strategies.GhostsStates;

public class FrightenedState : BaseAI, IGhostState
{
    private int _ticks = 0;
    private const int Duration = 50;
    private static readonly Random Rnd = new();

    public void Update(Ghost ghost, Cell[,] logicalBoard, Player targetPlayer, List<Ghost> allGhosts)
    {
        _ticks++;
        if (_ticks >= Duration)
        {
            ghost.ChangeState(new NormalState());
            return;
        }

        // Movimiento errático: escoge un destino aleatorio
        ExecuteMovement(ghost, logicalBoard, Rnd.Next(0, 28), Rnd.Next(0, 31));
    }

    public override void Move(Ghost ghost, Cell[,] logicalBoard, Player targetPlayer, List<Ghost> allGhosts) { }
}