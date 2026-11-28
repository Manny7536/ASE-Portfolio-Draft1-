using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace starChart;

/// <summary>Provides operations for navigating between stars.</summary>
public static class StarNavigator
{
    private const double ParsecsToLightYears = 3.26156;

    /// <summary>Describes a star's distance and direction from an origin star.</summary>
    /// <param name="Star">The measured star.</param>
    /// <param name="DistanceLightYears">The distance in light-years.</param>
    /// <param name="BearingDegrees">The bearing in degrees.</param>
    /// <param name="PathDegrees">The path angle in degrees.</param>
    public sealed record StarReading(
        Star Star,
        double DistanceLightYears,
        double BearingDegrees,
        double PathDegrees)
    {
        /// <summary>Gets the formatted distance and direction summary.</summary>
        public string Summary => string.Format(
            CultureInfo.InvariantCulture,
            "{0:0.00} ly | BRG {1:0}\u00B0 | PTH {2:0}\u00B0",
            DistanceLightYears,
            BearingDegrees,
            PathDegrees);
    }

    /// <summary>Measures the distance and direction from one star to another.</summary>
    /// <param name="origin">The origin star.</param>
    /// <param name="target">The target star.</param>
    /// <returns>The target star's distance, bearing, and path angle.</returns>
    public static StarReading Measure(Star origin, Star target)
    {
        ArgumentNullException.ThrowIfNull(origin);
        ArgumentNullException.ThrowIfNull(target);

        double dx = target.X - origin.X;
        double dy = target.Y - origin.Y;
        double dz = target.Z - origin.Z;
        double parsecDistance = Math.Sqrt(dx * dx + dy * dy + dz * dz);

        if (parsecDistance == 0)
        {
            return new StarReading(target, 0, 0, 0);
        }

        double bearing = Math.Atan2(dy, dx) * 180 / Math.PI;
        if (bearing < 0)
        {
            bearing += 360;
        }

        double path = Math.Asin(Math.Clamp(dz / parsecDistance, -1, 1)) * 180 / Math.PI;
        return new StarReading(target, parsecDistance * ParsecsToLightYears, bearing, path);
    }



    /// <summary>Finds the closest stars to an origin star.</summary>
    /// <param name="origin">The star from which distance is measured.</param>
    /// <param name="stars">The stars to search.</param>
    /// <param name="count">The maximum number of stars to return.</param> 
    /// <returns>The nearest stars, ordered from nearest to farthest.</returns>

    // Add a record StarReading(Star Star, double DistanceLightYears,
    // double BearingDegrees, double PathDegrees), with a formatted Summary property:
    // "4.23 ly | BRG 123° | PTH -45°" (distance to 2 decimals).
    // Add Measure(Star origin, Star target): dx,dy,dz = target - origin.
    // Distance = length in parsecs * 3.26156 (named constant).
    // Bearing = atan2(dy, dx) in degrees, normalised to 0..360.
    // Path = asin(dz / length in parsecs) in degrees; handle zero length.
    // Add XML documentation.

    public static IReadOnlyList<Star> FindNearest(Star origin, IEnumerable<Star> stars, int count)
    {
        ArgumentNullException.ThrowIfNull(origin);
        ArgumentNullException.ThrowIfNull(stars);

        if (count <= 0)
        {
            return Array.Empty<Star>();
        }

        return stars
            .Where(star => star.Id != origin.Id)
            .Select(star => new
            {
                Star = star,
                DistanceSquared =
                    Math.Pow(star.X - origin.X, 2) +
                    Math.Pow(star.Y - origin.Y, 2) +
                    Math.Pow(star.Z - origin.Z, 2)
            })
            .OrderBy(item => item.DistanceSquared)
            .Take(count)
            .Select(item => item.Star)
            .ToArray();
    }
}
