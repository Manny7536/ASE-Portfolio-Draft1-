using System;
using System.Collections.Generic;
using System.Linq;

namespace starChart;

/// <summary>Provides operations for navigating between stars.</summary>
public static class StarNavigator
{
    /// <summary>Finds the closest stars to an origin star.</summary>
    /// <param name="origin">The star from which distance is measured.</param>
    /// <param name="stars">The stars to search.</param>
    /// <param name="count">The maximum number of stars to return.</param>
    /// <returns>The nearest stars, ordered from nearest to farthest.</returns>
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
