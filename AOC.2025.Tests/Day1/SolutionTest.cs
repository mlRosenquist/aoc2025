using Shouldly;

namespace Day1;

public class SolutionTest
{
    static string exampleInput =
        """
        L68
        L30
        R48
        L5
        R60
        L55
        L1
        L99
        R14
        L82
        """;

    readonly Solution Sut = new();
    
    [Fact]
    public void GivenExampleInput_WhenRunning_ThenResult() =>
        Sut.Solve(exampleInput)
            .ShouldBe(new(3, 6));
}
