public abstract class SolutionBase<TResult> : ISolution
{
    public StringResult Run(string input) => Format(Solve(input));
    
    public abstract TResult Solve(string input);

    StringResult Format(TResult result)
    {
        return result switch
        {
            IntResult intResult => new(intResult.Part1.ToString(), intResult.Part2.ToString()),
            LongResult longResult => new(longResult.Part1.ToString(), longResult.Part2.ToString()),
            _ => throw new NotImplementedException()
        };
    }
}