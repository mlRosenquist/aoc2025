using System.Collections.Immutable;
using Shouldly;

namespace Day6;

public static class EquationTest
{
    [Fact]
    public static void GivenAdditionEquation_WhenGettingResult_ThenResult()
    {
        var equation = new Equation([2, 3], '+');

        var result = equation.Result;
        
        result.ShouldBe(5);
    }
    
    [Fact]
    public static void GivenMultiplyEquation_WhenGettingResult_ThenResult()
    {
        var equation = new Equation([2, 3], '*');

        var result = equation.Result;
        
        result.ShouldBe(6);
    }
    
    [Fact]
    public static void GivenRows_WhenCreatingLeftToRight_ThenCreated()
    {
        var rows = ImmutableArray.Create(
            "123",
            " 45",
            "  6",
            "*  ");

        var result = Equation.CreateLeftToRight(rows);
        
        result.ShouldBeEquivalentTo(new Equation([123, 45, 6], '*'));
    }
    
    [Fact]
    public static void GivenRows_WhenRightToLeft_ThenCreated()
    {
        var rows = ImmutableArray.Create(
            "123",
            " 45",
            "  6",
            "*  ");

        var result = Equation.CreateRightToLeft(rows);
        
        result.ShouldBeEquivalentTo(new Equation([356, 24, 1], '*'));
    }
}