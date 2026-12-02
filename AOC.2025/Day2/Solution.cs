using System.Collections.Immutable;

namespace Day2;

public class Solution : SolutionBase<LongResult>
{
    public override LongResult Solve(string input)
    {
        var invalidProductIds = input
            .Split(',')
            .Select(ProductIdRange.Create)
            .SelectMany(x => x.GetProductIds())
            .Select(x => (
                ProductId: x, 
                IsRepeatedTwice: x.IsRepeatedTwice(),
                IsRepeatedAtleastTwice: x.IsRepeatedAtLeastTwice()))
            .ToImmutableArray();

        var part1 = invalidProductIds
            .Where(x => x.IsRepeatedTwice)
            .Sum(x => x.ProductId.ValueLong);
        
        var part2 = invalidProductIds
            .Where(x => x.IsRepeatedAtleastTwice)
            .Sum(x => x.ProductId.ValueLong);
        return new(part1, part2);
    }
}