using System.Numerics;

namespace AOC;

public class Grid<T>
{
    private Dictionary<Complex, T> grid;
    
    public IReadOnlyDictionary<Complex, T> InnerGrid => grid;

    public int Height  { get; private set; }
    
    public int Width { get; private set; }

    public Grid(T[][] input)
    {
        Height = input.Length;
        Width = input[0].Length;
        grid = Enumerable.Range(0, Height)
            .SelectMany(y => Enumerable.Range(0, Width).Select(x => (new Complex(x, y), input[y][x])))
            .ToDictionary(x =>  x.Item1, x => x.Item2);
    }

    public T? GetValueOrDefault(Complex position) => 
        grid.GetValueOrDefault(position);

    public IEnumerable<Complex> GetPositionsOfType(T type) =>
        grid.Where(x => EqualityComparer<T>.Default.Equals(x.Value, type))
            .Select(x => x.Key);
}