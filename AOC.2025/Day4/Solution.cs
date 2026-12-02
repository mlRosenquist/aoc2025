
using System.Collections.Immutable;
using System.Numerics;
using AOC;

namespace Day4;

public class Solution : SolutionBase<IntResult>
{
    char PaperRoll = '@';
    const int MaxNeighbors = 3;

    public override IntResult Solve(string input)
    {
        var grid = CreateGrid(input);
        var part1 = PartOne(grid);
        var part2 = PartTwo(grid);
        return new(part1, part2);
    }

    static Grid<char> CreateGrid(string input) =>
        new(InputHelpers.SplitAtNewLines(input)
            .Select(x => x.Select(y => y).ToArray())
            .ToArray());

    int PartOne(Grid<char> grid) =>
        grid.InnerGrid
            .Where(x => x.Value == PaperRoll)
            .Select(x => AmountAdjacentPaperRolls(grid, x.Key))
            .Count(x => x <= MaxNeighbors);
    
    int PartTwo(Grid<char> grid) =>
        RemovePaperRolls(grid.InnerGrid
            .Where(x => x.Value == PaperRoll)
            .ToDictionary(x => x.Key, x => AmountAdjacentPaperRolls(grid, x.Key)));

    int RemovePaperRolls(Dictionary<Complex, int> paperRolls)
    {
        var removables = paperRolls
            .Where(x => x.Value <= MaxNeighbors)
            .ToImmutableArray();
        if (removables.Length <= 0)
        {
            return 0;
        }

        foreach (var paperRoll in removables)
        {
            paperRolls.Remove(paperRoll.Key);
            foreach (var direction in GridDirections.All)
            {
                var adjacent = paperRoll.Key + direction;
                if (paperRolls.TryGetValue(adjacent, out var value))
                {
                    paperRolls[adjacent] = value - 1;
                }
            }       
        }

        return removables.Length + RemovePaperRolls(paperRolls);
    }
    
    int AmountAdjacentPaperRolls(Grid<char> grid, Complex position) => 
        GridDirections.All
            .Select(x => position + x)
            .Count(x => IsPaperRoll(grid, x));

    bool IsPaperRoll(Grid<char> grid, Complex position) =>
        grid.GetValueOrDefault(position) == PaperRoll;
}