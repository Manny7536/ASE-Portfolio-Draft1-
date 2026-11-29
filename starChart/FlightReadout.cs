using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Media.Media3D;

namespace starChart;

/// <summary>
/// Formats flight-mode information for display.
/// </summary>
public static class FlightReadout
{
    private const double ParsecsToLightYears = 3.26156;
    private const double DegreesPerRadian = 180 / Math.PI;

    /// <summary>
    /// Formats the current flight state and nearest-star information.
    /// </summary>
    /// <param name="position">The ship's position in parsecs.</param>
    /// <param name="forward">The ship's forward direction.</param>
    /// <param name="speed">The ship's speed in parsecs per second.</param>
    /// <param name="stars">The stars to search for the nearest star.</param>
    /// <returns>A multi-line flight-mode readout.</returns>
    public static string Format(
        Point3D position,
        Vector3D forward,
        double speed,
        IReadOnlyList<Star> stars)
    {
        ArgumentNullException.ThrowIfNull(stars);

        double forwardLength = forward.Length;
        double bearing = 0;
        double path = 0;

        if (forwardLength > double.Epsilon)
        {
            bearing = Math.Atan2(forward.Y, forward.X) * DegreesPerRadian;

            if (bearing < 0)
            {
                bearing += 360;
            }

            path = Math.Asin(
                Math.Clamp(forward.Z / forwardLength, -1, 1)) * DegreesPerRadian;
        }

        Star? nearestStar = null;
        double nearestDistanceSquared = double.PositiveInfinity;

        foreach (Star star in stars)
        {
            double dx = star.X - position.X;
            double dy = star.Y - position.Y;
            double dz = star.Z - position.Z;
            double distanceSquared = dx * dx + dy * dy + dz * dz;

            if (distanceSquared < nearestDistanceSquared)
            {
                nearestDistanceSquared = distanceSquared;
                nearestStar = star;
            }
        }

        StringBuilder readout = new();

        readout.AppendLine("FLIGHT MODE");
        readout.AppendLine(
            string.Format(
                CultureInfo.InvariantCulture,
                "SPEED: {0:0.00} parsecs/second",
                speed));
        readout.AppendLine(
            string.Format(
                CultureInfo.InvariantCulture,
                "HEADING: {0:0.00}°",
                bearing));
        readout.AppendLine(
            string.Format(
                CultureInfo.InvariantCulture,
                "PATH: {0:0.00}°",
                path));

        if (nearestStar is null)
        {
            readout.Append("NEAREST STAR: None");
        }
        else
        {
            double nearestDistanceLightYears =
                Math.Sqrt(nearestDistanceSquared) * ParsecsToLightYears;

            readout.AppendLine($"NEAREST STAR: {nearestStar.DisplayName}");
            readout.Append(
                string.Format(
                    CultureInfo.InvariantCulture,
                    "DISTANCE: {0:0.00} light-years",
                    nearestDistanceLightYears));
        }

        return readout.ToString();
    }
}