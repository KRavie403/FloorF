using System;

public readonly struct Plate : IEquatable<Plate>
{
    public const int LENGTH = 3;
    public const char FLOOR_F = 'F';

    private readonly char _first;
    private readonly char _second;
    private readonly char _third;

    public Plate(char first, char second, char third)
    {
        _first = first;
        _second = second;
        _third = third;
    }

    public string Text => new string(new[] { _first, _second, _third });
    public int DigitSum => ToDigit(_first) + ToDigit(_second) + ToDigit(_third);
    public int DoorNumber => ToDigit(_second) * 10 + ToDigit(_third);

    public int MaxRepeat
    {
        get
        {
            int best = 0;
            for (int digit = 0; digit <= 9; digit++)
            {
                int count = CountDigit(digit);
                best = count > best ? count : best;
            }

            return best;
        }
    }

    public static Plate Parse(string text)
    {
        return new Plate(text[0], text[1], text[2]);
    }

    public char GetChar(int position)
    {
        switch (position)
        {
            case 0:
                return _first;
            case 1:
                return _second;
            case 2:
                return _third;
            default:
                throw new ArgumentOutOfRangeException(nameof(position));
        }
    }

    public Plate WithChar(int position, char value)
    {
        switch (position)
        {
            case 0:
                return new Plate(value, _second, _third);
            case 1:
                return new Plate(_first, value, _third);
            case 2:
                return new Plate(_first, _second, value);
            default:
                throw new ArgumentOutOfRangeException(nameof(position));
        }
    }

    public int CountDigit(int digit)
    {
        char target = (char)('0' + digit);
        int count = 0;
        for (int i = 0; i < LENGTH; i++)
        {
            if (GetChar(i) == target)
            {
                count++;
            }
        }

        return count;
    }

    public int CountDifferences(Plate other)
    {
        int count = 0;
        for (int i = 0; i < LENGTH; i++)
        {
            if (GetChar(i) != other.GetChar(i))
            {
                count++;
            }
        }

        return count;
    }

    public bool Equals(Plate other)
    {
        return _first == other._first && _second == other._second && _third == other._third;
    }

    public override bool Equals(object obj)
    {
        return obj is Plate other && Equals(other);
    }

    public override int GetHashCode()
    {
        return (_first << 16) ^ (_second << 8) ^ _third;
    }

    public override string ToString()
    {
        return Text;
    }

    private static int ToDigit(char value)
    {
        return value >= '0' && value <= '9' ? value - '0' : 0;
    }
}
