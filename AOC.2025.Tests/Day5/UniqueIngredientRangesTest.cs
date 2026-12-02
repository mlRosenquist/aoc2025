using Shouldly;

namespace Day5;

public static class UniqueIngredientRangesTest
{
    [Fact]
    public static void GivenRange_WhenCreating_ThenCreated()
    {
        var ingredientRange = new IngredientRange(3, 6);
        
        var ingredientRanges = new UniqueIngredientRanges([ingredientRange]);
        
        ingredientRanges.Ranges.ShouldBe([ingredientRange]);
    }
    
    [Fact]
    public static void GivenNoRange_WhenAdding_ThenAdded()
    {
        var ingredientRange = new IngredientRange(3, 6);
        var sut = new UniqueIngredientRanges([]);
        
        var result = sut.Add(ingredientRange);
        
        result.ShouldBe([ingredientRange]);
    }
    
    [Fact]
    public static void GivenExistingRange_WhenAddingExisting_ThenExisting()
    {
        var existingRange = new IngredientRange(3,6);
        var sut = new UniqueIngredientRanges([existingRange]);
        
        var result = sut.Add(existingRange);
        
        result.ShouldBe([existingRange]);
    }
    
    [Fact]
    public static void GivenExistingRange_WhenAddingInsideExisting_ThenExisting()
    {
        var existingRange = new IngredientRange(3,6);
        var sut = new UniqueIngredientRanges([existingRange]);
        
        var result = sut.Add(new(4,5));
        
        result.ShouldBe([existingRange]);
    }
    
    [Fact]
    public static void GivenExistingRange_WhenAddingBelow_ThenRanges()
    {
        var existingRange = new IngredientRange(3,6);
        var sut = new UniqueIngredientRanges([existingRange]);
        var range = new IngredientRange(1,1);
        
        var result = sut.Add(range);
        
        result.ShouldBe([existingRange, range]);
    }
    
    [Fact]
    public static void GivenExistingRange_WhenAddingAbove_ThenRanges()
    {
        var existingRange = new IngredientRange(3,6);
        var sut = new UniqueIngredientRanges([existingRange]);
        var range = new IngredientRange(8,8);
        
        var result = sut.Add(range);
        
        result.ShouldBe([existingRange, range]);
    }
    
    [Fact]
    public static void GivenExistingRange_WhenAddingRange1Below_ThenExtended()
    {
        var existingRange = new IngredientRange(3,6);
        var sut = new UniqueIngredientRanges([existingRange]);
        var range = new IngredientRange(1,2);
        
        var result = sut.Add(range);
        
        result.ShouldBe([new(1,6)]);
    }
    
    [Fact]
    public static void GivenExistingRange_WhenAdding1Above_ThenExtended()
    {
        var existingRange = new IngredientRange(3,6);
        var sut = new UniqueIngredientRanges([existingRange]);
        var range = new IngredientRange(7,8);
        
        var result = sut.Add(range);
        
        result.ShouldBe([new(3,8)]);
    }
    
    [Fact]
    public static void GivenExistingRange_WhenAddingMatchingLowerExact_ThenExtended()
    {
        var existingRange = new IngredientRange(3,6);
        var sut = new UniqueIngredientRanges([existingRange]);
        var range = new IngredientRange(2,3);
        
        var result = sut.Add(range);
        
        result.ShouldBe([new(2,6)]);
    }
    
    [Fact]
    public static void GivenExistingRange_WhenAddingMatchingUpperExact_ThenExtended()
    {
        var existingRange = new IngredientRange(3,6);
        var sut = new UniqueIngredientRanges([existingRange]);
        var range = new IngredientRange(6,7);
        
        var result = sut.Add(range);
        
        result.ShouldBe([new(3,7)]);
    }
    
    [Fact]
    public static void GivenExistingRange_WhenAddingOverlappingLowerToMiddle_ThenExtended()
    {
        var existingRange = new IngredientRange(3,6);
        var sut = new UniqueIngredientRanges([existingRange]);
        var range = new IngredientRange(1,5);
        
        var result = sut.Add(range);
        
        result.ShouldBe([new(1,6)]);
    }
    
    [Fact]
    public static void GivenExistingRange_WhenAddingOverlappingUpperToMiddle_ThenExistingRangeExtended()
    {
        var existingRange = new IngredientRange(3,6);
        var sut = new UniqueIngredientRanges([existingRange]);
        var range = new IngredientRange(5,8);
        
        var result = sut.Add(range);
        
        result.ShouldBe([new(3,8)]);
    }
    
    [Fact]
    public static void GivenExistingRange_WhenAddingOverlappingLowerToUpper_ThenExtended()
    {
        var existingRange = new IngredientRange(3,6);
        var sut = new UniqueIngredientRanges([existingRange]);
        var range = new IngredientRange(1,6);
        
        var result = sut.Add(range);
        
        result.ShouldBe([new(1,6)]);
    }
    
    [Fact]
    public static void GivenExistingRange_WhenAddingOverlappingUpperToLower_ThenExtended()
    {
        var existingRange = new IngredientRange(3,6);
        var sut = new UniqueIngredientRanges([existingRange]);
        var range = new IngredientRange(3,8);
        
        var result = sut.Add(range);
        
        result.ShouldBe([new(3,8)]);
    }
    
    [Fact]
    public static void GivenExistingRanges_WhenAddingOverlappingMultipleRange_ThenExistingRangesExtended()
    {
        var sut = new UniqueIngredientRanges([new(3,6), new(9,12)]);
        var range = new IngredientRange(1,10);
        
        var result = sut.Add(range);
        
        result.ShouldBe([new(1,12)]);
    }
    
    [Fact]
    public static void GivenExistingRange_WhenAddingSorroundingRange_ThenExtended()
    {
        var sut = new UniqueIngredientRanges([new(3,6)]);
        var range = new IngredientRange(2,8);
        
        var result = sut.Add(range);
        
        result.ShouldBe([new(2,8)]);
    }
}