using Shouldly;

namespace Day1;

public class SolutionTest
{
    static string exampleInput =
        """
        57
        57
        55
        57
        76
        78
        57
        45
        43
        78
        43
        76
        43
        78
        57
        45
        57
        76
        43
        43
        76
        """;

    readonly Solution Sut = new();
    
    [Fact]
    public void GivenExampleInput_WhenRunning_ThenResult() =>
        Sut.Solve(exampleInput)
            .ShouldBe(new(186276, 193050));
}
