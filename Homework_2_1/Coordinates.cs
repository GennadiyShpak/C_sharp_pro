namespace Homework;

public struct Coordinates
{
    public double X { get; }
    public double Y { get; }

    public double Z { get;}

    public Coordinates(double x, double y, double z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    public double GetDistance(Coordinates other) {
        return Math.Sqrt(GetSquaredDifference(X, other.X) + GetSquaredDifference(Y, other.Y) + GetSquaredDifference(Z, other.Z));
    }

    private double GetSquaredDifference(double coordinate1, double coordinate2) {
        return Math.Pow(coordinate1 - coordinate2, 2);
    }
}