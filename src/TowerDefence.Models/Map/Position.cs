namespace TowerDefence.Models.Map;

// record struct: a value like an int (copied, never shared), equal when X and Y match
public readonly record struct Position(double X, double Y)
{
    public double DistanceTo(Position other)
    {
        double dx = other.X - X;
        double dy = other.Y - Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }
}
