using AndroidX.Activity;
using global::Android.App;
using global::Android.Content;
using global::Android.Content.PM;
using global::Android.OS;
using global::Android.Provider;
using global::Android.Views;
using global::Android.Widget;

namespace DivisiBill.Platforms.Android;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTask,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize)]
#region Intent Filters to Support Opening an Archive
[IntentFilter(
    [Intent.ActionView, Intent.ActionOpenDocument, Intent.ActionGetContent],
    Categories = [Intent.CategoryDefault, Intent.CategoryBrowsable],
    DataMimeType = "application/zip"
    )]
[IntentFilter(
    [Intent.ActionView, Intent.ActionOpenDocument, Intent.ActionGetContent],
    Categories = [Intent.CategoryDefault, Intent.CategoryBrowsable],
    DataMimeType = "application/xml"
    )]
[IntentFilter(
    [Intent.ActionView, Intent.ActionOpenDocument, Intent.ActionGetContent],
    Categories = [Intent.CategoryDefault, Intent.CategoryBrowsable],
    DataMimeType = "text/xml"
    )]
[IntentFilter(
    [Intent.ActionSend],
    Categories = [Intent.CategoryDefault, Intent.CategoryBrowsable],
    DataMimeType = "application/zip"
)]
[IntentFilter(
    [Intent.ActionSend],
    Categories = [Intent.CategoryDefault, Intent.CategoryBrowsable],
    DataMimeType = "application/xml"
)]
[IntentFilter(
    [Intent.ActionSend],
    Categories = [Intent.CategoryDefault, Intent.CategoryBrowsable],
    DataMimeType = "text/xml"
)]
#endregion
public class MainActivity : MauiAppCompatActivity
{
    #region Contact Picking
    private const int PickContactRequestCode = 9142;
    private static TaskCompletionSource<(global::Android.Net.Uri?, string[]?)>? pendingContactRequest;
    private static string[]? pendingProjection;

    /// <summary>
    /// Presents the Android contact picker and asynchronously returns the selected contact.
    /// </summary>
    /// <returns>A task that returns the selected contact URI and requested contact data.</returns>
    /// <exception cref="InvalidOperationException">No current Android activity is available, a contact picker request is already in progress, or no activity is
    /// available to pick contacts.</exception>
    public static Task<(global::Android.Net.Uri?, string[]?)> PickContactAsync()
    {
        Activity activity = Platform.CurrentActivity
            ?? throw new InvalidOperationException("No current Android activity is available.");

        if (pendingContactRequest is not null)
            throw new InvalidOperationException("A contact picker request is already in progress.");

        Intent intent;
        if (OperatingSystem.IsAndroidVersionAtLeast(37))
        {
            intent = new Intent(ContactsPickerSessionContract.ActionPickContacts);
            List<string> requestedFields =
            [
                ContactsContract.CommonDataKinds.StructuredName.ContentItemType,
                ContactsContract.CommonDataKinds.Email.ContentItemType
            ];
            intent.PutStringArrayListExtra(
                ContactsPickerSessionContract.ExtraPickContactsRequestedDataFields,
                requestedFields);
            intent.PutExtra(ContactsPickerSessionContract.ExtraPickContactsMatchAllDataFields, false);
            intent.PutExtra(ContactsPickerSessionContract.ExtraPickContactsSelectionLimit, 1);
            intent.PutExtra(Intent.ExtraAllowMultiple, false);
            pendingProjection =
            [
                ContactsContract.Contacts.InterfaceConsts.DisplayNamePrimary,
                ContactsContract.Data.InterfaceConsts.Mimetype,
                ContactsContract.CommonDataKinds.StructuredName.GivenName,
                ContactsContract.CommonDataKinds.StructuredName.MiddleName,
                ContactsContract.CommonDataKinds.StructuredName.FamilyName,
                ContactsContract.CommonDataKinds.Email.Address,
                ContactsContract.CommonDataKinds.Email.InterfaceConsts.Type,
                ContactsContract.CommonDataKinds.Email.InterfaceConsts.Label
            ];
        }
        else // older Android Version, just return the contact URI and let the caller query for the data they want
        {
            intent = new Intent(Intent.ActionPick, ContactsContract.Contacts.ContentUri);
            pendingProjection =
            [
                ContactsContract.Contacts.InterfaceConsts.DisplayNamePrimary
            ];
        }

        pendingContactRequest = new TaskCompletionSource<(global::Android.Net.Uri?, string[]?)>();

        try
        {
            activity.StartActivityForResult(intent, PickContactRequestCode);
            return pendingContactRequest.Task;
        }
        catch (ActivityNotFoundException)
        {
            pendingContactRequest = null;
            throw new InvalidOperationException("No activity is available to pick contacts.");
        }
    }
    #endregion
    #region Restoring an Archive
    // Indicates that the process was started via a file intent
    public static bool IsIntentLaunch { get; private set; }

