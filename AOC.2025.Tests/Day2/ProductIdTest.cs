using Shouldly;

namespace Day2;

public class ProductIdTest
{
    [Theory]
    [InlineData("11")]
    [InlineData("1010")]
    [InlineData("1188511885")]
    public void GivenValueThatIsRepeatedTwice_WhenCheckingIfIsRepeatedTwice_ThenTrue(string value) =>
        new ProductId(value).IsRepeatedTwice().ShouldBeTrue();

    [Theory]
    [InlineData("12")]
    [InlineData("1011")]
    [InlineData("1188511886")]
    public void GivenValueThatIsNotRepeatedTwice_WhenCheckingIfIsRepeatedTwice_ThenFalse(string value) =>
        new ProductId(value).IsRepeatedTwice().ShouldBeFalse();
    
    [Theory]
    [InlineData("11")]
    [InlineData("1188511885")]
    [InlineData("565656")]
    [InlineData("824824824")]
    [InlineData("2121212121")]
    public void GivenValueThatIsRepeatedAtLeastTwice_WhenCheckingIfIsRepeatedTwice_ThenTrue(string value) =>
        new ProductId(value).IsRepeatedAtLeastTwice().ShouldBeTrue();

    [Theory]
    [InlineData("12")]
    [InlineData("1188511886")]
    [InlineData("565657")]
    [InlineData("824824825")]
    [InlineData("2121212122")]
    public void GivenValueThatIsNotRepeatedAtLeastTwice_WhenCheckingIfIsRepeatedTwice_ThenFalse(string value) =>
        new ProductId(value).IsRepeatedAtLeastTwice().ShouldBeFalse();
}