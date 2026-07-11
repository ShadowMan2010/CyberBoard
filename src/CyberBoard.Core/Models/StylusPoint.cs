namespace CyberBoard.Core.Models;

public readonly struct StylusPoint : IEquatable<StylusPoint>
{
    public double X { get; init; }
    public double Y { get; init; }
    public double Pressure { get; init; }
    public double TiltX { get; init; }
    public double TiltY { get; init; }
    public long Timestamp { get; init; }

    public StylusPoint(double x, double y, double pressure = 1.0, double tiltX = 0, double tiltY = 0, long timestamp = 0)
    {
        X = x;
        Y = y;
        Pressure = pressure;
        TiltX = tiltX;
        TiltY = tiltY;
        Timestamp = timestamp;
    }

    public bool Equals(StylusPoint other) =>
        X.Equals(other.X) &&
        Y.Equals(other.Y) &&
        Pressure.Equals(other.Pressure) &&
        TiltX.Equals(other.TiltX) &&
        TiltY.Equals(other.TiltY) &&
        Timestamp == other.Timestamp;

    public override bool Equals(object? obj) => obj is StylusPoint other && Equals(other);
    public override int GetHashCode() => HashCode.Combine(X, Y, Pressure, TiltX, TiltY, Timestamp);
    public override string ToString() => $"({X}, {Y}, P={Pressure:F2})";

    public static bool operator ==(StylusPoint left, StylusPoint right) => left.Equals(right);
    public static bool operator !=(StylusPoint left, StylusPoint right) => !left.Equals(right);

    public double DistanceTo(StylusPoint other) =>
        Math.Sqrt(Math.Pow(X - other.X, 2) + Math.Pow(Y - other.Y, 2));
}
