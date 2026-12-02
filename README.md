# AI Programming Log

This document provides the record of the use of selected Artificial Intelligence (AI) during the development of the 3D Star Chart application i.e 01Assingment1_AIprogramming_3DstarChart.

It contains the prompts submitted to AI, the complete responses received, generated source code, explanations, critical evaluations, debugging activities and corrections.

All significant AI interactions will be documented in chronological order to demonstrate how AI was used as a development assistant rather than as a replacement for independent programming and problem-solving.

All generated code will reviewed, tested and modified where necessary before being incorporated into the project.


## Feature 1: The Star Chart 

Branch: `feature1-create-star-chart`
AI tools: GitHub Copilot (model: GPT-5.6 Luna) 

---
## 1.1 Star Class Implementation

The `Star.cs` class was created inside the `StarChart3D.Models` namespace. The following instructions were entered into the file as comments before asking Copilot to implement the class.

### Design Comments

```csharp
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

### Copilot Prompt 1

```text
Implement the Star class in this file by following its comments. Keep my comments, and don't add anything they don't ask for. Don't load or parse files, and don't generate names. After the code, briefly explain your design choices and list any assumptions you made.
```

### Copilot Response 1

<details>
<summary>Click to expand: Generated <code>Star.cs</code> code</summary>

```csharp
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
    /// <param name="compPrimary">
    /// The identifier of the system's primary star, if available.
    /// </param>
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

    /// <summary>
    /// Gets the proper name, or <see langword="null"/> when unavailable.
    /// </summary>
    public string? Proper { get; }

    /// <summary>
    /// Gets the Hipparcos catalogue number, or <see langword="null"/> when unavailable.
    /// </summary>
    public int? Hip { get; }

    /// <summary>
    /// Gets the Henry Draper catalogue number, or <see langword="null"/> when unavailable.
    /// </summary>
    public int? Hd { get; }

    /// <summary>
    /// Gets the Gliese catalogue designation, or <see langword="null"/> when unavailable.
    /// </summary>
    public string? Gl { get; }

    /// <summary>Gets the x-coordinate in parsecs.</summary>
    public double X { get; }

    /// <summary>Gets the y-coordinate in parsecs.</summary>
    public double Y { get; }

    /// <summary>Gets the z-coordinate in parsecs.</summary>
    public double Z { get; }

    /// <summary>
    /// Gets the distance in parsecs, or <see langword="null"/>
    /// when unknown or doubtful.
    /// </summary>
    public double? Dist { get; }

    /// <summary>
    /// Gets the distance in light years, or <see langword="null"/>
    /// when the distance is unavailable.
    /// </summary>
    public double? DistanceLightYears { get; }

    /// <summary>
    /// Gets the apparent magnitude, or <see langword="null"/> when unavailable.
    /// </summary>
    public double? Mag { get; }

    /// <summary>
    /// Gets the absolute magnitude, or <see langword="null"/> when unavailable.
    /// </summary>
    public double? Absmag { get; }

    /// <summary>
    /// Gets the spectral classification, or <see langword="null"/> when unavailable.
    /// </summary>
    public string? Spect { get; }

    /// <summary>
    /// Gets the colour index, or <see langword="null"/> when unavailable.
    /// </summary>
    public double? Ci { get; }

    /// <summary>
    /// Gets the luminosity, or <see langword="null"/> when unavailable.
    /// </summary>
    public double? Lum { get; }

    /// <summary>
    /// Gets the Bayer designation, or <see langword="null"/> when unavailable.
    /// </summary>
    public string? Bayer { get; }

    /// <summary>
    /// Gets the Flamsteed designation, or <see langword="null"/> when unavailable.
    /// </summary>
    public int? Flam { get; }

    /// <summary>
    /// Gets the constellation, or <see langword="null"/> when unavailable.
    /// </summary>
    public string? Con { get; }

    /// <summary>
    /// Gets the identifier of the system's primary star, or
    /// <see langword="null"/> when unavailable.
    /// </summary>
    public int? CompPrimary { get; }

    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }
}
```

</details>

## Evaluation of Copilot Response 1

I reviewed the code generated by GitHub Copilot. It follows most of the original instructions:

- The class is placed in the `StarChart3D.Models` namespace.
- All properties are read-only, so a `Star` object cannot be changed after creation.
- Blank text values are converted to `null` rather than an empty string.
- A `dist` value of `100000` or more is treated as missing.
- `DistanceLightYears` is `null` whenever `Dist` is missing.
- The class does not load or parse files.
- The class does not generate display or catalogue names.
- XML documentation has been added to public members.

At the time of review, the project had not yet been built or tested.

## Critique of Copilot Response 1

The main issue is that the class performs very little validation. Copilot treated “treat large distances as missing” as the only rule for `dist`, so invalid values can still be accepted.

| Issue | Example | Impact |
|---|---|---|
| Negative distance accepted | `dist = -5` | A physically invalid distance is stored as valid. |
| `NaN` distance accepted | `dist = double.NaN` | `NaN >= 100000` is false, so the value is stored unchanged. |
| Invalid coordinates accepted | `x`, `y`, or `z` is `NaN` or infinite | A bad 3D position may cause rendering errors later. |
| Text is not trimmed | `" Sirius "` | Extra spaces may cause problems when names are compared or generated. |
| Similar constructor parameters | `mag` and `absmag`, `hip` and `hd` | Swapping adjacent same-type arguments can compile without an error. |

The comments asked for required and optional values but did not define what counts as invalid. Therefore, part of the validation issue is a gap in the original design comments.

A star with an unknown distance still keeps its `x`, `y`, and `z` coordinates. These coordinates may be unreliable, so the loader must decide how to handle such records.

## Planned Corrections

The following improvements will be considered in the next version:

- Validate that `x`, `y`, and `z` are finite numbers.
- Reject negative distances or treat them as missing.
- Treat `NaN` distances as missing.
- Trim optional text values before converting blank values to `null`.
- Use named arguments when creating `Star` objects to reduce the risk of swapping similar parameters.
- Add unit tests for required values, invalid coordinates, unknown distances, and blank text handling.

I identified these issues by reading the generated code. I will now use AI to help correct them and then perform testing.

## Commit Reference for Above Changes

Commit: `fe7a2ab` — Add Star class generated by Copilot from design comments

---

### Copilot Prompt 2

```text
In the Star class, reject negative distances and NaN or infinite values for x, y, z and dist with a clear exception, and trim optional text values. Keep the existing behaviour for dist of 100000 or more. Update the XML documentation and change nothing else.
```

### Copilot Response 2

<details>
<summary>Click to expand: Generated <code>Star.cs</code> code</summary>

```csharp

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
    /// <param name="x">The finite x-coordinate in parsecs.</param>
    /// <param name="y">The finite y-coordinate in parsecs.</param>
    /// <param name="z">The finite z-coordinate in parsecs.</param>
    /// <param name="proper">The proper name, if available.</param>
    /// <param name="hip">The Hipparcos catalogue number, if available.</param>
    /// <param name="hd">The Henry Draper catalogue number, if available.</param>
    /// <param name="gl">The Gliese catalogue designation, if available.</param>
    /// <param name="dist">The non-negative, finite distance in parsecs, if known. Values of 100000 or more are treated as unknown.</param>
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
        x = ValidateCoordinate(x, nameof(x));
        y = ValidateCoordinate(y, nameof(y));
        z = ValidateCoordinate(z, nameof(z));
        var validatedDist = ValidateDistance(dist, nameof(dist));

        Id = id;
        X = x;
        Y = y;
        Z = z;
        Proper = Normalize(proper);
        Hip = hip;
        Hd = hd;
        Gl = Normalize(gl);
        Dist = validatedDist is >= 100000 ? null : validatedDist;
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

    /// <summary>Gets the finite x-coordinate in parsecs.</summary>
    public double X { get; }

    /// <summary>Gets the finite y-coordinate in parsecs.</summary>
    public double Y { get; }

    /// <summary>Gets the finite z-coordinate in parsecs.</summary>
    public double Z { get; }

    /// <summary>Gets the non-negative distance in parsecs, or <see langword="null"/> when unknown or doubtful.</summary>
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
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static double ValidateCoordinate(double value, string parameterName)
    {
        if (!double.IsFinite(value))
        {
            throw new ArgumentOutOfRangeException(parameterName, value, "The coordinate must be finite.");
        }

        return value;
    }

    private static double? ValidateDistance(double? value, string parameterName)
    {
        if (value is < 0)
        {
            throw new ArgumentOutOfRangeException(parameterName, value, "The distance cannot be negative.");
        }

        if (value is double distance && !double.IsFinite(distance))
        {
            throw new ArgumentOutOfRangeException(parameterName, value, "The distance must be finite.");
        }

        return value;
    }
}


