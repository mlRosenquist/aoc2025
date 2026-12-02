using System.Collections.Immutable;
using System.Numerics;
using AOC;

namespace Day7;

public class Solution : SolutionBase<LongResult>
{

    char SplitterChar = '^';
    
    public override LongResult Solve(string input)
    {
        var grid = CreateGrid(input);
        var partOne = PartOne(grid);
        var partTwo = PartTwo(grid);
        return new(partOne, partTwo);
    }

    long PartOne(Grid<char> grid) =>
        ReachableSplitters(grid).Count;

    long PartTwo(Grid<char> grid)
    {
        var splitters = ReachableSplitters(grid)
            .ToImmutableArray();
        var goalSplitters = splitters
            .Where(x => x.Value.NextWest == null || x.Value.NextEast == null)
            .ToImmutableArray();
    
        var cache = new Dictionary<Complex, long>();
        var result = goalSplitters
            .Select(x => 
                (x.Value.NextWest == null && x.Value.NextEast == null ? 2L : 1L) * CountPathsToSplitter(x.Key))
            .Sum();

        return result;
    
        long CountPathsToSplitter(Complex position)
        {
            if (cache.TryGetValue(position, out var value))
            {
                return value;
            }
        
            var parentSplitters = splitters.Where(x =>
                    x.Value.NextWest == position ||
                    x.Value.NextEast == position)
                .ToImmutableArray();

            if (parentSplitters.Length == 0)
            {
                return 1;
            }
        
            var result = 
                parentSplitters.Sum(x => CountPathsToSplitter(x.Key));
            cache.Add(position, result);
            return result;
        }
    }

    ImmutableDictionary<Complex, Splitter> ReachableSplitters(Grid<char> grid)
    {
        var splitters = grid.GetPositionsOfType(SplitterChar)
            .ToImmutableArray();
        var firstSplitter = splitters.OrderBy(x => x.Imaginary).First();
        var activeBeams = new Queue<Complex>([firstSplitter]);
        var result = new Dictionary<Complex, Splitter>();
    
        while (activeBeams.Count > 0)
        {
            var current = activeBeams.Dequeue();
            if (result.ContainsKey(current))
            {
                continue;
            }
        
            var nextLeftSplitter = splitters.FirstOrDefault(x =>
                x.Real == current.Real + GridDirections.West &&
                x.Imaginary > current.Imaginary);
            var nextRightSplitter = splitters.FirstOrDefault(x =>
                x.Real == current.Real + GridDirections.East &&
                x.Imaginary > current.Imaginary);
        
            Complex? leftSplitter = null;
            if (nextLeftSplitter != default)
            {
                leftSplitter = nextLeftSplitter;
                activeBeams.Enqueue(nextLeftSplitter);
            }
        
            Complex? rightSplitter = null;
            if (nextRightSplitter != default)
            {
                rightSplitter = nextRightSplitter;
                activeBeams.Enqueue(nextRightSplitter);
            }
        
            result.Add(current, new Splitter(current, leftSplitter, rightSplitter));
        }

        return result.ToImmutableDictionary();
    }
    
    static Grid<char> CreateGrid(string input) =>
        new(InputHelpers.SplitAtNewLines(input)
            .Select(x => x.Select(y => y).ToArray())
            .ToArray());
}