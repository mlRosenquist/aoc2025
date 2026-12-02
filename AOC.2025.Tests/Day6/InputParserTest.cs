using Shouldly;

namespace Day6;

public static class InputParserTest
{
    [Fact]
    public static void GivenInput_WhenParsing_ThenParsed()
    {
        var input = """
                    123 328
                     45 64 
                      6 98 
                    *   +  
                    """;

        var result = InputParser.GetEquations(input);
        
        result.ShouldBe(
        [
            [
                "123",
                " 45",
                "  6",
                "*  ",
            ],
            [
                "328",
                "64 ",
                "98 ",
                "+  "
            ]
        ]);
    }
}