using Microsoft.Maui.Devices.Sensors;

namespace app_fil_rouge.Services;

/// <summary>
/// Petite enveloppe autour de l'accéléromètre MAUI, partagée par les écrans de séance :
/// - Start() : s'abonne à ShakeDetected et démarre le capteur,
/// - Stop()  : se désabonne et ARRÊTE le capteur (appelé dans OnDisappearing),
/// - un délai minimal entre deux secousses évite de « passer » plusieurs exercices d'un coup.
/// </summary>
public class ShakeDetector
{
    private static readonly TimeSpan Cooldown = TimeSpan.FromSeconds(1.2);

    private readonly Action _onShake;
    private DateTime _lastShake = DateTime.MinValue;
    private bool _isStarted;

    public ShakeDetector(Action onShake)
    {
        _onShake = onShake;
    }

    public static bool IsSupported => Accelerometer.Default.IsSupported;

    public void Start()
    {
        if (!IsSupported || _isStarted) return;

        Accelerometer.Default.ShakeDetected += OnShakeDetected;
        if (!Accelerometer.Default.IsMonitoring)
        {
            Accelerometer.Default.Start(SensorSpeed.Game);
        }
        _isStarted = true;
    }

    public void Stop()
    {
        if (!IsSupported || !_isStarted) return;

        Accelerometer.Default.ShakeDetected -= OnShakeDetected;
        if (Accelerometer.Default.IsMonitoring)
        {
            Accelerometer.Default.Stop();
        }
        _isStarted = false;
    }

    private void OnShakeDetected(object? sender, EventArgs e)
    {
        DateTime now = DateTime.Now;
        if (now - _lastShake < Cooldown) return;
        _lastShake = now;

        // L'évènement du capteur n'arrive pas forcément sur le thread de l'interface
        MainThread.BeginInvokeOnMainThread(_onShake);
    }
}
