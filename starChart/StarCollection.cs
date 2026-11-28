using System.Globalization;
using System.IO;
using System.Text;


namespace starChart;

/// <summary>Loads stars from an HYG-style CSV file.</summary>
public sealed class StarCollection
{
    private readonly List<Star> stars;

    private StarCollection(List<Star> stars, int skippedRows)
    {
        this.stars = stars;
        SkippedRows = skippedRows;
    }

    /// <summary>Gets the stars successfully read from the source file.</summary>
    public IReadOnlyList<Star> Stars => stars;

    /// <summary>Gets the number of rows skipped because a required value was invalid.</summary>
    public int SkippedRows { get; }

    /// <summary>Loads a star collection from a CSV file.</summary>
    /// <param name="filePath">The path to the star catalogue CSV file.</param>
    /// <returns>A collection containing the valid stars in the file.</returns>
    public static StarCollection Load(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath)) throw new ArgumentException("A CSV file path is required.", nameof(filePath));
        if (!File.Exists(filePath)) throw new FileNotFoundException($"The star CSV file was not found: {filePath}", filePath);
        using StreamReader reader = new(filePath);
        string? headerLine = reader.ReadLine();
        if (string.IsNullOrWhiteSpace(headerLine)) throw new InvalidDataException("The star CSV file does not contain a header row.");
        string[] headers = ParseCsvLine(headerLine).Select(x => x.Trim().TrimStart('\uFEFF')).ToArray();
        int id = FindColumn(headers, "id"), hip = FindColumn(headers, "hip"), hd = FindColumn(headers, "hd"), gl = FindColumn(headers, "gl"), proper = FindColumn(headers, "proper");
        int x = FindColumn(headers, "x"), y = FindColumn(headers, "y"), z = FindColumn(headers, "z"), dist = FindColumn(headers, "dist");
        int mag = FindColumn(headers, "mag"), absmag = FindColumn(headers, "absmag"), spect = FindColumn(headers, "spect"), ci = FindColumn(headers, "ci"), lum = FindColumn(headers, "lum");
        int bayer = FindColumn(headers, "bayer"), flam = FindColumn(headers, "flam"), con = FindColumn(headers, "con"), compPrimary = FindColumn(headers, "comp_primary");
        List<Star> stars = new();
        int skippedRows = 0;
        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            string[] fields = ParseCsvLine(line);
            if (!TryRequiredInt(fields, id, out int starId) || !TryRequiredDouble(fields, x, out double starX) || !TryRequiredDouble(fields, y, out double starY) || !TryRequiredDouble(fields, z, out double starZ) || !TryRequiredDouble(fields, dist, out double starDist) || !TryRequiredDouble(fields, mag, out double starMag) || !TryRequiredDouble(fields, absmag, out double starAbsmag) || !TryRequiredDouble(fields, lum, out double starLum))
            {
                skippedRows++;
                continue;
            }
            stars.Add(new Star
            {
                Id = starId, Hip = OptionalInt(fields, hip), Hd = OptionalInt(fields, hd), Gl = OptionalString(fields, gl), Proper = OptionalString(fields, proper),
                X = starX, Y = starY, Z = starZ, Dist = starDist, Mag = starMag, Absmag = starAbsmag, Spect = OptionalString(fields, spect), Ci = OptionalDouble(fields, ci), Lum = starLum,
                Bayer = OptionalString(fields, bayer), Flam = OptionalInt(fields, flam), Con = OptionalString(fields, con), CompPrimary = OptionalInt(fields, compPrimary)
            });
        }
        return new StarCollection(stars, skippedRows);
    }

    private static int FindColumn(string[] headers, string name) => Array.FindIndex(headers, x => string.Equals(x, name, StringComparison.OrdinalIgnoreCase));
    private static string? Field(string[] fields, int index) => index >= 0 && index < fields.Length ? fields[index].Trim() : null;
    private static string? OptionalString(string[] fields, int index) { string? value = Field(fields, index); return string.IsNullOrWhiteSpace(value) ? null : value; }
    private static int? OptionalInt(string[] fields, int index) => int.TryParse(Field(fields, index), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) ? value : null;
    private static double? OptionalDouble(string[] fields, int index) => double.TryParse(Field(fields, index), NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out double value) ? value : null;
    private static bool TryRequiredInt(string[] fields, int index, out int value) => int.TryParse(Field(fields, index), NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
    private static bool TryRequiredDouble(string[] fields, int index, out double value) => double.TryParse(Field(fields, index), NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out value);

    private static string[] ParseCsvLine(string line)
    {
        List<string> fields = new();
        StringBuilder field = new();
        bool quoted = false;
        for (int i = 0; i < line.Length; i++)
        {
            char character = line[i];
            if (character == '"')
            {
                if (quoted && i + 1 < line.Length && line[i + 1] == '"') { field.Append('"'); i++; }
                else quoted = !quoted;
            }
            else if (character == ',' && !quoted) { fields.Add(field.ToString()); field.Clear(); }
            else field.Append(character);
        }
        fields.Add(field.ToString());
        return fields.ToArray();
    }
}
