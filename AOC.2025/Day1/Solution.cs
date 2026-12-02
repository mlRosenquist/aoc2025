using System.Collections.Immutable;

namespace Day1;

public class Solution : SolutionBase<IntResult>
{
    public override IntResult Solve(string input)
    {
        var rotations = InputHelpers.SplitAtNewLines(input)
            .Select(Rotation.Create)
            .ToImmutableArray();
        var safe = new Safe(50);
        safe.Rotate(rotations);
        return new(safe.ZeroExacts, safe.ZeroTicks);
    }
}