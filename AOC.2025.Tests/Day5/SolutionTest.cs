using Shouldly;

namespace Day5;

public class SolutionTest
{
    static string exampleInput =
        """
        3-5
        10-14
        16-20
        12-18
        
        1
        5
        8
        11
        17
        32
        """;

    readonly Solution Sut = new();
    
    [Fact]
    public void GivenExampleInput_WhenRunning_ThenResult() =>
        Sut.Solve(exampleInput)
            .ShouldBe(new(3, 14));
}