```
</details>

## Evaluation of Copilot Response 2

Copilot made the changes requested in the second prompt and nothing else. The constructor now checks `x`, `y`, and `z` and rejects any value that is `NaN` or infinite with an `ArgumentOutOfRangeException`.

A negative distance, or a `NaN` or infinite distance, is rejected in the same way. A distance of `100000` or more is still treated as unknown, so both the parsec and light-year values remain `null`.

Optional text is now trimmed, and blank text still becomes `null`. The XML documentation was updated to state that coordinates must be finite and that distance must be non-negative and finite.

Copilot did not add file loading, name generation, or any other behaviour. I reviewed the generated code against the prompt and the project builds with no warnings.

## Critique of Copilot Response 2

The fix works, but it is not complete.

| Issue | Details |
|---|---|
| Redundant reassignment | The constructor assigns validated values back to its own parameters, such as `x = ValidateCoordinate(x, nameof(x))`, before copying them into the properties. This works but is harder to read than calling the validator and using the returned value directly. |
| Missing exception documentation | The XML documentation states that values must be finite, but it does not use `<exception>` tags. Callers cannot see from the documentation which exception may be thrown. |
| Inconsistent validation | Only coordinates and distance were validated. `mag`, `absmag`, `ci`, and `lum` can still be `NaN` or infinite, and a negative luminosity is accepted. |
| Exception type | `ArgumentOutOfRangeException` is arguably the wrong exception for `NaN`. `ArgumentException` may describe the problem more accurately. |

Some issues from the first response remain unchanged because the second prompt did not ask for them to be fixed:

- The constructor still has 18 parameters, several of which have the same type. Swapping `mag` and `absmag`, or `hip` and `hd`, could compile without an error.
- A star with an unknown distance still keeps its `x`, `y`, and `z` coordinates, even though those values may be unreliable for that record.
- Copilot did not identify these remaining issues itself.

## Planned Corrections and Next Step

I will not change `Star` again before moving on.

The 18-parameter constructor and the handling of unknown-distance positions will be addressed in `StarCollection`. It will pass every argument by name and decide what to do with stars whose distance is unknown.

Validation for `mag`, `absmag`, `ci`, and `lum`, the `<exception>` documentation, and the redundant reassignment are minor issues. They are recorded here as known weaknesses.

The next step is to commit and test this version, then create an xUnit test project using Copilot to test the `Star` class.

### Copilot Prompt 3

```text
Create an xUnit test project next to StarChart3D that tests the Star class. Test that 1 parsec gives about 3.26156 light years, a dist of 100000 or more gives null for both distances, blank or whitespace text becomes null, omitted optional numbers stay null, text is trimmed, and a negative distance or NaN or infinite coordinates throw ArgumentOutOfRangeException. Add the test project to the solution.
```

### Copilot Response 3

Copilot created a new test directory named `StarChart3D.Tests` beside the main `StarChart3D` project. It added `StarTests.cs`, which contains unit tests for the `Star` class, and created `StarChart3D.Tests.csproj`, which configures the xUnit test project and adds a reference to the main project.

<details>
<summary>Click to expand: Generated test project files</summary>

`StarChart3D.Tests/StarTests.cs`

```csharp
using StarChart3D.Models;

