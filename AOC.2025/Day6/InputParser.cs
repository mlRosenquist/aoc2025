using System.Collections.Immutable;

namespace Day6;

public static class InputParser
{
    public static ImmutableArray<ImmutableArray<string>> GetEquations(string input)
    {
        var inputLines = InputHelpers.SplitAtNewLines(input)
            .ToImmutableArray();

        return
        [
            .. GetEquationIndices(input)
                .Select(x =>
                {
                    return inputLines
                        .Select(y => y[x.First..(x.Last + 1)])
                        .ToImmutableArray();
                })
        ];
    }
    
    static IEnumerable<(int First,int Last)> GetEquationIndices(string input)
    {
        var inputLines = InputHelpers.SplitAtNewLines(input)
            .Select(x => x.ToCharArray())
            .ToImmutableArray();

        var startIndex = 0;
        for (var x = 0; x < inputLines[0].Length; x++)
        {
            if (inputLines.All(row => row[x] == ' '))
            {
                yield return (startIndex, x - 1);
                startIndex = x + 1;
            }
        }
        
        yield return (startIndex, inputLines[0].Length - 1);
    }
}