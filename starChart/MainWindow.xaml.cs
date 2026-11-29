using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using HelixToolkit.Wpf;
using System.Windows.Media.Animation;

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
    private const int InitialStarId = 0;
    private const double FlightDurationSeconds = 4;
    private const double TargetDistanceParsecs = 5;
    private const int NearestStarCount = 10;

    private IReadOnlyList<Star> loadedStars = Array.Empty<Star>();
    private readonly ModelVisual3D starLayer = new();
    private readonly DustField dustField = new();
    private TimeSpan? lastDustUpdateTime;
    private Star? currentStar;
    private bool isFlying;

    // Opening flight: after the window has loaded, animate the camera from far away
    // to the initial star, found by the named constant InitialStarId = 0 (Sol).
    // Add method FlyToStar(Star target) so it can be reused for later flights.
    // End position: 5 parsecs in front of the star on +Z, looking along -Z.
    // Use Point3DAnimation with easing, about 4 seconds.
    // When it completes, set the final camera values and REMOVE the animation
    // (BeginAnimation with null), so mouse and keyboard control work again.
    // Ignore navigation keys during a flight. Handle a missing star safely.
    // Add XML documentation.

    /// <summary>Initializes the main window and displays the star catalogue.</summary>
    public MainWindow()
    {
        InitializeComponent();
        PreviewKeyDown += MainWindow_PreviewKeyDown;
        Loaded += MainWindow_Loaded;
        Closed += MainWindow_Closed;
        Viewport.Children.Add(starLayer);
        Viewport.Children.Add(dustField.Visual);
        CompositionTarget.Rendering += CompositionTarget_Rendering;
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

    /// <summary>Updates the dust field using the time since the previous render.</summary>
    /// <param name="sender">The object that raised the rendering event.</param>
    /// <param name="e">The rendering event data.</param>
    private void CompositionTarget_Rendering(object? sender, EventArgs e)
    {
        if (Viewport.Camera is not PerspectiveCamera camera || e is not RenderingEventArgs renderingEventArgs)
        {
            return;
        }

        TimeSpan renderingTime = renderingEventArgs.RenderingTime;
        if (lastDustUpdateTime is TimeSpan previousTime)
        {
            double elapsedSeconds = (renderingTime - previousTime).TotalSeconds;
            UpdateFlight(camera, elapsedSeconds);
            dustField.Update(camera, elapsedSeconds);
        }

        lastDustUpdateTime = renderingTime;
    }

    /// <summary>Stops receiving render updates when the window closes.</summary>
    /// <param name="sender">The window that is closing.</param>
    /// <param name="e">The close event data.</param>
    private void MainWindow_Closed(object? sender, EventArgs e)
    {
        CompositionTarget.Rendering -= CompositionTarget_Rendering;
    }

    /// <summary>Starts the opening flight when the window has loaded.</summary>
    /// <param name="sender">The window that has loaded.</param>
    /// <param name="e">The event data.</param>
    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        Star? initialStar = loadedStars.FirstOrDefault(star => star.Id == InitialStarId);
        if (initialStar is not null)
        {
            FlyToStar(initialStar);
        }
    }

    /// <summary>Animates the camera to a star positioned five parsecs in front of it.</summary>
    /// <param name="target">The star to fly to.</param>
    private void FlyToStar(Star target)
    {
        if (Viewport.Camera is not PerspectiveCamera camera || isFlying)
        {
            return;
        }

        Point3D finalPosition = new(target.X, target.Y, target.Z + TargetDistanceParsecs);
        Vector3D finalLookDirection = new(0, 0, -1);
        Vector3D finalUpDirection = new(0, 1, 0);
        Point3DAnimation animation = new()
        {
            From = camera.Position,
            To = finalPosition,
            Duration = TimeSpan.FromSeconds(FlightDurationSeconds),
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
        };
        Vector3DAnimation lookAnimation = new()
        {
            From = camera.LookDirection,
            To = finalLookDirection,
            Duration = animation.Duration,
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
        };
        Vector3DAnimation upAnimation = new()
        {
            From = camera.UpDirection,
            To = finalUpDirection,
            Duration = animation.Duration,
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
        };

        currentStar = target;
        isFlying = true;
        animation.Completed += (_, _) =>
        {
            camera.BeginAnimation(PerspectiveCamera.PositionProperty, null);
            camera.BeginAnimation(PerspectiveCamera.LookDirectionProperty, null);
            camera.BeginAnimation(PerspectiveCamera.UpDirectionProperty, null);
            camera.Position = finalPosition;
            camera.LookDirection = finalLookDirection;
            camera.UpDirection = finalUpDirection;
            isFlying = false;

            if (currentStar == target)
            {
                UpdateNearestList();
            }
        };

        camera.BeginAnimation(PerspectiveCamera.PositionProperty, animation);
        camera.BeginAnimation(PerspectiveCamera.LookDirectionProperty, lookAnimation);
        camera.BeginAnimation(PerspectiveCamera.UpDirectionProperty, upAnimation);
    }

    /// <summary>Flies to the selected nearest star.</summary>
    /// <param name="sender">The nearest-stars list.</param>
    /// <param name="e">The selection-change event data.</param>
    private void NearestList_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (isFlying || NearestList.SelectedItem is not StarNavigator.StarReading reading)
        {
            return;
        }

        if (isPiloting)
        {
            EngageAutopilot(reading.Star);
            NearestList.SelectedItem = null;
            return;
        }

        FlyToStar(reading.Star);
    }

    /// <summary>Updates the nearest-stars list for the current star.</summary>

    // Clicking a star: when NearestList selection changes, fly to that
    // StarReading's Star using FlyToStar, then refresh the list from the new star.
    // Ignore empty selections and clicks during a flight.
    // Turn the camera smoothly to the final direction during the flight as well,
    // so it does not jump at the end (the view may have been rotated).
    // R must return to a view 5 parsecs in front of currentStar.
    // Replace the numbers 5 and 10 with named constants. Add XML documentation.
    private void UpdateNearestList()
    {
        IReadOnlyList<StarNavigator.StarReading> readings = currentStar is null
            ? Array.Empty<StarNavigator.StarReading>()
            : StarNavigator.FindNearest(currentStar, loadedStars, NearestStarCount)
                .Select(star => StarNavigator.Measure(currentStar, star))
                .ToArray();

        NearestList.ItemsSource = readings;
    }

    /// <summary>Handles keyboard navigation of the current camera.</summary>
    /// <param name="sender">The window receiving the keyboard event.</param>
    /// <param name="e">The keyboard event data.</param>
    private void MainWindow_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (isFlying)
        {
            e.Handled = true;
            return;
        }

        if (e.Key == System.Windows.Input.Key.F)
        {
            if (!e.IsRepeat)
            {
                ToggleFlightMode();
            }

            e.Handled = true;
            return;
        }

        if (isPiloting)
        {
            e.Handled = true;
            return;
        }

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
        Point3D position = currentStar is null
            ? new Point3D(0, 0, 50)
            : new Point3D(currentStar.X, currentStar.Y, currentStar.Z + TargetDistanceParsecs);

        Viewport.Camera = new PerspectiveCamera
        {
            Position = position,
            LookDirection = new Vector3D(0, 0, -1),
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