using Shouldly;

namespace Day5;

public static class IngredientRangeTest
{
    [Fact]
    public static void GivenInput_WhenCreating_ThenCreated()
    {
        IngredientRange.Create("3-5")
            .ShouldBe(new IngredientRange(3, 5));
    }

    [Fact]
    public static void GivenRange_WhenExtendingLower_ThenExtended()
    {
        var range = new IngredientRange(3, 5);
        
        var result = range.Extend(new(2,3));
        
        result.ShouldBe(new IngredientRange(2, 5));
    }
    
    [Fact]
    public static void GivenRange_WhenExtendingUpper_ThenExtended()
    {
        var range = new IngredientRange(3, 5);
        
        var result = range.Extend(new(5,6));
        
        result.ShouldBe(new IngredientRange(3, 6));
    }
}