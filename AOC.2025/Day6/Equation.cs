using System.Collections.Immutable;

namespace Day6;

public record Equation(ImmutableArray<long> Numbers, char Operator)
{
    public long Result => 
        Operator switch
        {
            '+' => Numbers.Sum(),
            '*' => Numbers.Aggregate(1L, (i, l) => i * l),
            _ => throw new ArgumentException()
        };

    public static Equation CreateLeftToRight(ImmutableArray<string> rows) =>
        new(
            Numbers: [.. rows[..^1].Select(long.Parse)],
            Operator: rows[^1][0]);

    public static Equation CreateRightToLeft(ImmutableArray<string> rows)
    {
        var lastIndex = rows[0].Length - 1;
        var numbers = ImmutableArray.CreateBuilder<long>();
        for (var i = lastIndex; 0 <= i; i--)
        {
            var number = Enumerable.Range(0, i != 0 ? rows.Length : rows.Length - 1)
                .Aggregate(string.Empty, (s, j) => s + rows[j][i]);
            numbers.Add(long.Parse(number));
        }
        return new Equation(
            Numbers: numbers.ToImmutable(),
            Operator: rows[^1][0]);
    }
}