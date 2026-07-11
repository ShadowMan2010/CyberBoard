using CyberBoard.Core.Enums;

namespace CyberBoard.Core.Models;

public class Stroke
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public List<StylusPoint> Points { get; set; } = [];
    public string Color { get; set; } = "#FFFFFF";
    public double Thickness { get; set; } = 2.0;
    public DrawingTools ToolType { get; set; } = DrawingTools.Pen;
    public double Opacity { get; set; } = 1.0;
    public bool IsComplete { get; set; }
    public (double X, double Y, double Width, double Height) BoundingRect { get; set; }

    public double VelocitySmoothingWindow { get; set; } = 50.0;
    public double CurrentVelocity { get; set; }
    public double AverageVelocity { get; set; }
    public double MinThickness { get; set; }
    public double MaxThickness { get; set; }
    public bool VelocityThicknessEnabled { get; set; }

    public int PointCount => Points.Count;

    public double TotalLength
    {
        get
        {
            double length = 0;
            for (int i = 1; i < Points.Count; i++)
                length += Points[i].DistanceTo(Points[i - 1]);
            return length;
        }
    }

    public void CalculateBoundingRect()
    {
        if (Points.Count == 0) return;
        double minX = double.MaxValue, minY = double.MaxValue;
        double maxX = double.MinValue, maxY = double.MinValue;
        foreach (var p in Points)
        {
            if (p.X < minX) minX = p.X;
            if (p.Y < minY) minY = p.Y;
            if (p.X > maxX) maxX = p.X;
            if (p.Y > maxY) maxY = p.Y;
        }
        BoundingRect = (minX, minY, maxX - minX, maxY - minY);
    }

    public void CalculateVelocities()
    {
        if (Points.Count < 2) return;
        var velocities = new List<double>();
        for (int i = 1; i < Points.Count; i++)
        {
            double dist = Points[i].DistanceTo(Points[i - 1]);
            double dt = (Points[i].Timestamp - Points[i - 1].Timestamp) / 1000.0;
            if (dt > 0) velocities.Add(dist / dt);
        }
        if (velocities.Count > 0)
        {
            CurrentVelocity = velocities[^1];
            AverageVelocity = velocities.Average();
        }
    }
}
