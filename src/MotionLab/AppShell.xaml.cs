namespace MotionLab;

public partial class AppShell : Shell
{
    private bool _initializing;

    public AppShell()
    {
        InitializeComponent();

        // Set the switch to the current system theme WITHOUT firing the Toggled handler
        // while the Shell is still being constructed (changing the app theme in the
        // middle of window creation is unstable on Android and restyles everything twice).
        _initializing = true;
        bool dark = Application.Current?.RequestedTheme == AppTheme.Dark;
        ThemeSwitch.IsToggled = dark;
        _initializing = false;

        // Same behaviour as before (theme is pinned to what the system had at launch),
        // but applied after the first frame instead of during startup.
        if (dark)
            Dispatcher.Dispatch(() => ApplyTheme(true));
    }

    private void OnThemeToggled(object? sender, ToggledEventArgs e)
    {
        if (_initializing) return;
        ApplyTheme(e.Value);
    }

    private static void ApplyTheme(bool dark)
    {
        var app = Application.Current;
        if (app is null) return;

        var target = dark ? AppTheme.Dark : AppTheme.Light;
        if (app.UserAppTheme != target)          // skip redundant, expensive re-theming
            app.UserAppTheme = target;
    }
}
