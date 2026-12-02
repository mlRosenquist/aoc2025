using Shouldly;

namespace AOC;

public class GridTests
{
    [Fact]
    public void GivenStringArray_WhenCreatingAsTypeChar_ThenCreated()
    {
        var input = new char[][]
        {
            ['f', 'o', 'o'], 
            ['b', 'a', 'r'], 
            ['z', 'o', 'o'], 
            ['f', 'o', 'o'], 
        };
        
        var grid = new Grid<char>(input);

        grid.Height.ShouldBe(4);
        grid.Width.ShouldBe(3);
        grid.InnerGrid.ShouldNotBeNull();
    }
}