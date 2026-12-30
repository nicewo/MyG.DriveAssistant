using System.Text;
using Android.Content;
using Android.Print;
using MyG.DriveAssistant.Ui.Services;
using WebView = Android.Webkit.WebView;
using WebViewClient = Android.Webkit.WebViewClient;

namespace MyG.DriveAssistant.Mobile.Services;

public sealed class AndroidFileActions : IFileActions
{
    // Yazdırma işi sayfayı sonradan okur; WebView çöp toplanmasın diye tutulur
    private WebView? printView;

    public async Task<string> ShareAsync(string name, string content, string type)
    {
        var path = Path.Combine(FileSystem.CacheDirectory, name);
        await File.WriteAllTextAsync(path, content, new UTF8Encoding(false));
        await Share.Default.RequestAsync(new ShareFileRequest(name, new ShareFile(path, type)));
        return "shared";
    }

    public Task<bool> PrintAsync(string html) => MainThread.InvokeOnMainThreadAsync(() =>
    {
        if (Platform.CurrentActivity is not { } activity) return false;
        printView = new WebView(activity);
        printView.SetWebViewClient(new PrintClient(activity));
        printView.LoadDataWithBaseURL(null, html, "text/html", "UTF-8", null);
        return true;
    });

    private sealed class PrintClient(Context activity) : WebViewClient
    {
        private bool printed;

        public override void OnPageFinished(WebView? view, string? url)
        {
            if (printed || view is null) return;
            if (activity.GetSystemService(Context.PrintService) is not PrintManager manager) return;
            printed = true;
            const string job = "MyG Drive Assistant";
            manager.Print(job, view.CreatePrintDocumentAdapter(job), null);
        }
    }
}
