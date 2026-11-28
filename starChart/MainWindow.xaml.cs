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
    private const double RotationStepDegrees = 5;
    private const double PanStep = 1;
    private const double ZoomStep = 5;
    private const double MaximumPitchDegrees = 89;

    private IReadOnlyList<Star> loadedStars = Array.Empty<Star>();
    private readonly ModelVisual3D starLayer = new();

    // Keyboard navigation using the window's PreviewKeyDown event, subscribed in
    // the constructor. Set e.Handled = true only for keys we use.
    // Left/Right: turn the view (yaw) from the current camera position.
    // Up/Down: tilt the view (pitch), limited so it never flips over.
    // W/S/A/D: pan the camera up/down/left/right relative to the current view.
    // + and - (including numpad): zoom in/out along the look direction.
    // R: reset the camera to its starting position.
    // Move the camera setup into ResetCamera() and call it from the constructor.
    // Always read the CURRENT camera, so keys still work after mouse movement.
    // Use named constants for step sizes. Add XML documentation.

    /// <summary>Initializes the main window and displays the star catalogue.</summary>
    public MainWindow()
    {
        InitializeComponent();
        PreviewKeyDown += MainWindow_PreviewKeyDown;
        Viewport.Children.Add(starLayer);
        try
        {
            string filePath = System.IO.Path.Combine(AppContext.BaseDirectory, "bigstarchart.csv");
            StarCollection collection = StarCollection.Load(filePath);
            loadedStars = collection.Stars;
            DrawStars();
            ResetCamera();
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, exception.Message, "Unable to load star catalogue", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>Handles keyboard navigation of the current camera.</summary>
    /// <param name="sender">The window receiving the keyboard event.</param>
    /// <param name="e">The keyboard event data.</param>
    private void MainWindow_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key == System.Windows.Input.Key.R)
        {
            ResetCamera();
            e.Handled = true;
            return;
        }

        if (Viewport.Camera is not PerspectiveCamera camera)
        {
            return;
        }

        switch (e.Key)
        {
            case System.Windows.Input.Key.Left:
                RotateCamera(camera, RotationStepDegrees, 0);
                break;
            case System.Windows.Input.Key.Right:
                RotateCamera(camera, -RotationStepDegrees, 0);
                break;
            case System.Windows.Input.Key.Up:
                RotateCamera(camera, 0, RotationStepDegrees);
                break;
            case System.Windows.Input.Key.Down:
                RotateCamera(camera, 0, -RotationStepDegrees);
                break;
            case System.Windows.Input.Key.W:
                PanCamera(camera, camera.UpDirection, PanStep);
                break;
            case System.Windows.Input.Key.S:
                PanCamera(camera, camera.UpDirection, -PanStep);
                break;
            case System.Windows.Input.Key.A:
                PanCamera(camera, GetRightDirection(camera), -PanStep);
                break;
            case System.Windows.Input.Key.D:
                PanCamera(camera, GetRightDirection(camera), PanStep);
                break;
            case System.Windows.Input.Key.OemPlus:
            case System.Windows.Input.Key.Add:
                ZoomCamera(camera, ZoomStep);
                break;
            case System.Windows.Input.Key.OemMinus:
            case System.Windows.Input.Key.Subtract:
                ZoomCamera(camera, -ZoomStep);
                break;
            default:
                return;
        }

        e.Handled = true;
    }

    /// <summary>Restores the camera to its initial position and orientation.</summary>
    private void ResetCamera()
    {
        Viewport.Camera = new PerspectiveCamera
        {
            Position = new Point3D(0, 0, 50),
            LookDirection = new Vector3D(0, 0, -50),
            UpDirection = new Vector3D(0, 1, 0),
            FieldOfView = 45
        };
    }

    /// <summary>Rotates the current camera around its position.</summary>
    /// <param name="camera">The current perspective camera.</param>
    /// <param name="yawDegrees">The yaw angle in degrees.</param>
    /// <param name="pitchDegrees">The pitch angle in degrees.</param>
    private static void RotateCamera(PerspectiveCamera camera, double yawDegrees, double pitchDegrees)
    {
        Vector3D lookDirection = camera.LookDirection;
        Vector3D upDirection = camera.UpDirection;

        if (yawDegrees != 0)
        {
            Quaternion yaw = new(new Vector3D(0, 1, 0), yawDegrees);
            lookDirection = Rotate(lookDirection, yaw);
            upDirection = Rotate(upDirection, yaw);
        }

        if (pitchDegrees != 0)
        {
            double currentPitch = Math.Atan2(lookDirection.Y,
                Math.Sqrt(lookDirection.X * lookDirection.X + lookDirection.Z * lookDirection.Z)) * 180 / Math.PI;
            double targetPitch = Math.Clamp(currentPitch + pitchDegrees, -MaximumPitchDegrees, MaximumPitchDegrees);
            double appliedPitch = targetPitch - currentPitch;
            Vector3D rightDirection = Vector3D.CrossProduct(lookDirection, upDirection);
            rightDirection.Normalize();
            Quaternion pitch = new(rightDirection, appliedPitch);
            lookDirection = Rotate(lookDirection, pitch);
            upDirection = Rotate(upDirection, pitch);
        }

        camera.LookDirection = lookDirection;
        camera.UpDirection = upDirection;
    }

    /// <summary>Rotates a vector by a quaternion.</summary>
    /// <param name="vector">The vector to rotate.</param>
    /// <param name="rotation">The rotation to apply.</param>
    /// <returns>The rotated vector.</returns>
    private static Vector3D Rotate(Vector3D vector, Quaternion rotation)
    {
        Matrix3D matrix = Matrix3D.Identity;
        matrix.Rotate(rotation);
        return matrix.Transform(vector);
    }

    /// <summary>Pans the current camera in a view-relative direction.</summary>
    /// <param name="camera">The current perspective camera.</param>
    /// <param name="direction">The normalized pan direction.</param>
    /// <param name="distance">The signed distance to pan.</param>
    private static void PanCamera(PerspectiveCamera camera, Vector3D direction, double distance)
    {
        direction.Normalize();
        camera.Position += direction * distance;
    }

    /// <summary>Moves the current camera along its look direction.</summary>
    /// <param name="camera">The current perspective camera.</param>
    /// <param name="distance">The signed zoom distance.</param>
    private static void ZoomCamera(PerspectiveCamera camera, double distance)
    {
        Vector3D lookDirection = camera.LookDirection;
        lookDirection.Normalize();
        camera.Position += lookDirection * distance;
    }

    /// <summary>Gets the current camera's right direction.</summary>
    /// <param name="camera">The current perspective camera.</param>
    /// <returns>A normalized vector pointing to the camera's right.</returns>
    private static Vector3D GetRightDirection(PerspectiveCamera camera)
    {
        Vector3D rightDirection = Vector3D.CrossProduct(camera.LookDirection, camera.UpDirection);
        rightDirection.Normalize();
        return rightDirection;
    }

    /// <summary>Redraws the points and labels using the current name filter.</summary>
    private void DrawStars()
    {
        starLayer.Children.Clear();
        IEnumerable<Star> stars = ShowUnnamedCheckBox.IsChecked == true
            ? loadedStars
            : loadedStars.Where(star => !string.IsNullOrWhiteSpace(star.Proper));

        foreach (IGrouping<Color, Star> group in stars.GroupBy(star => GetSpectralColor(star.Spect)))
        {
            PointsVisual3D points = new()
            {
                Points = new Point3DCollection(group.Select(star => new Point3D(star.X, star.Y, star.Z))),
                Color = group.Key,
                Size = 3
            };

            starLayer.Children.Add(points);
        }

        AddStarLabels(stars);
    }

    /// <summary>Redraws the chart when the unnamed-star filter changes.</summary>
    /// <param name="sender">The control that raised the event.</param>
    /// <param name="e">The event data.</param>
    private void ShowUnnamed_Click(object sender, RoutedEventArgs e)
    {
        DrawStars();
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

            starLayer.Children.Add(label);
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