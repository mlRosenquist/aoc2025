namespace Day2;

public record ProductIdRange(ProductId First, ProductId Last)
{
    public static ProductIdRange Create(string input)
    {
        var split = input.Split('-');
        return new ProductIdRange(new(split[0]), new(split[1]));
    }

    public IEnumerable<ProductId> GetProductIds()
    {
        for (var i = First.ValueLong; i <= Last.ValueLong; i++)
        {
            yield return new(i.ToString());
        }
    }
}