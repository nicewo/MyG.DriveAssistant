using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Hardware.Usb;
using Android.OS;
using Android.Views;
using AndroidX.Activity;
using AndroidX.Core.View;
using View = Android.Views.View;
using WebView = Android.Webkit.WebView;

namespace MyG.DriveAssistant.Mobile;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode
        | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
// USB çevirici takılınca uygulama açılır (izin de birlikte verilmiş olur)
[IntentFilter([UsbManager.ActionUsbDeviceAttached])]
[MetaData(UsbManager.ActionUsbDeviceAttached, Resource = "@xml/device_filter")]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        // Koyu zemin üzerinde açık renk sistem simgeleri
        if (Window is { } window && WindowCompat.GetInsetsController(window, window.DecorView) is { } bars)
        {
            bars.AppearanceLightStatusBars = false;
            bars.AppearanceLightNavigationBars = false;
        }

        OnBackPressedDispatcher.AddCallback(this, new BackCallback(this));
    }

    private static WebView? FindWebView(View? view)
    {
        if (view is WebView web) return web;
        if (view is not ViewGroup group) return null;
        for (var i = 0; i < group.ChildCount; i++)
            if (FindWebView(group.GetChildAt(i)) is { } found) return found;
        return null;
    }

    // Geri tuşu: WebView geçmişinde geri git, geçmiş yoksa arka plana al
    private sealed class BackCallback(MainActivity activity) : OnBackPressedCallback(true)
    {
        public override void HandleOnBackPressed()
        {
            if (FindWebView(activity.Window?.DecorView) is { } web && web.CanGoBack()) web.GoBack();
            else activity.MoveTaskToBack(true);
        }
    }
}
