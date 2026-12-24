using System.Diagnostics;
using System.Text;

namespace MyG.DriveAssistant.Core.Drives;

/// <summary>PDF üretim sonucu: PDF oluştuysa <see cref="Path"/> .pdf, değilse HTML'e düşülmüştür.</summary>
public sealed record PdfExportResult(bool PdfCreated, string Path, string? Message);

/// <summary>Raporu Microsoft Edge (headless) ile PDF'e basar. Edge yoksa ya da başarısızsa HTML kaydeder.</summary>
public static class PdfExport
{
    public const string EdgeRelativePath = @"Microsoft\Edge\Application\msedge.exe";
    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(30);

    /// <summary>Program Files (x86) ve Program Files altında msedge.exe arar.</summary>
    public static string? FindEdge(IEnumerable<string?> programFilesRoots, Func<string, bool>? exists = null)
    {
        exists ??= File.Exists;
        foreach (var root in programFilesRoots)
        {
            if (string.IsNullOrWhiteSpace(root)) continue;
            var candidate = System.IO.Path.Combine(root, EdgeRelativePath);
            if (exists(candidate)) return candidate;
        }
        return null;
    }

    public static string? FindEdge() => FindEdge(
    [
        Environment.GetEnvironmentVariable("ProgramFiles(x86)"),
        Environment.GetEnvironmentVariable("ProgramFiles"),
    ]);

    /// <summary>Edge komut satırı argümanları (tek dize; yollar tırnaklı).</summary>
    public static string BuildArguments(string userDataDir, string pdfPath, string htmlPath)
    {
        var uri = new Uri(htmlPath).AbsoluteUri;
        return $"--headless=new --disable-gpu --no-first-run --user-data-dir=\"{userDataDir}\" --no-pdf-header-footer --print-to-pdf=\"{pdfPath}\" \"{uri}\"";
    }

    /// <summary>
    /// html'den pdfPath'e PDF üretir. Olmazsa pdfPath'in uzantısı .html yapılıp HTML yazılır.
    /// </summary>
    public static async Task<PdfExportResult> ExportAsync(string html, string pdfPath, string? edgePath = null, CancellationToken ct = default)
    {
        edgePath ??= FindEdge();
        string? reason = null;
        if (edgePath is null)
        {
            reason = "Microsoft Edge bulunamadı.";
        }
        else
        {
            var tempDir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "MyGDA_pdf_" + Guid.NewGuid().ToString("N"));
            try
            {
                Directory.CreateDirectory(tempDir);
                var tempHtml = System.IO.Path.Combine(tempDir, "rapor.html");
                await File.WriteAllTextAsync(tempHtml, html, new UTF8Encoding(false), ct).ConfigureAwait(false);
                if (File.Exists(pdfPath)) File.Delete(pdfPath);
                var psi = new ProcessStartInfo(edgePath, BuildArguments(System.IO.Path.Combine(tempDir, "profile"), pdfPath, tempHtml))
                {
                    UseShellExecute = false,
                    CreateNoWindow = true,
                };
                using var proc = Process.Start(psi);
                if (proc is null)
                {
                    reason = "Edge başlatılamadı.";
                }
                else
                {
                    using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
                    cts.CancelAfter(Timeout);
                    try
                    {
                        await proc.WaitForExitAsync(cts.Token).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException) when (!ct.IsCancellationRequested)
                    {
                        try { proc.Kill(entireProcessTree: true); } catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception) { }
                        reason = "Edge 30 sn içinde bitmedi.";
                    }
                    if (reason is null && !(File.Exists(pdfPath) && new FileInfo(pdfPath).Length > 0))
                        reason = "PDF oluşmadı.";
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.ComponentModel.Win32Exception)
            {
                reason = ex.Message;
            }
            finally
            {
                try { Directory.Delete(tempDir, recursive: true); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            }
        }

        if (reason is null) return new PdfExportResult(true, pdfPath, null);

        var htmlPath = System.IO.Path.ChangeExtension(pdfPath, ".html");
        await File.WriteAllTextAsync(htmlPath, html, ct).ConfigureAwait(false);
        return new PdfExportResult(false, htmlPath, $"PDF üretilemedi ({reason}) HTML olarak kaydedildi.");
    }
}
