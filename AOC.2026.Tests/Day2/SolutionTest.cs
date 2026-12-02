using System.Collections.Immutable;
using Shouldly;

namespace Day2;

public class SolutionTest
{
    public static ImmutableArray<(string, int, int)> exampleInputs =
    [
        ("roygbv", 11, 0),
        ("vbgyor", 30, 0),
        ("vvvvvv", 35, 0)
    ];

    readonly Solution Sut = new();
    
    [Theory]
    [MemberData(nameof(exampleInputs))]
    public void GivenExampleInput_WhenRunning_ThenResult(string input, int part1, int part2) =>
        Sut.Solve(input)
            .ShouldBe(new(part1, part2));
}