    /// <summary>
    /// Gets the Google Geo API key. This key is retrieved from the application's metadata in the Android manifest
    /// and is actually the same value as Generated.BuildInfo.DivisiBillMapsKey.
    /// </summary>
    public static string? GoogleGeoApiKey { get; private set; }

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        if (!System.Diagnostics.Debugger.IsAttached) // log the messages only if there's no debugger listening
            System.Diagnostics.Trace.Listeners.Add(new AndroidLogTraceListener());
        Services.Utilities.DebugMsg($"MainActivity.OnCreate: MainActivity created: Intent = {Intent?.Action}");

        // Evaluate before base.OnCreate so MAUI can query this very early
        IsIntentLaunch = IsFileIntent(Intent);

        base.OnCreate(savedInstanceState);
        if (Intent?.Action == Intent.ActionMain)
        {
            Platform.Init(this, savedInstanceState);
            OnBackPressedDispatcher.AddCallback(this, new BackPress(this));
            // As long as we're forced to show an inset area in .NET10 as of 11/19/25, use it to display status
            // Window.AddFlags(WindowManagerFlags.Fullscreen); 
            Window?.SetSoftInputMode(SoftInput.AdjustPan);
            var appInfo = global::Android.App.Application.Context.PackageManager!
                .GetApplicationInfo(
                    global::Android.App.Application.Context.PackageName!,
                    PackageInfoFlags.MetaData);

            GoogleGeoApiKey = appInfo.MetaData?.GetString("com.google.android.geo.API_KEY");
        }
        else if (Intent is not null)
            HandleIntent(Intent);
    }
    public override void OnRequestPermissionsResult(int requestCode, string[] permissions, Permission[] grantResults)
    {
        Platform.OnRequestPermissionsResult(requestCode, permissions, grantResults);
        base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
    }

    protected override void OnActivityResult(int requestCode, Result resultCode, Intent? data)
    {
        if (requestCode == PickContactRequestCode)
        {
            TaskCompletionSource<(global::Android.Net.Uri?, string[]?)>? pendingRequest = pendingContactRequest;
            pendingContactRequest = null;

            if (pendingRequest is not null)
            {
                global::Android.Net.Uri? selectedUri = resultCode == Result.Ok ? data?.Data : null;
                pendingRequest.TrySetResult((selectedUri, pendingProjection));
            }

            return;
        }

        base.OnActivityResult(requestCode, resultCode, data);
    }

    protected override void OnNewIntent(Intent? intent)
    {
        base.OnNewIntent(intent);
        HandleIntent(intent);
    }
    private static bool IsFileIntent(Intent? intent)
    {
        if (intent is null)
            return false;

        string? action = intent.Action;
        return action is Intent.ActionView
            or Intent.ActionOpenDocument
            or Intent.ActionGetContent
            or Intent.ActionSend;
    }
    private void HandleIntent(Intent? intent)
    {
        if (intent is null || !IsFileIntent(intent))
            return;

        global::Android.Net.Uri? uri;
        string? mimeType;

        if (intent.Action == Intent.ActionSend)
        {
            uri = GetUriFromIntent(intent);
            mimeType = intent.Type;
        }
        else
        {
            uri = intent.Data;
            mimeType = intent.Type;
        }

        if (uri is not null && !string.IsNullOrEmpty(mimeType))
            StreamDispatcher.Dispatch(uri, mimeType);
    }
    private global::Android.Net.Uri? GetUriFromIntent(Intent intent)
    {
        if (OperatingSystem.IsAndroidVersionAtLeast(33))
        {
            // New API (Android 13+)
            return intent.GetParcelableExtra(
                Intent.ExtraStream,
                Java.Lang.Class.FromType(typeof(global::Android.Net.Uri))
            ) as global::Android.Net.Uri;
        }
        else
        {
            // Old API (Android 12 and below)
            return intent.GetParcelableExtra(Intent.ExtraStream) as global::Android.Net.Uri;
        }
    }
    #endregion
}

#region Handling Double Back Press to Quit
internal class BackPress(Activity activity) : OnBackPressedCallback(true)
{
    private long backPressed;

    public override void HandleOnBackPressed()
    {
        if (Shell.Current is not AppShell shell || !shell.HandleBackRequest())
        {
            const int delay = 2000; // same as the lifetime of the toast
            if (backPressed + delay > DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())
                activity.Finish();
            else
            {
                Toast.MakeText(activity, "Repeat to Close", ToastLength.Short)?.Show();
                backPressed = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            }
        }
    }
}
#endregion
