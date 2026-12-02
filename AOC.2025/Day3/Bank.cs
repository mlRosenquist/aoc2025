using System.Collections.Immutable;

namespace Day3;

public record Bank(ImmutableArray<Battery> Batteries)
{
    long Joltage => 
        long.Parse(Batteries.Aggregate("", (a, b) => a + b.Joltage));

    public static Bank Create(string input) => 
        new([.. input.Select(x => new Battery(x))]);

    public long GetLargestJoltage(int amountBatteries) => 
        GetLargestBank(new(0, new Bank([]), amountBatteries))
            .Joltage;

    Bank GetLargestBank(Candidate candidate)
    {
        if (candidate.MissingBatteries == 0)
        {
            return candidate.Bank;
        }
        
        var lastPossibleIndexOfNextBattery = Batteries.Length - candidate.MissingBatteries + 1;
        var possibleNextBatteries = Batteries[candidate.NextIndex..lastPossibleIndexOfNextBattery];
        var maxBattery = possibleNextBatteries.MaxBy(x => x.Joltage);
        var candidates = possibleNextBatteries
            .Zip(Enumerable.Range(0, lastPossibleIndexOfNextBattery))
            .Where(x => maxBattery == x.First)
            .Select(x => new Candidate(
                NextIndex: x.Second + candidate.NextIndex + 1,
                Bank: new(
                    [
                        ..candidate.Bank.Batteries,
                        x.First
                    ]),
                MissingBatteries: candidate.MissingBatteries - 1));

        return candidates.Select(GetLargestBank)
            .MaxBy(x => x.Joltage)!;
    }

    sealed record Candidate(int NextIndex, Bank Bank, int MissingBatteries);
}