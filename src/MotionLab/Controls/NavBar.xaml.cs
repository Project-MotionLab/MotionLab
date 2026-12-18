namespace MotionLab.Controls;

public partial class NavBar : ContentView
{
    public NavBar() => InitializeComponent();

    private void OnMenuTapped(object? sender, TappedEventArgs e)
    {
        if (Shell.Current is { } shell)
            shell.FlyoutIsPresented = true;
    }
}
