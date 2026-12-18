namespace MotionLab.Pages;

public partial class HomePage : ContentPage
{
    private bool _navigating;

    public HomePage() => InitializeComponent();

    private async void OnCardTapped(object? sender, TappedEventArgs e)
    {
        if (_navigating || e.Parameter is not string route) return;
        _navigating = true;
        try
        {
            if (Shell.Current is { } shell)
                await shell.GoToAsync(route);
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
