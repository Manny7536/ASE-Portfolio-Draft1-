using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Media3D;

namespace starChart;

/// <summary>Flight mode: piloting the spaceship through the star chart.</summary>
public partial class MainWindow
{
    private readonly Spaceship spaceship = new();
    private bool isPiloting;

    /// <summary>Toggles spaceship flight mode unless an animated camera flight is active.</summary>
    private void ToggleFlightMode()
    {
        if (isFlying)
        {
            return;
        }

        if (isPiloting)
        {
            spaceship.Stop();
            isPiloting = false;
            CockpitPanel.Visibility = Visibility.Collapsed;
            return;
        }

        if (Viewport.Camera is PerspectiveCamera camera)
        {
            spaceship.Reset(camera.Position, camera.LookDirection, camera.UpDirection);
            isPiloting = true;
            CockpitPanel.Visibility = Visibility.Visible;
            CockpitText.Text = FlightReadout.Format(
                camera.Position, camera.LookDirection, spaceship.Speed, loadedStars);
        }
    }

    /// <summary>Applies the held flight keys, moves the ship and moves the camera with it.</summary>
    /// <param name="camera">The camera that follows the ship.</param>
    /// <param name="elapsedSeconds">The time since the previous frame.</param>
    private void UpdateFlight(PerspectiveCamera camera, double elapsedSeconds)
    {
        if (!isPiloting)
        {
            return;
        }

        if (Keyboard.IsKeyDown(Key.X))
        {
            spaceship.Stop();
        }
        else
        {
            spaceship.Throttle(GetKeyAxis(Key.W, Key.S), elapsedSeconds);
        }

        spaceship.Turn(
            GetKeyAxis(Key.Left, Key.Right),
            GetKeyAxis(Key.Up, Key.Down),
            GetKeyAxis(Key.E, Key.Q),
            elapsedSeconds);
        spaceship.Update(elapsedSeconds);

        camera.Position = spaceship.Position;
        camera.LookDirection = spaceship.Forward;
        camera.UpDirection = spaceship.Up;

        CockpitText.Text = FlightReadout.Format(
            camera.Position, camera.LookDirection, spaceship.Speed, loadedStars);
    }

    /// <summary>Converts a pair of opposing keys into an input of 1, -1 or 0.</summary>
    /// <param name="positive">The key giving a positive input.</param>
    /// <param name="negative">The key giving a negative input.</param>
    /// <returns>The combined input value.</returns>
    private static double GetKeyAxis(Key positive, Key negative)
    {
        double value = 0;
        if (Keyboard.IsKeyDown(positive))
        {
            value += 1;
        }

        if (Keyboard.IsKeyDown(negative))
        {
            value -= 1;
        }

        return value;
    }
}