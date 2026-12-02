namespace Day1;

public enum Direction
{
    Left = 'L',
    Right = 'R'
}

public record Rotation(Direction Direction, int Movement)
{
    public static Rotation Create(string line) => 
        new((Direction)line[0], int.Parse(line[1..]));
} 