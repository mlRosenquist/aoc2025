using System.Diagnostics;
using AOC;

public class Program
{

    public static void Main(string[] args)
    {
        var day = GetDay(args);
        var solution = GetSolution(day);
        var input = InputHelpers.ReadAllInputText();
        var stopWatch = new Stopwatch();
        
        stopWatch.Start();
        var result = solution.Run(input);
        stopWatch.Stop();
        
        Console.WriteLine(stopWatch.Elapsed);
        Console.WriteLine($"Part1: {result.Part1}");
        Console.WriteLine($"Part2: {result.Part2}");
    }

    private static Day GetDay(string[] args)
    {
        if (args.Length < 1)
        {
            throw new ArgumentOutOfRangeException();
        }
        
        var day = args[0];

        return day.ToLower() switch
        {
            "day1" => Day.Day1,
            "day2" => Day.Day2,
            "day3" => Day.Day3,
            "day4" => Day.Day4,
            "day5" => Day.Day5,
            "day6" => Day.Day6,
            "day7" => Day.Day7,
            "day8" => Day.Day8,
            "day9" => Day.Day9,
            "day10" => Day.Day10,
            "day11" => Day.Day11,
            "day12" => Day.Day12,
            _ => throw new ArgumentOutOfRangeException()
        };
    }
    
    private static ISolution GetSolution(Day day)
    {
        return day switch
        {
            Day.Day1 => new Day1.Solution(),
            Day.Day2 => new Day2.Solution(),
            Day.Day3 => new Day3.Solution(),
            Day.Day4 => new Day4.Solution(),
            Day.Day5 => new Day5.Solution(),
            Day.Day6 => new Day6.Solution(),
            Day.Day7 => new Day7.Solution(),
            _ => throw new ArgumentOutOfRangeException()
        };
    }
}
