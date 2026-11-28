using System.Windows.Media;
using System.Windows.Media.Media3D;
using HelixToolkit.Wpf;

namespace starChart;

/// <summary>Represents a slowly moving field of space dust.</summary>
public sealed class DustField
{
    private const int ParticleCount = 2000;
    private const double BoxHalfSize = 25;
    private const double ParticleSpeed = 1.5;

    private readonly Point3D[] particles = new Point3D[ParticleCount];
    private readonly Random random = new();

    /// <summary>Initializes a dust field centered around the origin.</summary>
    public DustField()
    {
        for (int i = 0; i < particles.Length; i++)
        {
            particles[i] = new Point3D(
                NextCoordinate(),
                NextCoordinate(),
                NextCoordinate());
        }

        Visual = new PointsVisual3D
        {
            Points = new Point3DCollection(particles),
            Color = Colors.DimGray,
            Size = 1
        };
    }

    /// <summary>Gets the single visual containing all dust particles.</summary>
    public PointsVisual3D Visual { get; }

    /// <summary>
    /// Moves the particles using elapsed time and recycles particles outside the camera box.
    /// </summary>
    /// <param name="camera">The current perspective camera.</param>
    /// <param name="elapsedSeconds">The elapsed time since the previous update.</param>
    public void Update(PerspectiveCamera camera, double elapsedSeconds)
    {
        if (elapsedSeconds <= 0)
        {
            return;
        }

        Vector3D lookDirection = camera.LookDirection;
        lookDirection.Normalize();
        Vector3D rightDirection = Vector3D.CrossProduct(lookDirection, camera.UpDirection);
        rightDirection.Normalize();
        Vector3D upDirection = Vector3D.CrossProduct(rightDirection, lookDirection);
        upDirection.Normalize();
        Vector3D movement = -lookDirection * (ParticleSpeed * elapsedSeconds);

        for (int i = 0; i < particles.Length; i++)
        {
            particles[i] += movement;
            Vector3D relativePosition = particles[i] - camera.Position;
            double horizontal = Vector3D.DotProduct(relativePosition, rightDirection);
            double vertical = Vector3D.DotProduct(relativePosition, upDirection);
            double depth = Vector3D.DotProduct(relativePosition, lookDirection);

            if (Math.Abs(horizontal) > BoxHalfSize ||
                Math.Abs(vertical) > BoxHalfSize ||
                depth < 0 ||
                depth > BoxHalfSize)
            {
                particles[i] = RecycleParticle(camera.Position, lookDirection, rightDirection, upDirection);
            }
        }

        Visual.Points = new Point3DCollection(particles);
    }

    private Point3D RecycleParticle(
        Point3D cameraPosition,
        Vector3D lookDirection,
        Vector3D rightDirection,
        Vector3D upDirection)
    {
        return cameraPosition
            + lookDirection * (random.NextDouble() * BoxHalfSize)
            + rightDirection * NextCoordinate()
            + upDirection * NextCoordinate();
    }

    private double NextCoordinate()
    {
        return (random.NextDouble() * 2 - 1) * BoxHalfSize;
    }
}
