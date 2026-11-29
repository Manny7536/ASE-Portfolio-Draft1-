using System;
using System.Windows.Media.Media3D;

namespace starChart;

/// <summary>
/// Represents a spaceship flight model without UI or camera behavior.
/// </summary>
public sealed class Spaceship
{
    private const double MaxSpeed = 3;
    private const double Acceleration = 1;
    private const double TurnRateDegreesPerSecond = 60;
    private const double Tolerance = 1e-12;

    /// <summary>
    /// Initializes a spaceship at the origin facing along the negative Z axis.
    /// </summary>
    public Spaceship()
    {
        Reset(
            new Point3D(0, 0, 0),
            new Vector3D(0, 0, -1),
            new Vector3D(0, 1, 0));
    }

    /// <summary>
    /// Gets the spaceship's position in parsecs.
    /// </summary>
    public Point3D Position { get; private set; }

    /// <summary>
    /// Gets the spaceship's normalized forward direction.
    /// </summary>
    public Vector3D Forward { get; private set; }

    /// <summary>
    /// Gets the spaceship's normalized up direction.
    /// </summary>
    public Vector3D Up { get; private set; }

    /// <summary>
    /// Gets the spaceship's speed in parsecs per second.
    /// </summary>
    public double Speed { get; private set; }

    /// <summary>
    /// Resets the spaceship's position and orientation and stops it.
    /// </summary>
    /// <param name="position">
    /// The new position.
    /// </param>
    /// <param name="forward">
    /// The new forward direction.
    /// </param>
    /// <param name="up">
    /// The new up direction.
    /// </param>
    public void Reset(Point3D position, Vector3D forward, Vector3D up)
    {
        Position = position;
        SetOrientation(forward, up);
        Speed = 0;
    }

    /// <summary>
    /// Accelerates or brakes the spaceship for the elapsed time.
    /// </summary>
    /// <param name="direction">
    /// An acceleration input between -1 and 1.
    /// </param>
    /// <param name="elapsedSeconds">
    /// The elapsed time in seconds.
    /// </param>
    public void Throttle(double direction, double elapsedSeconds)
    {
        if (elapsedSeconds <= 0)
        {
            return;
        }

        Speed = Math.Clamp(
            Speed + Math.Clamp(direction, -1, 1) * Acceleration * elapsedSeconds,
            0,
            MaxSpeed);
    }

    /// <summary>
    /// Turns the spaceship around its own yaw, pitch, and roll axes.
    /// </summary>
    /// <param name="yawInput">
    /// The yaw input between -1 and 1.
    /// </param>
    /// <param name="pitchInput">
    /// The pitch input between -1 and 1.
    /// </param>
    /// <param name="rollInput">
    /// The roll input between -1 and 1.
    /// </param>
    /// <param name="elapsedSeconds">
    /// The elapsed time in seconds.
    /// </param>
    public void Turn(
        double yawInput,
        double pitchInput,
        double rollInput,
        double elapsedSeconds)
    {
        if (elapsedSeconds <= 0)
        {
            return;
        }

        Vector3D forward = Forward;
        Vector3D up = Up;
        double turnAngle = TurnRateDegreesPerSecond * elapsedSeconds;

        RotateOrientation(
            ref forward,
            ref up,
            up,
            Math.Clamp(yawInput, -1, 1) * turnAngle);

        Vector3D right = Vector3D.CrossProduct(forward, up);
        right.Normalize();

        RotateOrientation(
            ref forward,
            ref up,
            right,
            Math.Clamp(pitchInput, -1, 1) * turnAngle);

        RotateOrientation(
            ref forward,
            ref up,
            forward,
            Math.Clamp(rollInput, -1, 1) * turnAngle);

        SetOrientation(forward, up);
    }

    /// <summary>
    /// Stops the spaceship without changing its position or orientation.
    /// </summary>
    public void Stop()
    {
        Speed = 0;
    }

    /// <summary>
    /// Moves the spaceship forward for the elapsed time.
    /// </summary>
    /// <param name="elapsedSeconds">
    /// The elapsed time in seconds.
    /// </param>
    public void Update(double elapsedSeconds)
    {
        if (elapsedSeconds <= 0)
        {
            return;
        }

        Position += Forward * Speed * elapsedSeconds;
    }

    private void SetOrientation(Vector3D forward, Vector3D up)
    {
        if (forward.LengthSquared < double.Epsilon)
        {
            forward = new Vector3D(0, 0, -1);
        }

        forward.Normalize();

        Vector3D right = Vector3D.CrossProduct(forward, up);

        if (right.LengthSquared < double.Epsilon)
        {
            right = Vector3D.CrossProduct(
                forward,
                new Vector3D(0, 1, 0));

            if (right.LengthSquared < double.Epsilon)
            {
                right = Vector3D.CrossProduct(
                    forward,
                    new Vector3D(1, 0, 0));
            }
        }

        right.Normalize();
        up = Vector3D.CrossProduct(right, forward);
        up.Normalize();

        Forward = forward;
        Up = up;
    }

    private static void RotateOrientation(
        ref Vector3D forward,
        ref Vector3D up,
        Vector3D axis,
        double angle)
    {
        if (Math.Abs(angle) < double.Epsilon)
        {
            return;
        }

        axis.Normalize();

        Matrix3D matrix = Matrix3D.Identity;
        matrix.Rotate(new Quaternion(axis, angle));

        forward = matrix.Transform(forward);
        up = matrix.Transform(up);
    }
}