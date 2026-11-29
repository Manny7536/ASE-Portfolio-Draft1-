using System;
using System.Windows.Media.Media3D;

namespace starChart;

/// <summary>
/// Provides steering logic for automatically flying a spaceship toward a star.
/// </summary>
public sealed class Autopilot
{
    private const double StopDistanceParsecs = 1;
    private const double ArrivalToleranceParsecs = 0.05;
    private const double MaximumSteeringAngleDegrees = 30;
    private const double DesiredSpeedFactor = 0.3;
    private const double MinimumDesiredSpeed = 0.1;
    private const double MaximumDesiredSpeed = 3;
    private const double RadiansToDegrees = 180 / Math.PI;

    /// <summary>
    /// Gets the current target star.
    /// </summary>
    public Star? Target { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the autopilot is engaged.
    /// </summary>
    public bool IsEngaged { get; private set; }

    /// <summary>
    /// Engages the autopilot for a target star.
    /// </summary>
    /// <param name="target">
    /// The star to approach.
    /// </param>
    public void Engage(Star target)
    {
        ArgumentNullException.ThrowIfNull(target);

        Target = target;
        IsEngaged = true;
    }

    /// <summary>
    /// Cancels the autopilot and clears its target.
    /// </summary>
    public void Cancel()
    {
        Target = null;
        IsEngaged = false;
    }

    /// <summary>
    /// Steers the spaceship toward the target for the elapsed time.
    /// </summary>
    /// <param name="ship">
    /// The spaceship to control.
    /// </param>
    /// <param name="elapsedSeconds">
    /// The elapsed time in seconds.
    /// </param>
    public void Update(Spaceship ship, double elapsedSeconds)
    {
        ArgumentNullException.ThrowIfNull(ship);

        if (!IsEngaged || Target is null || elapsedSeconds <= 0)
        {
            return;
        }

        Vector3D direction = new(
            Target.X - ship.Position.X,
            Target.Y - ship.Position.Y,
            Target.Z - ship.Position.Z);

        double distance = direction.Length;
        double remaining = distance - StopDistanceParsecs;

        if (remaining <= ArrivalToleranceParsecs)
        {
            ship.Stop();
            Cancel();
            return;
        }

        Vector3D right = Vector3D.CrossProduct(ship.Forward, ship.Up);
        right.Normalize();

        double x = Vector3D.DotProduct(direction, right);
        double y = Vector3D.DotProduct(direction, ship.Up);
        double z = Vector3D.DotProduct(direction, ship.Forward);

        double yawError =
            Math.Atan2(-x, z) * RadiansToDegrees;

        double pitchError =
            Math.Atan2(y, Math.Sqrt(x * x + z * z)) * RadiansToDegrees;

        double yawInput = Math.Clamp(
            yawError / MaximumSteeringAngleDegrees,
            -1,
            1);

        double pitchInput = Math.Clamp(
            pitchError / MaximumSteeringAngleDegrees,
            -1,
            1);

        bool angleTooLarge =
            Math.Abs(yawError) > MaximumSteeringAngleDegrees ||
            Math.Abs(pitchError) > MaximumSteeringAngleDegrees;

        double desiredSpeed = angleTooLarge
            ? 0
            : Math.Clamp(
                DesiredSpeedFactor * remaining,
                MinimumDesiredSpeed,
                MaximumDesiredSpeed);

        double throttleInput = desiredSpeed > ship.Speed
            ? 1
            : desiredSpeed < ship.Speed
                ? -1
                : 0;

        ship.Turn(
            yawInput,
            pitchInput,
            0,
            elapsedSeconds);

        ship.Throttle(
            throttleInput,
            elapsedSeconds);
    }
}