using MyG.DriveAssistant.Core.Drives;

namespace MyG.DriveAssistant.Core.Tests;

public class PdfExportTests
{
    [Fact]
    public void FindEdge_PicksFirstExistingRoot()
    {
        var want = Path.Combine("C:", "pf", PdfExport.EdgeRelativePath);
        var found = PdfExport.FindEdge([Path.Combine("C:", "pf86"), Path.Combine("C:", "pf")], p => p == want);
        Assert.Equal(want, found);
    }

    [Fact]
    public void FindEdge_ReturnsNullWhenMissing() =>
        Assert.Null(PdfExport.FindEdge(["C:\\a", null, ""], _ => false));

    [Fact]
    public void BuildArguments_ContainsRequiredFlags()
    {
        var args = PdfExport.BuildArguments(@"C:\tmp\p", @"C:\out\r.pdf", @"C:\tmp\r.html");
        Assert.Contains("--headless=new", args);
        Assert.Contains("--disable-gpu --no-first-run", args);
        Assert.Contains("--no-pdf-header-footer", args);
        Assert.Contains("--user-data-dir=\"C:\\tmp\\p\"", args);
        Assert.Contains("--print-to-pdf=\"C:\\out\\r.pdf\"", args);
        Assert.Contains("\"file:///", args);
    }

    [Fact]
    public async Task Export_FallsBackToHtml_WhenEdgeMissing()
    {
        var dir = Path.Combine(Path.GetTempPath(), "pdftest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            var r = await PdfExport.ExportAsync("<html></html>", Path.Combine(dir, "r.pdf"), edgePath: Path.Combine(dir, "yok.exe"), TestContext.Current.CancellationToken);
            Assert.False(r.PdfCreated);
            Assert.EndsWith(".html", r.Path);
            Assert.True(File.Exists(r.Path));
        }
        finally { Directory.Delete(dir, true); }
    }
}
