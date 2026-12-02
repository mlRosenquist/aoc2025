using System.Collections.Immutable;

namespace Day1;

public class Solution : SolutionBase<IntResult>
{
    public override IntResult Solve(string input)
    {
        var orderedItems = InputHelpers.SplitAtNewLines(input)
            .Select(int.Parse)
            .GroupBy(x => x)
            .OrderBy(x => x.Count())
            .Select(x => x.Key)
            .ToImmutableArray();

        var partOne = orderedItems
            .TakeLast(3)
            .Select(x => x)
            .Aggregate((x, y) => x * y);

        var partTwo = orderedItems
            .Take(3)
            .Select(x => x)
            .Aggregate((x, y) => x * y);

        return new(partOne, partTwo);
    }
}