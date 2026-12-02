using Shouldly;

namespace Day2;

public class ProductIdRangeTest
{
    [Fact]
    public void GivenInput_WhenCreating_ThenCreated()
    {
        var input = "11-22";
        
        var result = ProductIdRange.Create(input);
        
        result.ShouldBe(new ProductIdRange(new("11"), new("22")));
    }
    
    [Fact]
    public void GivenProductIdRange_WhenGettingProductIds_ThenProductIds()
    {
        var first = 11;
        var last = 22;
        var productIdRange = new ProductIdRange(new(first.ToString()), new(last.ToString()));
        
        var result = productIdRange.GetProductIds();
        
        result.ShouldBe(Enumerable.Range(first, last - first + 1).Select(x => new ProductId(x.ToString())));
    }
}