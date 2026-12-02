using System.Collections.Immutable;

namespace Day2;

public record ProductId(string Value)
{
    public long ValueLong => long.Parse(Value);
    
    public bool IsRepeatedTwice()
    {
        var length = Value.Length;
        return Value[..(length/2)] == Value[(length/2)..];
    }

    public bool IsRepeatedAtLeastTwice()
    {
        var length = Value.Length;
        for (var i = 1; i <= length/2; i++)
        {
            if (length % i == 0)
            {
                var splits = Split(Value, i).ToImmutableArray();
                if (splits.All(x => x.Equals(splits.First())))
                {
                    return true;
                }
            }
        }

        return false;
    }
    
    IEnumerable<string> Split(string id, int chunkSize)
    {
        for (var i = chunkSize; i <= id.Length; i += chunkSize)
        {
            yield return id[(i - chunkSize)..i];
        }
    }
}