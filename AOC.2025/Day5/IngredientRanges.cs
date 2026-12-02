using System.Collections.Immutable;

namespace Day5;

public class UniqueIngredientRanges
{
    HashSet<IngredientRange> ranges = new();
    
    public IReadOnlyCollection<IngredientRange> Ranges => ranges;

    public UniqueIngredientRanges(ImmutableHashSet<IngredientRange> ranges)
    {
        foreach (var ingredientRange in ranges)
        {
            Add(ingredientRange);
        }
    }
    
    public IReadOnlyCollection<IngredientRange> Add(IngredientRange range)
    {
        if (ranges.Count == 0)
        {
            ranges.Add(range);
        }
        
        if (ranges.Any(x => x.Lower <= range.Lower && range.Upper <= x.Upper))
        {
            return ranges;
        }

        var extendedRanges = ranges.Where(x =>
            x.Lower == range.Upper || x.Lower == range.Upper + 1 ||
            x.Upper == range.Lower || x.Upper == range.Lower - 1 ||
            (range.Lower < x.Lower && x.Lower < range.Upper && range.Upper <= x.Upper) ||
            (x.Lower <= range.Lower && range.Lower < x.Upper && x.Upper < range.Upper) ||
            (range.Lower < x.Lower && x.Upper < range.Upper))
            .ToImmutableArray();

        foreach (var existingRange in extendedRanges)
        {
            ranges.Remove(existingRange);
            range.Extend(existingRange);
        }

        ranges.Add(range);
            
        return ranges;
    }
}