using System.Collections.Immutable;
using System.Numerics;

namespace AOC;

public static class GridDirections
{
    public static Complex North = new Complex(0, -1);
    
    public static Complex East = new Complex(1, 0);
    
    public static Complex South = new Complex(0, 1);
    
    public static Complex West = new Complex(-1, 0);
    
    public static Complex NorthEast = North + East;
    
    public static Complex SouthEast = South + East;
    
    public static Complex NorthWest = North + West;
    
    public static Complex SouthWest = South + West;
    
    public static ImmutableHashSet<Complex> All = [North, East, South, West, NorthEast, SouthEast, NorthWest, SouthWest];
}