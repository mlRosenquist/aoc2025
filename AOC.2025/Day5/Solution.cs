using System.Collections.Immutable;

namespace Day5;

public class Solution : SolutionBase<LongResult>
{

    public override LongResult Solve(string input)
    {
        var inputLines = InputHelpers.SplitAtNewLines(input);
        var indexOfWhiteSpace = inputLines.IndexOf(inputLines.First(string.IsNullOrWhiteSpace));
        var uniqueIngredientRanges = new UniqueIngredientRanges(inputLines[..indexOfWhiteSpace]
            .Select(IngredientRange.Create)
            .ToImmutableHashSet());
        var availableIngredients = inputLines[(indexOfWhiteSpace + 1)..]
            .Select(long.Parse)
            .ToImmutableArray();
        var partOne = PartOne(uniqueIngredientRanges, availableIngredients);
        var partTwo = PartTwo(uniqueIngredientRanges);
        return new(partOne, partTwo);
    }

    long PartOne(UniqueIngredientRanges uniqueIngredientRanges, ImmutableArray<long> availableIngredients) =>
        availableIngredients
            .Count(x => uniqueIngredientRanges.Ranges.Any(y => y.Lower <= x && x <= y.Upper));

    long PartTwo(UniqueIngredientRanges uniqueIngredientRanges) =>
        uniqueIngredientRanges.Ranges
            .Sum(x => x.Upper - x.Lower + 1);
}