using Xunit;

namespace StarChart3D.Tests;

public sealed class StarTests
{
    [Fact]
    public void OneParsecIsConvertedToLightYears()
    {
        var star = new Star(1, 0, 0, 0, dist: 1);

        Assert.Equal(1, star.Dist);
        Assert.InRange(star.DistanceLightYears!.Value, 3.26155, 3.26157);
    }

    [Theory]
    [InlineData(100000d)]
    [InlineData(100001d)]
    public void DistancesOf100000OrMoreAreUnknown(double distance)
    {
        var star = new Star(1, 0, 0, 0, dist: distance);

        Assert.Null(star.Dist);
        Assert.Null(star.DistanceLightYears);
    }

    [Fact]
    public void BlankOrWhitespaceTextIsNull()
    {
        var star = new Star(
            1,
            0,
            0,
            0,
            proper: " ",
            gl: "\t",
            spect: "\r\n",
            bayer: "   ",
            con: "");

        Assert.Null(star.Proper);
        Assert.Null(star.Gl);
        Assert.Null(star.Spect);
        Assert.Null(star.Bayer);
        Assert.Null(star.Con);
    }

    [Fact]
    public void OmittedOptionalNumbersRemainNull()
    {
        var star = new Star(1, 0, 0, 0);

        Assert.Null(star.Hip);
        Assert.Null(star.Hd);
        Assert.Null(star.Dist);
        Assert.Null(star.Mag);
        Assert.Null(star.Absmag);
        Assert.Null(star.Ci);
        Assert.Null(star.Lum);
        Assert.Null(star.Flam);
        Assert.Null(star.CompPrimary);
    }

