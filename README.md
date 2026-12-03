## 1.2 StarCollection Class Implementation

The `StarCollection.cs` class was created inside the `StarChart3D.Models` namespace. The following instructions were entered into the file as comments before asking Copilot to implement the class.

### Design Comments

```csharp
// StarCollection: loads stars from a CSV file and exposes them read-only.

// Load method: takes a file path. If the file is missing, throw a clear exception.

// Read the header row and find columns by name, not by fixed position.

// Parse numbers with CultureInfo.InvariantCulture.
// Blank optional values become null.

// Skip rows with an invalid id or position, and count how many were skipped.

// Add XML documentation to every public member.
```

### Copilot Prompt 4

```text
Implement the comments in #StarCollection.cs. Use the existing Star class in #Star.cs and do not declare Star again. Include all using statements, including System.IO and System.Globalization. Keep the namespace and class declaration that are already in the file. Expose the stars as a read-only list (IReadOnlyList<Star> Stars), a SkippedRows count, and a static Load(string filePath) method that returns a StarCollection. Do not run any commands or edit any files. Show the complete StarCollection.cs in one code block, with normal line breaks.
```

### Copilot Response 4

<details>
<summary>Click to expand: Generated <code>StarCollection.cs</code> code</summary>

```csharp
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace StarChart3D.Models;

public class StarCollection
{
    private StarCollection(IReadOnlyList<Star> stars, int skippedRows)
    {
        Stars = stars;
        SkippedRows = skippedRows;
    }

    /// <summary>
    /// Gets the stars loaded from the catalogue.
    /// </summary>
    public IReadOnlyList<Star> Stars { get; }

    /// <summary>
    /// Gets the number of rows skipped because they had an invalid identifier or position.
    /// </summary>
    public int SkippedRows { get; }

    /// <summary>
    /// Loads stars from an HYG-style CSV catalogue.
    /// </summary>
    /// <param name="filePath">The path to the CSV file.</param>
    /// <returns>A collection containing the valid stars and skipped-row count.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="filePath"/> is null.</exception>
    /// <exception cref="FileNotFoundException">Thrown when the file does not exist.</exception>
    /// <exception cref="InvalidDataException">Thrown when the file has no header or required columns.</exception>
    public static StarCollection Load(string filePath)
    {
        ArgumentNullException.ThrowIfNull(filePath);

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException(
                "The star catalogue file was not found.",
                filePath);
        }

        using var reader = new StreamReader(filePath);

        var headerLine = reader.ReadLine();

        if (headerLine is null)
        {
            throw new InvalidDataException(
                "The star catalogue does not contain a header row.");
        }

        var headers = ParseCsvLine(headerLine);
        var columns = CreateColumnMap(headers);

        var idColumn = GetRequiredColumn(columns, "id");
        var xColumn = GetRequiredColumn(columns, "x");
        var yColumn = GetRequiredColumn(columns, "y");
        var zColumn = GetRequiredColumn(columns, "z");

        var stars = new List<Star>();
        var skippedRows = 0;

        string? line;

        while ((line = reader.ReadLine()) is not null)
        {
            var fields = ParseCsvLine(line);

            if (!TryParseInt(GetField(fields, idColumn), out var id)
                || !TryParseDouble(GetField(fields, xColumn), out var x)
                || !TryParseDouble(GetField(fields, yColumn), out var y)
                || !TryParseDouble(GetField(fields, zColumn), out var z))
            {
                skippedRows++;
                continue;
            }

            var distance = ParseDistance(GetField(fields, columns, "dist"));

            stars.Add(new Star(
                id,
                x,
                y,
                z,
                proper: GetField(fields, columns, "proper"),
                hip: ParseNullableInt(GetField(fields, columns, "hip")),
                hd: ParseNullableInt(GetField(fields, columns, "hd")),
                gl: GetField(fields, columns, "gl"),
                dist: distance,
                mag: ParseNullableDouble(GetField(fields, columns, "mag")),
                absmag: ParseNullableDouble(GetField(fields, columns, "absmag")),
                spect: GetField(fields, columns, "spect"),
                ci: ParseNullableDouble(GetField(fields, columns, "ci")),
                lum: ParseNullableDouble(GetField(fields, columns, "lum")),
                bayer: GetField(fields, columns, "bayer"),
                flam: ParseNullableInt(GetField(fields, columns, "flam")),
                con: GetField(fields, columns, "con"),
                compPrimary: ParseNullableInt(GetField(fields, columns, "comp_primary"))));
        }

        return new StarCollection(stars.AsReadOnly(), skippedRows);
    }

    private static Dictionary<string, int> CreateColumnMap(IReadOnlyList<string> headers)
    {
        var columns = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        for (var index = 0; index < headers.Count; index++)
        {
            var name = headers[index].Trim();

            if (name.Length > 0)
            {
                columns[name] = index;
            }
        }

        return columns;
    }

    private static int GetRequiredColumn(
        IReadOnlyDictionary<string, int> columns,
        string name)
    {
        if (!columns.TryGetValue(name, out var index))
        {
            throw new InvalidDataException(
                $"The star catalogue is missing the required '{name}' column.");
        }

        return index;
    }

    private static string? GetField(
        IReadOnlyList<string> fields,
        IReadOnlyDictionary<string, int> columns,
        string columnName)
    {
        return columns.TryGetValue(columnName, out var column)
            ? GetField(fields, column)
            : null;
    }

    private static string? GetField(IReadOnlyList<string> fields, int column)
    {
        return column >= 0 && column < fields.Count
            ? fields[column]
            : null;
    }

    private static int? ParseNullableInt(string? value)
    {
        return TryParseInt(value, out var result) ? result : null;
    }

    private static double? ParseNullableDouble(string? value)
    {
        return TryParseDouble(value, out var result) ? result : null;
    }

    private static double? ParseDistance(string? value)
    {
        if (!TryParseDouble(value, out var distance) || distance < 0)
        {
            return null;
        }

        return distance;
    }

    private static bool TryParseInt(string? value, out int result)
    {
        return int.TryParse(
            value,
            NumberStyles.Integer,
            CultureInfo.InvariantCulture,
            out result);
    }

    private static bool TryParseDouble(string? value, out double result)
    {
        return double.TryParse(
                   value,
                   NumberStyles.Float,
                   CultureInfo.InvariantCulture,
                   out result)
            && double.IsFinite(result);
    }

    private static List<string> ParseCsvLine(string line)
    {
        var fields = new List<string>();
        var field = new StringBuilder();
        var inQuotes = false;

        for (var index = 0; index < line.Length; index++)
        {
            var character = line[index];

            if (character == '"')
            {
                if (inQuotes && index + 1 < line.Length && line[index + 1] == '"')
                {
                    field.Append('"');
                    index++;
                }
                else
                {
                    inQuotes = !inQuotes;
                }
            }
            else if (character == ',' && !inQuotes)
            {
                fields.Add(field.ToString());
                field.Clear();
            }
            else
            {
                field.Append(character);
            }
        }

        if (inQuotes)
        {
            throw new InvalidDataException(
                "The star catalogue contains an unterminated quoted field.");
        }

        fields.Add(field.ToString());
        return fields;
    }
}
```

