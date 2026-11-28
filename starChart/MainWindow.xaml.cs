using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using HelixToolkit.Wpf;

namespace starChart;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    /// <summary>Initializes the main window and displays the star catalogue.</summary>
    public MainWindow()
    {
        InitializeComponent();
        try
        {
            string filePath = System.IO.Path.Combine(AppContext.BaseDirectory, "bigstarchart.csv");
            StarCollection collection = StarCollection.Load(filePath);

            foreach (IGrouping<Color, Star> group in collection.Stars.GroupBy(star => GetSpectralColor(star.Spect)))
            {
                PointsVisual3D stars = new()
                {
                    Points = new Point3DCollection(group.Select(star => new Point3D(star.X, star.Y, star.Z))),
                    Color = group.Key,
                    Size = 3
                };

                Viewport.Children.Add(stars);
            }

            AddStarLabels(collection.Stars);

            Viewport.Camera = new PerspectiveCamera
            {
                Position = new Point3D(0, 0, 50),
                LookDirection = new Vector3D(0, 0, -50),
                UpDirection = new Vector3D(0, 1, 0),
                FieldOfView = 45
            };
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, exception.Message, "Unable to load star catalogue", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>Adds labels for stars that have a proper name.</summary>
    /// <param name="stars">The stars to consider for labeling.</param>
    private void AddStarLabels(IEnumerable<Star> stars)
    {
        foreach (Star star in stars.Where(star => !string.IsNullOrWhiteSpace(star.Proper)))
        {
            BillboardTextVisual3D label = new()
            {
                Text = star.DisplayName,
                Position = new Point3D(star.X + 0.15, star.Y + 0.15, star.Z),
                Foreground = Brushes.White,
                Background = Brushes.Transparent,
                FontSize = 11
            };

            Viewport.Children.Add(label);
        }
    }

    /// <summary>Gets the display colour for a star's spectral classification.</summary>
    /// <param name="spect">The spectral classification.</param>
    /// <returns>The colour associated with the spectral class.</returns>
    private static Color GetSpectralColor(string? spect)
    {
        string value = spect?.Trim() ?? string.Empty;
        if (value.Length >= 2 && value[0] == 'D' && char.IsLetter(value[1]))
        {
            return Colors.LightCyan;
        }

        foreach (char character in value)
        {
            switch (char.ToUpperInvariant(character))
            {
                case 'O':
                    return Colors.Blue;
                case 'B':
                    return Colors.LightBlue;
                case 'A':
                    return Colors.White;
                case 'F':
                    return Colors.LightYellow;
                case 'G':
                    return Colors.Yellow;
                case 'K':
                    return Colors.Orange;
                case 'M':
                    return Colors.Red;
            }
        }

        return Colors.Gray;
    }
}