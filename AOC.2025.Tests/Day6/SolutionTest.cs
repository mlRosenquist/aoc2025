using Shouldly;

namespace Day6;

public class SolutionTest
{
    static string exampleInput =
        """
        123 328  51 64 
         45 64  387 23 
          6 98  215 314
        *   +   *   +  
        """;

    readonly Solution Sut = new();
    
    [Fact]
    public void GivenExampleInput_WhenRunning_ThenResult() =>
        Sut.Solve(exampleInput)
            .ShouldBe(new(4277556, 3263827));
}
