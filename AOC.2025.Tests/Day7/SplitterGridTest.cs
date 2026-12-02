using AOC;
using Shouldly;

namespace Day7;

public static class SplitterGridTest
{
    static string input =
        """
        .......S.......
        ..^............
        .......^.......
        ...............
        ......^.^......
        ...............
        .....^.^.^.....
        ..^........^...
        """;
    
    [Fact]
    public static void GivenGrid_WhenGettingReachableSplitters_ThenReachableSplitters()
    {
        var grid = new Grid<char>(InputHelpers.SplitAtNewLines(input)
            .Select(x => x.Select(y => y).ToArray())
            .ToArray());
        var sut =  new SplitterGrid(grid);

        var result = sut.ReachableSplitters();
        
        result.ShouldBe([
            new(2, 8, 0),
            new(4, 7, 0),
            new(4, 9, 0),
            new(6, 6, 0),
            new(6, 8, 0),
            new(6, 10, 0)
        ]);
    }
}