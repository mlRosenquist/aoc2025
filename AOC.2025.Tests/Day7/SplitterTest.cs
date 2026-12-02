using Shouldly;

namespace Day7;

public static class SplitterTest
{
    [Fact]
    public static void GivenSplitterWithNoNext_WhenCheckingIfGoal_ThenIsGoal()
    {
        var splitter = new Splitter(new(1,1), null, null);
        
        splitter.GoalSplitter.ShouldBeTrue();
        splitter.PathsToGoal.ShouldBe(2);
    }
    
    [Fact]
    public static void GivenSplitterWithNextWest_WhenCheckingIfGoal_ThenIsGoal()
    {
        var splitter = new Splitter(new(1,1), new(1, 1), null);
        
        splitter.GoalSplitter.ShouldBeTrue();
        splitter.PathsToGoal.ShouldBe(1);
    }
    
    [Fact]
    public static void GivenSplitterWithNextEast_WhenCheckingIfGoal_ThenIsGoal()
    {
        var splitter = new Splitter(new(1,1), null, new(1, 1));
        
        splitter.GoalSplitter.ShouldBeTrue();
        splitter.PathsToGoal.ShouldBe(1);
    }
}