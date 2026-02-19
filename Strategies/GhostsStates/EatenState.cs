using System;
using System.Collections.Generic;
using Pacman.Models.Board.Cells;
using Pacman.Models.Board.Cells.Entities;
using Pacman.Models.Board.Cells.Entities.Ghosts;
using Pacman.Models.Board.Cells.Entities.Ghosts.Ghosts_AI;

namespace Pacman.Strategies.GhostsStates;

public class EatenState : BaseAI, IGhostState
{
    public void Update(Ghost ghost, Cell[,] logicalBoard, Player targetPlayer, List<Ghost> allGhosts)
    {
        int homeX = 14; 
        int homeY = 14;

        if (Math.Abs(ghost.X - homeX) <= 1 && Math.Abs(ghost.Y - homeY) <= 1)
        {
            ghost.ChangeState(new NormalState());
            return;
        }

        ExecuteMovement(ghost, logicalBoard, homeX, homeY);
    }

    public override void Move(Ghost ghost, Cell[,] logicalBoard, Player targetPlayer, List<Ghost> allGhosts) { }
}