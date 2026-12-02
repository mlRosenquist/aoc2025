using System.Collections.Immutable;

namespace Day3;

public class Solution : SolutionBase<LongResult>
{
    public override LongResult Solve(string input)
    {
        var banks = InputHelpers.SplitAtNewLines(input)
            .Select(Bank.Create)
            .ToImmutableArray();
        var part1 = banks
            .Select(x => x.GetLargestJoltage(2))
            .Sum();
        var part2 = banks
            .Select(x => x.GetLargestJoltage(12))
            .Sum();
        return new(part1, part2);
    }
}