using System.Collections.Generic;
using Pacman.Models.Enums;
using Pacman.Strategies;
using Pacman.Strategies.GhostsStates;

namespace Pacman.Models.Board.Cells.Entities.Ghosts;

/// <summary>
/// Represents a Ghost entity on the board. 
/// Utilizes the Strategy pattern to decouple its movement logic from the main game loop.
/// </summary>
public partial class Ghost : Entity
{
    private string _name;
    private Direction _currentDirection;
    private IMovementStrategy _movementStrategy;
    private IGhostState _state;
    private IMovementStrategy _defaultStrategy;
    
    public string Name
    {
        get => _name; 
        private set => _name = value;
    }

    public Direction CurrentDirection
    {
        get => _currentDirection;
        set =>  _currentDirection = value;
    }

    public IGhostState State
    {
        get => _state;
        private set => _state = value;
    }

    public IMovementStrategy DefaultStrategy
    {
        get => _defaultStrategy;
        private set => _defaultStrategy = value;
    }

    /// <summary>
    /// The current AI movement strategy assigned to this ghost. 
    /// Can be swapped dynamically to change the ghost's personality/behavior.
    /// </summary>
    public IMovementStrategy MovementStrategy
    {
        get => _movementStrategy;
        set => _movementStrategy = value;
    }
    
    public Ghost(int x, int y, string name, IMovementStrategy strategy) : base(x, y)
    {
        Name = name;
        CurrentDirection = Direction.None;
        DefaultStrategy = strategy; 
        State = new NormalState();
    }
    
    /// <summary>
    /// Triggers the ghost to calculate and execute its next move based on its assigned strategy.
    /// </summary>
    /// <param name="logicalBoard">The logical grid representing the walkable areas of the map.</param>
    public void Update(Cell[,] logicalBoard, Player targetPlayer, List<Ghost> allGhosts)
    {
        State.Update(this, logicalBoard, targetPlayer, allGhosts);
    }
    
    public void ChangeState(IGhostState newState)
    {
        State = newState;
    }
}