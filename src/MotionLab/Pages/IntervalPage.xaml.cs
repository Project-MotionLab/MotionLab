namespace MotionLab.Pages;

public partial class IntervalPage : ContentPage
{
    private bool _picking;

    public IntervalPage()
    {
        InitializeComponent();

        if (PhotoFolder.Display is { } saved)
            FolderLabel.Text = saved;
    }

    private async void OnPickFolderTapped(object? sender, TappedEventArgs e)
    {
        if (_picking) return;
        _picking = true;
        try
        {
            var picked = await FolderPicker.PickAsync();
            if (picked is null) return;

            PhotoFolder.Save(picked);
            FolderLabel.Text = picked.DisplayPath;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Folder picker failed: {ex}");
#pragma warning disable CS0618
            await DisplayAlert("Ordner", "Der Ordner konnte nicht ausgewählt werden.", "OK");
#pragma warning restore CS0618
        }
        finally
        {
            _picking = false;
        }
    }
}
