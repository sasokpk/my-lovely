using System.Numerics;
using ForeverNow.Models;

namespace ForeverNow.Engine;

class ParticleEngine
{
    public List<Particle> Particles { get; } = [];
    public int width = 1920;
    public int height = 1080;
    public void Spawn(int n)
    {
        for (int i = 0; i < n; i++)
        {
            Particle particle = new Particle();
            particle.Position = new Vector2((float)Random.Shared.NextDouble() * width,
                (float)Random.Shared.NextDouble() * height);
            particle.Velocity = new Vector2(
                RandomRange(-8f, 8f),
                RandomRange(-20f, -5f)
            );
            particle.size = RandomRange(0.5f, 3f);
            particle.lifetimeMax = RandomRange(5f, 15f);
            particle.lifetime = particle.lifetimeMax;
            particle.opacity = 1f;
            Particles.Add(particle);
        }
    }
    
    private static float RandomRange(float min, float max)
    {
        return min + Random.Shared.NextSingle() * (max - min);
    }
    
    public void Update(double deltaTime)
    {
        for (int i = Particles.Count - 1; i >= 0; i--)
        {
            var a = Particles[i];
            a.lifetime -= deltaTime;
            a.opacity = Math.Clamp(
                a.lifetime / a.lifetimeMax,
                0f,
                1f
            );
            if (a.lifetime < 0) Particles.Remove(a);
            a.Position += a.Velocity * (float)deltaTime;;
            if (a.lifetime <= 0 ||
                a.Position.X > width ||
                a.Position.X < 0 ||
                a.Position.Y < 0 ||
                a.Position.Y > height)
            {
                Particles.RemoveAt(i);
                continue;
            }
            if (Particles.Count < 150)
            {
                Spawn(150 - Particles.Count);
            }
        }
    }

    public void Clear()
    {
        Particles.Clear();
    }

    public void Resize(int width1, int height1)
    {
        width = width1;
        height = height1;
    }
}