using System.Numerics;

namespace Day7;

public record Splitter(
    Complex Position,
    Complex? NextWest,
    Complex? NextEast)
{
    public bool GoalSplitter => PathsToGoal > 0;
    
    public readonly int PathsToGoal = (NextWest == null ? 1 : 0) + (NextEast == null ? 1 : 0);
}