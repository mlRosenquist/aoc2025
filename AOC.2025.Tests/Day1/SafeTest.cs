using Shouldly;

namespace Day1;

public class SafeTest
{
    [Fact]
    public void GivenDialAt50_WhenRotating45Left_ThenRotated()
    {
        var sut = new Safe(50);
        var rotation = new Rotation(Direction.Left, 45);

        sut.Rotate([rotation]);
        
        sut.Dial.ShouldBe(5);
        sut.ZeroExacts.ShouldBe(0);
        sut.ZeroTicks.ShouldBe(0);
    }
    
    [Fact]
    public void GivenDialAt50_WhenRotating45Right_ThenRotated()
    {
        var sut = new Safe(50);
        var rotation = new Rotation(Direction.Right, 45);

        sut.Rotate([rotation]);
        
        sut.Dial.ShouldBe(95);
        sut.ZeroExacts.ShouldBe(0);
        sut.ZeroTicks.ShouldBe(0);
    }
    
    [Fact]
    public void GivenDialAt50_WhenRotating50Left_ThenRotated()
    {
        var sut = new Safe(50);
        var rotation = new Rotation(Direction.Left, 50);

        sut.Rotate([rotation]);
        
        sut.Dial.ShouldBe(0);
        sut.ZeroExacts.ShouldBe(1);
        sut.ZeroTicks.ShouldBe(1);
    }
    
    [Fact]
    public void GivenDialAt50_WhenRotating50Right_ThenRotated()
    {
        var sut = new Safe(50);
        var rotation = new Rotation(Direction.Right, 50);

        sut.Rotate([rotation]);
        
        sut.Dial.ShouldBe(0);
        sut.ZeroExacts.ShouldBe(1);
        sut.ZeroTicks.ShouldBe(1);
    }
    
    [Fact]
    public void GivenDialAt50_WhenRotating51Left_ThenRotated()
    {
        var sut = new Safe(50);
        var rotation = new Rotation(Direction.Left, 51);

        sut.Rotate([rotation]);
        
        sut.Dial.ShouldBe(99);
        sut.ZeroExacts.ShouldBe(0);
        sut.ZeroTicks.ShouldBe(1);
    }
    
    [Fact]
    public void GivenDialAt50_WhenRotating51Right_ThenRotated()
    {
        var sut = new Safe(50);
        var rotation = new Rotation(Direction.Right, 51);

        sut.Rotate([rotation]);
        
        sut.Dial.ShouldBe(1);
        sut.ZeroExacts.ShouldBe(0);
        sut.ZeroTicks.ShouldBe(1);
    }
    
    [Fact]
    public void GivenDialAt50_WhenRotating151Left_ThenRotated()
    {
        var sut = new Safe(50);
        var rotation = new Rotation(Direction.Left, 151);

        sut.Rotate([rotation]);
        
        sut.Dial.ShouldBe(99);
        sut.ZeroExacts.ShouldBe(0);
        sut.ZeroTicks.ShouldBe(2);
    }
    
    [Fact]
    public void GivenDialAt50_WhenRotating150Left_ThenRotated()
    {
        var sut = new Safe(50);
        var rotation = new Rotation(Direction.Left, 150);

        sut.Rotate([rotation]);
        
        sut.Dial.ShouldBe(0);
        sut.ZeroExacts.ShouldBe(1);
        sut.ZeroTicks.ShouldBe(2);
    }
    
    [Fact]
    public void GivenDialAt0_WhenRotating50Left_ThenRotated()
    {
        var sut = new Safe(0);
        var rotation = new Rotation(Direction.Left, 50);

        sut.Rotate([rotation]);
        
        sut.Dial.ShouldBe(50);
        sut.ZeroExacts.ShouldBe(0);
        sut.ZeroTicks.ShouldBe(0);
    }
    
    [Fact]
    public void GivenDialAt50_WhenRotating151Right_ThenRotated()
    {
        var sut = new Safe(50);
        var rotation = new Rotation(Direction.Right, 151);

        sut.Rotate([rotation]);
        
        sut.Dial.ShouldBe(1);
        sut.ZeroExacts.ShouldBe(0);
        sut.ZeroTicks.ShouldBe(2);
    }
    
    [Fact]
    public void GivenDialAt50_WhenRotating25RightThen75Left_ThenRotated()
    {
        var sut = new Safe(50);
        var rotation1 = new Rotation(Direction.Right, 25);
        var rotation2 = new Rotation(Direction.Left, 75);

        sut.Rotate([rotation1, rotation2]);
        
        sut.Dial.ShouldBe(0);
        sut.ZeroExacts.ShouldBe(1);
        sut.ZeroTicks.ShouldBe(1);
    }
}