</details>

### Evaluation of Copilot Response 4

I reviewed the code generated by Copilot against my design comments. It follows them closely.

- `Load` is a static method that returns a `StarCollection`.
- The loaded stars are exposed through a read-only `IReadOnlyList<Star>` property.
- `SkippedRows` records the number of invalid rows.
- A missing file throws `FileNotFoundException`.
- A missing header row, or a missing required `id`, `x`, `y`, or `z` column, throws `InvalidDataException`.
- The header row is read first, and a dictionary maps column names to their positions, so columns are identified by name rather than fixed position.
- Numbers are parsed using `CultureInfo.InvariantCulture`.
- Blank optional values become `null`.
- Rows with an invalid `id`, `x`, `y`, or `z` value are skipped and counted.
- Every optional argument passed to the `Star` constructor uses a named argument, reducing the risk of accidentally swapping similar parameters such as `mag` and `absmag`, or `hip` and `hd`.
- The generated code also handles quoted CSV fields containing commas, even though this was not requested in the design comments.
- It does not generate catalogue names.
- XML documentation is provided for the public properties and the `Load` method.

The project builds successfully. However, the code has not yet been run against the real CSV files, so the number of stars loaded and the number of skipped rows are not yet known.

### Critique of Copilot Response 4

Copilot rewrote the entire file and removed my original design comments, even though the prompt only asked it to keep the existing namespace and class declaration. I had to paste the comments back into the file before committing, so the committed version still records the instructions I provided.

My prompt also asked for code only. Therefore, Copilot did not provide an explanation of its design choices or assumptions, and I had to determine the reasoning by reading the generated code.

The most important remaining issue is the requirement to load at least 2,000 stars. `bigstarchart.csv` contains exactly 2,000 data rows, so skipping even one row would leave fewer than the required minimum. The current code does not report or check this requirement.

Another issue is that a blank line, including a trailing empty line at the end of a CSV file, fails the `id` parse and is counted as a skipped row. This could make a valid file appear to contain faulty data.

Several behaviours also contradict or go beyond the original design comments:

| Issue | Details |
|---|---|
| Unterminated quoted field | The code throws an `InvalidDataException` and stops the entire load. My comments said that invalid rows should be skipped and counted instead. |
| Multi-line quoted fields | The reader processes the file one line at a time, so a quoted field spanning multiple lines would be handled incorrectly. |
| Negative distance | `ParseDistance` silently converts a negative distance to `null` without counting the row as skipped. This hides invalid data. |
| Unknown-distance stars | A star with a distance of `100000` or more is still kept, including its `x`, `y`, and `z` coordinates, even though those values may be unreliable. |
| Multiple CSV files | `Load` accepts one file path and returns one collection. It does not merge `starchart.csv` and `bigstarchart.csv`. |
| Duplicate star IDs | The class does not detect or handle repeated star IDs, so loading both CSV files could create duplicates. |
| Missing class summary | The `StarCollection` class itself has no XML summary, although the design comments requested XML documentation for every public member. |

The absence of support for merging files and handling duplicate IDs was not requested in the original comments, so part of this gap comes from my own design comments rather than Copilot’s implementation.

### Planned Corrections and Next Step

I will first test the real data, because the remaining decisions depend on it.

I will load `bigstarchart.csv` and record both `Stars.Count` and `SkippedRows`. I will check that:

- The number of loaded stars plus the number of skipped rows equals the number of data rows.
- At least 2,000 stars are loaded.
- The real CSV file loads without unexpected errors.

I will then ask Copilot to create xUnit tests covering successful loading, a missing file, and a missing required column. I will record that prompt and response in the next entry.

After testing, I will decide how to handle the remaining issues:

- Unterminated quoted fields should be skipped and counted rather than stopping the entire load.
- Blank lines should not be counted as skipped data rows.
- Negative distances should be handled consistently and visibly.
- The application should decide how to load and merge both CSV files.
- Duplicate star IDs should be detected or handled.
- The `StarCollection` class should receive an XML summary.

Each correction will have its own prompt, response, evaluation, and commit entry. Catalogue name generation will be implemented after these corrections and the xUnit tests are complete.

---

## Commit Reference for Above Changes

**Commit:** `2a643bd` — Add StarCollection implementation generated by Copilot
