namespace MotionLab.Pages;

public partial class SplashPage : ContentPage
{
    private bool _started;

    public SplashPage() => InitializeComponent();

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // OnAppearing can fire more than once; run the splash only once.
        if (_started) return;
        _started = true;

        try
        {
            await Progress.ProgressTo(1, 1500, Easing.Linear);

            if (Shell.Current is { } shell)
                await shell.GoToAsync("//Home");
        }
        catch (Exception ex)
        {
            // async void: an unhandled exception here would kill the app.
            System.Diagnostics.Debug.WriteLine($"Splash navigation failed: {ex}");
        }
    }
}
