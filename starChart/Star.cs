namespace starChart;

/// <summary>
/// Represents one row from an HYG-style star catalogue.
/// </summary>
public class Star
{
    /// <summary>Gets or sets the catalogue identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the Hipparcos catalogue number, when available.</summary>
    public int? Hip { get; set; }

    /// <summary>Gets or sets the Henry Draper catalogue number, when available.</summary>
    public int? Hd { get; set; }

    /// <summary>Gets or sets the Gliese catalogue designation, when available.</summary>
    public string? Gl { get; set; }

    /// <summary>Gets or sets the star's proper name, when available.</summary>
    public string? Proper { get; set; }

    /// <summary>Gets a name suitable for displaying the star.</summary>
    public string DisplayName => string.IsNullOrWhiteSpace(Proper) ? $"Star {Id}" : Proper;

    /// <summary>Gets or sets the x-coordinate in parsecs.</summary>
    public double X { get; set; }

    /// <summary>Gets or sets the y-coordinate in parsecs.</summary>
    public double Y { get; set; }

    /// <summary>Gets or sets the z-coordinate in parsecs.</summary>
    public double Z { get; set; }

    /// <summary>Gets or sets the distance from the Sun in parsecs.</summary>
    public double Dist { get; set; }

    /// <summary>Gets or sets the apparent magnitude.</summary>
    public double Mag { get; set; }

    /// <summary>Gets or sets the absolute magnitude.</summary>
    public double Absmag { get; set; }

    /// <summary>Gets or sets the spectral classification.</summary>
    public string? Spect { get; set; }

    /// <summary>Gets or sets the colour index, when available.</summary>
    public double? Ci { get; set; }

    /// <summary>Gets or sets the luminosity relative to the Sun.</summary>
    public double Lum { get; set; }

    /// <summary>Gets or sets the Bayer designation, when available.</summary>
    public string? Bayer { get; set; }

    /// <summary>Gets or sets the Flamsteed number, when available.</summary>
    public int? Flam { get; set; }

    /// <summary>Gets or sets the constellation abbreviation, when available.</summary>
    public string? Con { get; set; }

    /// <summary>Gets or sets the primary component identifier for a multiple system, when available.</summary>
    public int? CompPrimary { get; set; }
}
