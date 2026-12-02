using Shouldly;

namespace Day1;

public static class RotationTest
{
    [Fact]
    public static void GivenLeftRotationLine_WhenCreating_ThenCreated() =>
        Rotation.Create("L1").ShouldBe(new Rotation(Direction.Left, 1));

    [Fact]
    public static void GivenRightRotationLine_WhenCreating_ThenCreated() =>
        Rotation.Create("R2").ShouldBe(new Rotation(Direction.Right, 2));
}