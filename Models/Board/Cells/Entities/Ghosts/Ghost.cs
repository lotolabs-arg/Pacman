using System.Collections.Generic;
using Pacman.Models.Enums;
using Pacman.Strategies;
using Pacman.Strategies.GhostsStates;

namespace Pacman.Models.Board.Cells.Entities.Ghosts;

/// <summary>
/// Represents a Ghost entity on the board. 
/// Utilizes the Strategy and State design patterns to decouple its movement logic and current behavior from the main game loop.
/// </summary>
public class Ghost : Entity
{
    private string _name;
    private Direction _currentDirection;
    private IMovementStrategy _movementStrategy;
    private IGhostState _state;
    private IMovementStrategy _defaultStrategy;
    
    /// <summary>
    /// Gets the unique identifier name of the ghost (e.g., "Blinky", "Pinky").
    /// </summary>
    public string Name
    {
        get => _name; 
        private set => _name = value;
    }

    /// <summary>
    /// Gets or sets the direction the ghost is currently traveling.
    /// </summary>
    public Direction CurrentDirection
    {
        get => _currentDirection;
        set =>  _currentDirection = value;
    }

    /// <summary>
    /// Gets the current behavioral state of the ghost (e.g., Normal, Frightened, Eaten).
    /// </summary>
    public IGhostState State
    {
        get => _state;
        private set => _state = value;
    }

    /// <summary>
    /// Gets the original AI strategy assigned to this ghost upon creation.
    /// </summary>
    public IMovementStrategy DefaultStrategy
    {
        get => _defaultStrategy;
        private set => _defaultStrategy = value;
    }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="Ghost"/> class.
    /// </summary>
    /// <param name="x">The initial X coordinate on the grid.</param>
    /// <param name="y">The initial Y coordinate on the grid.</param>
    /// <param name="name">The name of the ghost, used for logic and rendering visual sprites.</param>
    /// <param name="strategy">The default pathfinding AI strategy for this ghost.</param>
    public Ghost(byte x, byte y, string name, IMovementStrategy strategy) : base(x, y)
    {
        Name = name;
        CurrentDirection = Direction.None;
        DefaultStrategy = strategy; 
        State = new NormalState();
    }
    
    /// <summary>
    /// Triggers the ghost to calculate and execute its next move based on its current state and assigned strategy.
    /// </summary>
    /// <param name="logicalBoard">The current state of the game board.</param>
    /// <param name="targetPlayer">The player entity to track or avoid.</param>
    /// <param name="allGhosts">A list of all ghosts on the board.</param>
    public void Update(Cell[,] logicalBoard, Player targetPlayer, List<Ghost> allGhosts)
    {
        State.Update(this, logicalBoard, targetPlayer, allGhosts);
    }
    
    /// <summary>
    /// Transitions the ghost into a new behavioral state.
    /// </summary>
    /// <param name="newState">The new <see cref="IGhostState"/> to apply.</param>
    public void ChangeState(IGhostState newState)
    {
        State = newState;
    }
}