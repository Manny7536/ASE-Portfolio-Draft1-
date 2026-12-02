This document provides the record of the use of selected Artificial Intelligence (AI) during the development of the 3D Star Chart application i.e 01Assingment1_AIprogramming_3DstarChart.

It contains the prompts submitted to AI, the complete responses received, generated source code, explanations, critical evaluations, debugging activities and corrections.

All significant AI interactions will be documented in chronological order to demonstrate how AI was used as a development assistant rather than as a replacement for independent programming and problem-solving.

All generated code will reviewed, tested and modified where necessary before being incorporated into the project.

# AI Programming Log

## Feature 1: The Star Chart 

Branch: `feature1-create-star-chart`
AI tools: GitHub Copilot (model: GPT-5.6 Luna) 

---
## 1.1 Star class implementation

Star.cs class was created within the StarChart3D.Models, where following instructions were entered and saved as comments.

### Star.cs 

``` 
// Namespace: StarChart3D.Models (WPF, .NET 10)
// Star: one row from an HYG-style star catalogue CSV.
// Do not load or parse files here.
// Values are set when the star is created and cannot be changed afterwards.

// Identity: id (required), proper name (may be missing).
// Do not generate display or catalogue names yet.

// Catalogue numbers: hip, hd, gl. All optional, so don't use 0 for missing.

// Position: x, y, z and dist, all in parsecs. x, y and z are required.
// dist of 100000 or more means unknown or doubtful: treat it as missing.
// Also provide distance in light years, missing if dist is missing.

// Light: mag, absmag, spect, ci, lum. All optional.

// Naming and multiple systems: bayer, flam, con (for naming later),
// comp_primary (id of the system's primary star). All optional.

// Blank optional values must be null, never 0 or an empty string.

// Add XML documentation to every public member.
```

### Copilot Promt 1
<i> Implement the Star class in this file by following its comments. Keep my comments, and don't add anything they don't ask for. Don't load or parse files, and don't generate names. After the code, briefly explain your design choices and list any assumptions you made.```</i>


### Copilot Response 1
```// Namespace: StarChart3D.Models (WPF, .NET 10)
// Star: one row from an HYG-style star catalogue CSV.
// Do not load or parse files here.
// Values are set when the star is created and cannot be changed afterwards.

// Identity: id (required), proper name (may be missing).
// Do not generate display or catalogue names yet.

// Catalogue numbers: hip, hd, gl. All optional, so don't use 0 for missing.

// Position: x, y, z and dist, all in parsecs. x, y and z are required.
// dist of 100000 or more means unknown or doubtful: treat it as missing.
// Also provide distance in light years, missing if dist is missing.

// Light: mag, absmag, spect, ci, lum. All optional.

// Naming and multiple systems: bayer, flam, con (for naming later),
// comp_primary (id of the system's primary star). All optional.

// Blank optional values must be null, never 0 or an empty string.

// Add XML documentation to every public member.

namespace StarChart3D.Models;

/// <summary>
/// Represents one star from an HYG-style star catalogue.
/// </summary>
public sealed class Star
{
    private const double ParsecToLightYears = 3.26156;

    /// <summary>
    /// Creates a star with its catalogue values.
    /// </summary>
    /// <param name="id">The required catalogue identifier.</param>
    /// <param name="x">The x-coordinate in parsecs.</param>
    /// <param name="y">The y-coordinate in parsecs.</param>
    /// <param name="z">The z-coordinate in parsecs.</param>
    /// <param name="proper">The proper name, if available.</param>
    /// <param name="hip">The Hipparcos catalogue number, if available.</param>
    /// <param name="hd">The Henry Draper catalogue number, if available.</param>
    /// <param name="gl">The Gliese catalogue designation, if available.</param>
    /// <param name="dist">The distance in parsecs, if known.</param>
    /// <param name="mag">The apparent magnitude, if available.</param>
    /// <param name="absmag">The absolute magnitude, if available.</param>
    /// <param name="spect">The spectral classification, if available.</param>
    /// <param name="ci">The colour index, if available.</param>
    /// <param name="lum">The luminosity, if available.</param>
    /// <param name="bayer">The Bayer designation, if available.</param>
    /// <param name="flam">The Flamsteed designation, if available.</param>
    /// <param name="con">The constellation, if available.</param>
    /// <param name="compPrimary">The identifier of the system's primary star, if available.</param>
    public Star(
        int id,
        double x,
        double y,
        double z,
        string? proper = null,
        int? hip = null,
        int? hd = null,
        string? gl = null,
        double? dist = null,
        double? mag = null,
        double? absmag = null,
        string? spect = null,
        double? ci = null,
        double? lum = null,
        string? bayer = null,
        int? flam = null,
        string? con = null,
        int? compPrimary = null)
    {
        Id = id;
        X = x;
        Y = y;
        Z = z;
        Proper = Normalize(proper);
        Hip = hip;
        Hd = hd;
        Gl = Normalize(gl);
        Dist = dist is >= 100000 ? null : dist;
        DistanceLightYears = Dist * ParsecToLightYears;
        Mag = mag;
        Absmag = absmag;
        Spect = Normalize(spect);
        Ci = ci;
        Lum = lum;
        Bayer = Normalize(bayer);
        Flam = flam;
        Con = Normalize(con);
        CompPrimary = compPrimary;
    }

