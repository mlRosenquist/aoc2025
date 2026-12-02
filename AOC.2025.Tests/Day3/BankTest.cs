using Shouldly;

namespace Day3;

public static class BankTest
{
    [Fact]
    public static void GivenInput_WhenCreating_ThenCreated()
    {
        var input = "123";
        
        var result = Bank.Create(input);
        
        result.ShouldBeEquivalentTo(new Bank([new('1'), new('2'), new('3')]));
    }

    [Theory]
    [InlineData("987654321111111", 2, 98)]
    [InlineData("811111111111119", 2, 89)]
    [InlineData("234234234234278", 2, 78)]
    [InlineData("818181911112111", 2, 92)]
    [InlineData("987654321111111", 12, 987654321111)]
    [InlineData("811111111111119", 12, 811111111119)]
    [InlineData("234234234234278", 12, 434234234278)]
    [InlineData("818181911112111", 12, 888911112111)]
    public static void GivenBank_WhenGettingLargestJoltage_ThenLargestVoltage(string input, int amountBatteries, long expected)
    {
        var bank = Bank.Create(input);

        var result = bank.GetLargestJoltage(amountBatteries);
        
        result.ShouldBe(expected);
    }
    
}