    [Fact]
    public void OptionalTextIsTrimmed()
    {
        var star = new Star(
            1,
            0,
            0,
            0,
            proper: "  Sirius  ",
            gl: " GL 1 ",
            spect: " A1V ",
            bayer: " Alpha ",
            con: " CMa ");

        Assert.Equal("Sirius", star.Proper);
        Assert.Equal("GL 1", star.Gl);
        Assert.Equal("A1V", star.Spect);
        Assert.Equal("Alpha", star.Bayer);
        Assert.Equal("CMa", star.Con);
    }

    [Fact]
    public void NegativeDistanceThrowsArgumentOutOfRangeException()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => new Star(1, 0, 0, 0, dist: -1));

        Assert.Equal("dist", exception.ParamName);
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void NonFiniteCoordinatesThrowArgumentOutOfRangeException(double coordinate)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Star(1, coordinate, 0, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Star(1, 0, coordinate, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Star(1, 0, 0, coordinate));
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void NonFiniteDistanceThrowsArgumentOutOfRangeException(double distance)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Star(1, 0, 0, 0, dist: distance));
    }
}
```

`StarChart3D.Tests/StarChart3D.Tests.csproj`

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0-windows</TargetFramework>
    <IsPackable>false</IsPackable>
    <IsTestProject>true</IsTestProject>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.14.1" />
    <PackageReference Include="xunit" Version="2.9.3" />
    <PackageReference Include="xunit.runner.visualstudio" Version="3.0.2">
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
      <PrivateAssets>all</PrivateAssets>
    </PackageReference>
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\StarChart3D\src\StarChart3D.csproj" />
  </ItemGroup>

</Project>
```

</details>

## Evaluation of Copilot Response 3

Copilot created a test project targeting `net10.0-windows`, added it to the solution, and wrote tests for each behaviour listed in the prompt:

- One parsec converts to approximately 3.26156 light years.
- A `dist` value of `100000` or more produces `null` for both `Dist` and `DistanceLightYears`.
- Blank or whitespace-only text becomes `null`.
- Omitted optional numeric values remain `null`.
- Optional text values are trimmed.
- A negative distance throws `ArgumentOutOfRangeException`.
- `NaN` or infinite coordinates and distances throw `ArgumentOutOfRangeException`.

Each test asserts a real value rather than simply creating a `Star` object, so the tests can detect an incorrect implementation. The exception tests use the correct exception type, and one test also checks the parameter name.

The project reference points to the correct `.csproj` file. I reviewed the generated files with AI help before running anything.

## Critique of Copilot Response 3

The main flaw was that the generated test file did not compile. It was missing `using Xunit;`, and neither implicit usings nor the project file supplied it. As a result, `Fact`, `Theory`, `InlineData`, and `Assert` were all unknown identifiers.

My first `dotnet test` run failed with 32 `CS0246` errors. Copilot’s summary said that validation could not complete because Visual Studio discovered zero tests and it had no build command, but it did not mention the missing `using` directive or say that the project failed to compile.

Therefore, I could not rely on the summary alone and had to run the tests myself.

The tests also have several gaps:

| Missing test | Why it matters |
|---|---|
| `dist = 0` | The Sun’s row in the HYG data has a distance of `0`, so this valid case should be tested. |
| `dist = 99999` | This checks that a large but valid distance is retained rather than treated as unknown. |
| Valid required and optional values | No test confirms that valid values for `id`, `x`, `y`, `z`, `mag`, and `spect` are returned unchanged. |
| Null check before accessing light years | The test uses `star.DistanceLightYears!.Value`, which would produce an unclear `NullReferenceException` if the value were `null`. An `Assert.NotNull` check first would give a clearer failure. |
| `ParamName` checks | Only one exception test checks `ParamName`, so the coordinate and distance tests could pass even if the wrong argument were blamed. |
| CSV loading | The tests only cover the `Star` class. Nothing tests reading the CSV because `StarCollection` does not exist yet. |

## Planned Corrections and Next Step

I added `using Xunit;` to the top of `StarTests.cs` and reran the tests. All 13 tests passed with 0 failures.

I committed the test project, the test file, and the validation fix together.

I decided not to add the missing tests immediately because the Feature 1 specification does not require unit tests and the remaining gaps are minor. They have been recorded here instead.

I will cover a distance of `0` and `99999` when testing `StarCollection`, because the Sun’s row will be loaded from the real CSV file.

The next step is to create `StarCollection.cs`, write its design comments, and use Copilot to generate code that reads at least 2,000 stars from the CSV files.

## Commit Reference for Above Changes

Commit: `6ee05fc` — Validate Star values, trim text and add unit tests

---
