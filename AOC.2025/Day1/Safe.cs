using System.Collections.Immutable;

namespace Day1;

public class Safe
{
    private const int dialPositions = 100;

    public int Dial { get; private set; }

    public int ZeroExacts { get; private set; }
    
    public int ZeroTicks { get; private set; }

    public Safe(int dial)
    {
        Dial = dial;
    }
    
    public void Rotate(ImmutableArray<Rotation> rotations)
    {
        foreach (var (dir, movement) in rotations)
        {
            var (dial, zeroTicks) = dir switch
            {
                Direction.Left => RotateLeft(movement),
                Direction.Right => RotateRight(movement),
                _ => throw new ArgumentOutOfRangeException()
            };

            if (dial == 0)
            {
                ZeroExacts++;
            }
            Dial = dial;
            ZeroTicks += zeroTicks;
        }
    }
    
    RotationResponse RotateRight(int movement)
    {
        var sum = Dial + movement;
        if (sum < dialPositions)
        {
            return new(sum, 0);
        }

        return new(sum % dialPositions, sum / dialPositions);
    }

    RotationResponse RotateLeft(int movement)
    {
        var newDial = Dial - movement;

        if (newDial > 0)
        {
            return new(newDial, 0);
        }
        if (newDial == 0)
        {
            return new(newDial, 1);
        }
    
        if (newDial > -dialPositions && Dial != 0)
        {
            return new(dialPositions - Math.Abs(newDial), 1);
        }
    
        var movementModularized = movement % dialPositions;
        var zeroTicks = Math.Abs(movement / dialPositions) +  (movementModularized >= Dial && Dial != 0 ? 1 : 0);
        newDial %= dialPositions;

        if(newDial == 0)
        {
            return new(0, zeroTicks);
        }
        
        return new(dialPositions - -newDial, zeroTicks);
    }

    sealed record RotationResponse(int Dial, int ZeroTicks);
}