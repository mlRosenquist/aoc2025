using System.Collections.Immutable;

namespace Day6;

public class Solution : SolutionBase<LongResult>
{

    public override LongResult Solve(string input)
    {
        var equations = InputParser.GetEquations(input);
        var partOne = PartOne(equations);
        var partTwo = PartTwo(equations);
        return new(partOne, partTwo);
    }

    long PartOne(ImmutableArray<ImmutableArray<string>> equations) =>
        equations
            .Select(x => Equation.CreateLeftToRight([.. x]))
            .Sum(x => x.Result);

    long PartTwo(ImmutableArray<ImmutableArray<string>> equations) =>
        equations
            .Select(x => Equation.CreateRightToLeft([.. x]))
            .Sum(x => x.Result);
}