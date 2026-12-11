using System;
using static System.Console;

namespace Task3;

class Vector
{
    private double X;
    private double Y;

    public Vector()
    {
        X = 0;
        Y = 0;
    }

    public Vector(double x, double y)
    {
        X = x;
        Y = y;
    }

    public static Vector operator +(Vector a, Vector b)
    {
        return new Vector(a.X + b.X, a.Y + b.Y);
    }

    public static Vector operator -(Vector a, Vector b)
    {
        return new Vector(a.X - b.X, a.Y - b.Y);
    }

    public override string ToString()
    {
        return $"({X}; {Y})";
    }

    public override bool Equals(object? obj)
    {
        if (obj is Vector other)
            return X == other.X && Y == other.Y;

        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y);
    }
}

class t3
{
    static void Main(string[] args)
    {
        var a = new Vector(3, 4);
        var b = new Vector(1, 2);
        var c = new Vector(3, 4);
        var empty = new Vector();

        WriteLine($"a: {a}");
        WriteLine($"b: {b}");
        WriteLine($"Пустой вектор: {empty}");
        WriteLine();

        WriteLine($"a + b = {a + b}");
        WriteLine($"a - b = {a - b}");
        WriteLine();

        WriteLine($"a и c (одинаковые координаты): {a.Equals(c)}");
        WriteLine($"a и b (разные координаты): {a.Equals(b)}");
    }
}