    /// <summary>Gets the required catalogue identifier.</summary>
    public int Id { get; }

    /// <summary>Gets the proper name, or <see langword="null"/> when unavailable.</summary>
    public string? Proper { get; }

    /// <summary>Gets the Hipparcos catalogue number, or <see langword="null"/> when unavailable.</summary>
    public int? Hip { get; }

    /// <summary>Gets the Henry Draper catalogue number, or <see langword="null"/> when unavailable.</summary>
    public int? Hd { get; }

    /// <summary>Gets the Gliese catalogue designation, or <see langword="null"/> when unavailable.</summary>
    public string? Gl { get; }

    /// <summary>Gets the x-coordinate in parsecs.</summary>
    public double X { get; }

    /// <summary>Gets the y-coordinate in parsecs.</summary>
    public double Y { get; }

    /// <summary>Gets the z-coordinate in parsecs.</summary>
    public double Z { get; }

    /// <summary>Gets the distance in parsecs, or <see langword="null"/> when unknown or doubtful.</summary>
    public double? Dist { get; }

    /// <summary>Gets the distance in light years, or <see langword="null"/> when the distance is unavailable.</summary>
    public double? DistanceLightYears { get; }

    /// <summary>Gets the apparent magnitude, or <see langword="null"/> when unavailable.</summary>
    public double? Mag { get; }

    /// <summary>Gets the absolute magnitude, or <see langword="null"/> when unavailable.</summary>
    public double? Absmag { get; }

    /// <summary>Gets the spectral classification, or <see langword="null"/> when unavailable.</summary>
    public string? Spect { get; }

    /// <summary>Gets the colour index, or <see langword="null"/> when unavailable.</summary>
    public double? Ci { get; }

    /// <summary>Gets the luminosity, or <see langword="null"/> when unavailable.</summary>
    public double? Lum { get; }

    /// <summary>Gets the Bayer designation, or <see langword="null"/> when unavailable.</summary>
    public string? Bayer { get; }

    /// <summary>Gets the Flamsteed designation, or <see langword="null"/> when unavailable.</summary>
    public int? Flam { get; }

    /// <summary>Gets the constellation, or <see langword="null"/> when unavailable.</summary>
    public string? Con { get; }

    /// <summary>Gets the identifier of the system's primary star, or <see langword="null"/> when unavailable.</summary>
    public int? CompPrimary { get; }

    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }
}
```

### Evaluation of Copilot response 1

I reviewed the code generated by Github Copilot, It does follows what I asked for. The class is in the `StarChart3D.Models` namespace, all values are read-only, and blank text becomes `null` rather than an empty string. A `dist` of 100000 or more is treated as missing, and the distance in light years is `null` whenever the distance is missing. It doesn't load files or generate names. I have not tested or built the project yet.

### Critique of Copilot response 1

The main flaw is that the class checks very little. Copilot treated "treat large distances as missing" as the only rule for `dist`, so a negative distance is accepted as valid. A `NaN` distance is also stored unchanged, because `NaN >= 100000` is false and it passes the check. `x`, `y` and `z` are accepted even if they are `NaN` or infinite. This matters because later features will draw stars at these positions, and a bad coordinate would cause errors far from where it came from. My comments asked for required and optional values but never said what counts as invalid, so part of this is a gap in my own comments.

The text handling is weak. `Normalize` turns blank text into `null` but doesn't trim it, so `" Sirius "` would keep its spaces and cause problems when names are compared or generated later.

The constructor has 18 parameters, and several next to each other have the same type, such as `mag` and `absmag` or `hip` and `hd`. Swapping them would compile without any error. `StarCollection` will need to pass them by name. A star with an unknown distance also keeps its `x`, `y` and `z`, which are probably unreliable, so the loader will have to decide what to do with those stars.

I found these by reading the code, and I will move on to fixing them and perform a test.
