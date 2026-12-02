using System.Collections.Immutable;

namespace Day2;

public class Solution : SolutionBase<IntResult>
{
    const string pattern = "roygbv";

    public override IntResult Solve(string input)
    {
        char current = 'r';
        int sum = 0;
        foreach (var next in input)
        {
            sum += CountMovement(next, current);
            current = next;
        }
        return new(sum, 0);
    }

    int CountMovement(char next, char current)
    {
        var indexOfCurrent = pattern.IndexOf(current);
        var indexOfNext = pattern.IndexOf(next);

        if (indexOfCurrent < indexOfNext)
        {
            return indexOfNext - indexOfCurrent;
        }
        else
        {
            return pattern.Length - (indexOfCurrent + 1) + (indexOfNext + 1);
        }
    }
}