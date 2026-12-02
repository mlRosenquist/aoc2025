namespace Day5;

public record IngredientRange
{
    public long Lower { get; private set; }
    
    public long Upper { get; private set; }
    
    public IngredientRange(long lower, long upper)
    {
        Lower = lower;
        Upper = upper;
    }
    
    public IngredientRange Extend(IngredientRange other)
    {
        Lower = Math.Min(Lower, other.Lower);
        Upper = Math.Max(Upper, other.Upper);
        return this;
    }

    public static IngredientRange Create(string input)
    {
        var split = input.Split('-');
        return new IngredientRange(long.Parse(split[0]), long.Parse(split[1]));
    }
}