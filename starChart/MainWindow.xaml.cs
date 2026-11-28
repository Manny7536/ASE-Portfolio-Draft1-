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

            Point3DCollection points = new(collection.Stars.Select(star => new Point3D(star.X, star.Y, star.Z)));
            PointsVisual3D stars = new()
            {
                Points = points,
                Color = Colors.White,
                Size = 3
            };

            Viewport.Children.Add(stars);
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
}