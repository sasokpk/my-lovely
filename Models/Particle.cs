using System.Numerics;

namespace ForeverNow.Models;
class Particle
{
    public Vector2 Position { get; set; }
    public Vector2 Velocity { get; set; }
    
    public double size { get; set; }
    public double opacity { get; set; }
    public double lifetime { get; set; }
    public double lifetimeMax { get; set; }
    public double lifetimeMin { get; set; }
}