namespace MotionLab.Pages;

public partial class LicensePage : ContentPage
{
    private bool _navigating;

    public LicensePage() => InitializeComponent();

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        if (_navigating) return;
        _navigating = true;
        try
        {
            if (Shell.Current is { } shell)
                await shell.GoToAsync("//Home");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Navigation failed: {ex}");
        }
        finally
        {
            _navigating = false;
        }
    }
}
