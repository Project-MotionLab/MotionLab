namespace MotionLab;

/// <summary>A folder chosen by the user.</summary>
/// <param name="DisplayPath">Text shown in the UI, e.g. "📁 DCIM / MotionLab".</param>
/// <param name="Location">Windows: normal folder path. Android: content:// tree URI (not a normal path!).</param>
public sealed record PickedFolder(string DisplayPath, string Location);

/// <summary>Remembers the chosen photo folder between app starts (built-in Preferences, no package).</summary>
public static class PhotoFolder
{
    private const string DisplayKey = "photoFolderDisplay";
    private const string LocationKey = "photoFolderLocation";

    public static string? Display => Get(DisplayKey);
    public static string? Location => Get(LocationKey);

    public static void Save(PickedFolder folder)
    {
        try
        {
            Preferences.Set(DisplayKey, folder.DisplayPath);
            Preferences.Set(LocationKey, folder.Location);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Saving folder failed: {ex}");
        }
    }

    private static string? Get(string key)
    {
        try { var v = Preferences.Get(key, string.Empty); return v.Length == 0 ? null : v; }
        catch { return null; }
    }
}

/// <summary>Opens the system dialog to choose a FOLDER (not a file). Uses only built-in platform APIs.</summary>
public static class FolderPicker
{
#if ANDROID
    private const int RequestCode = 0x4D4C;
    private static TaskCompletionSource<PickedFolder?>? _tcs;

    public static Task<PickedFolder?> PickAsync()
    {
        var activity = Microsoft.Maui.ApplicationModel.Platform.CurrentActivity
                       ?? throw new InvalidOperationException("Keine aktive Activity.");

        _tcs?.TrySetResult(null);
        var tcs = _tcs = new TaskCompletionSource<PickedFolder?>();

        var intent = new global::Android.Content.Intent(global::Android.Content.Intent.ActionOpenDocumentTree);
        intent.AddFlags(global::Android.Content.ActivityFlags.GrantReadUriPermission
                      | global::Android.Content.ActivityFlags.GrantWriteUriPermission
                      | global::Android.Content.ActivityFlags.GrantPersistableUriPermission
                      | global::Android.Content.ActivityFlags.GrantPrefixUriPermission);

#pragma warning disable CS0618 // classic API, works on every Android version
        activity.StartActivityForResult(intent, RequestCode);
#pragma warning restore CS0618
        return tcs.Task;
    }

    /// <summary>Called from MainActivity.OnActivityResult.</summary>
    public static void OnAndroidResult(int requestCode, global::Android.App.Result resultCode, global::Android.Content.Intent? data)
    {
        if (requestCode != RequestCode) return;

        var tcs = _tcs;
        _tcs = null;
        if (tcs is null) return;

        var uri = data?.Data;
        if (resultCode != global::Android.App.Result.Ok || uri is null)
        {
            tcs.TrySetResult(null);
            return;
        }

        try
        {
            // keep access to the folder after the app is restarted
            Microsoft.Maui.ApplicationModel.Platform.CurrentActivity?.ContentResolver?.TakePersistableUriPermission(
                uri,
                global::Android.Content.ActivityFlags.GrantReadUriPermission
                | global::Android.Content.ActivityFlags.GrantWriteUriPermission);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"TakePersistableUriPermission failed: {ex}");
        }

        tcs.TrySetResult(new PickedFolder(Describe(uri), uri.ToString() ?? string.Empty));
    }

    private static string Describe(global::Android.Net.Uri uri)
    {
        try
        {
            var id = global::Android.Provider.DocumentsContract.GetTreeDocumentId(uri) ?? string.Empty; // e.g. "primary:DCIM/MotionLab"
            int idx = id.IndexOf(':');
            string volume = idx > 0 ? id[..idx] : string.Empty;
            string path = idx >= 0 ? id[(idx + 1)..] : id;
            bool primary = volume.Equals("primary", StringComparison.OrdinalIgnoreCase);

            if (path.Length == 0) path = primary ? "Interner Speicher" : volume;
            else if (!primary && volume.Length > 0) path = volume + "/" + path;

            return "📁 " + path.Replace("/", " / ");
        }
        catch
        {
            return "📁 " + uri;
        }
    }
#elif WINDOWS
    public static async Task<PickedFolder?> PickAsync()
    {
        var window = Application.Current?.Windows.FirstOrDefault()?.Handler?.PlatformView as Microsoft.UI.Xaml.Window;
        if (window is null) return null;

        var picker = new global::Windows.Storage.Pickers.FolderPicker
        {
            SuggestedStartLocation = global::Windows.Storage.Pickers.PickerLocationId.PicturesLibrary
        };
        picker.FileTypeFilter.Add("*");
        WinRT.Interop.InitializeWithWindow.Initialize(picker, WinRT.Interop.WindowNative.GetWindowHandle(window));

        var folder = await picker.PickSingleFolderAsync();
        return folder is null ? null : new PickedFolder("📁 " + folder.Path, folder.Path);
    }
#else
    // iOS / Mac Catalyst are not used by this project.
    public static Task<PickedFolder?> PickAsync() => Task.FromResult<PickedFolder?>(null);
#endif
}
