using Shouldly;

namespace Day3;

public class SolutionTest
{
    static string exampleInput =
        """
        987654321111111
        811111111111119
        234234234234278
        818181911112111
        """;

    readonly Solution Sut = new();
    
    [Fact]
    public void GivenExampleInput_WhenRunning_ThenResult() =>
        Sut.Solve(exampleInput)
            .ShouldBe(new(357, 3121910778619));
}
