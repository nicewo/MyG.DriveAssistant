using System.Globalization;
using System.Net;
using System.Text;

namespace MyG.DriveAssistant.Core.Drives;

/// <summary>Rapor başlığı. Boş alan raporda elle doldurulacak çizgi olarak çıkar.</summary>
public sealed record ReportInfo(string Customer, string Machine, string DriveSerial, string Technician, DateTime Date);

/// <summary>Devreye alma belgesi: tek dosya HTML (yazdırınca A4, tarayıcıdan PDF alınır).</summary>
public static class SetupReport
{
    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    public static string ToHtml(SetupPlan plan, ReportInfo info, IReadOnlySet<string> doneCodes, IReadOnlySet<string> verifiedCodes, string version, DriveBadge? badge = null)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(info);
        ArgumentNullException.ThrowIfNull(doneCodes);
        ArgumentNullException.ThrowIfNull(verifiedCodes);
        if (plan.HasErrors) throw new InvalidOperationException("Hatalı plandan rapor üretilmez.");

        var m = plan.Motor;
        var done = plan.Items.Count(i => doneCodes.Contains(i.Code));
        var verified = plan.Items.Count(i => verifiedCodes.Contains(i.Code));
        var b = new StringBuilder();
        b.Append("""
            <!doctype html><html lang="tr"><head><meta charset="utf-8"><title>Devreye alma raporu</title><style>
            @page{size:A4;margin:14mm 12mm}
            @media print{body{max-width:none;margin:0;padding:0}}
            svg,.sign,h2+p{break-inside:avoid}svg{max-width:100%;height:auto}
            body{font:11pt/1.4 "Segoe UI",Arial,sans-serif;color:#16191d;max-width:190mm;margin:10mm auto;padding:0 4mm}
            h1{font-size:18pt;margin:0}h2{font-size:12.5pt;margin:16pt 0 5pt;border-bottom:2px solid #2d9cff;padding-bottom:2pt}
            table{border-collapse:collapse;width:100%;font-size:10pt}th,td{border:1px solid #c4cad1;padding:3pt 5pt;text-align:left;vertical-align:top}
            th{background:#eef2f6}tr{break-inside:avoid}h2{break-after:avoid}thead{display:table-header-group}
            .c{font-family:Consolas,monospace;white-space:nowrap}.v{font-weight:600}small{color:#5a636d}
            .open{color:#b45309;font-weight:600}.sign td{height:16mm}
            </style></head><body>
            """);
        b.Append("<h1>Devreye alma raporu</h1><small>MyG Drive Assistant ").Append(H(version)).Append("</small>");

        b.Append("<h2>Genel</h2><table>");
        Row("Müşteri", info.Customer);
        Row("Makine", info.Machine);
        Row("Sürücü", $"{plan.Drive} · {plan.Supply.Name}");
        Row("Veri durumu", (badge ?? DriveBadge.Of(plan.Drive)).Detail);
        Row("Sürücü seri no", info.DriveSerial);
        Row("Uygulama", plan.Recipe.Name);
        Row("Motor", string.Create(Tr, $"{m.Power:0.##} kW · {m.Voltage:0.#} V · {m.Current:0.##} A · {m.Frequency:0.##} Hz · {m.Speed:0} d/dk ({m.Poles} kutup)"));
        Row("Tarih", info.Date.ToString("dd.MM.yyyy", Tr));
        Row("Yapan", info.Technician);
        b.Append("</table>");

        b.Append("<h2>Bağlantı çizimi</h2><div style=\"break-inside:avoid\">").Append(WiringDrawing.From(plan).ToSvg()).Append("</div>");
        b.Append("<h2>Bağlantılar</h2><table><thead><tr><th>Klemens</th><th>Arada / karşı uç</th><th>Klemens</th><th>Not</th></tr></thead>");
        foreach (var c in plan.Connections) Cells(("c", c.From), ("", c.Via), ("c", c.To ?? "—"), ("", c.Note ?? ""));
        b.Append("</table>");

        b.Append("<h2>Parametreler</h2><p").Append(done == plan.Items.Count ? ">" : " class=\"open\">")
            .Append(Tr, $"{plan.Items.Count} parametreden {done} tanesi girildi olarak işaretlendi. ")
            .Append(Tr, $"{verified} tanesi sürücüden geri okunarak doğrulandı (✔); ☑ işareti teknisyenin beyanıdır.</p>");
        b.Append("<table><thead><tr><th></th><th>Kod</th><th>Parametre</th><th>Değer</th><th>Anlamı</th><th>Fabrika</th></tr></thead>");
        foreach (var i in plan.Items)
        {
            Cells(("", verifiedCodes.Contains(i.Code) ? "✔" : doneCodes.Contains(i.Code) ? "☑" : "☐"), ("c", i.Code), ("", i.Name), ("c v", i.ValueText), ("", i.Meaning), ("c", i.DefaultText));
        }
        b.Append("</table>");

        if (plan.Registers.Count > 0)
        {
            Registers("Anlık izleme (oku)", plan.LiveRegisters);
            if (plan.SpeedHint is { } hint) b.Append("<p>").Append(H(hint)).Append("</p>");
            b.Append("<p><small>").Append(H(SetupPlan.ReadNote)).Append("</small></p>");
            Registers("Diğer PLC register’ları", plan.OtherRegisters);
        }

        b.Append("<h2>Uyarılar</h2><ul>");
        foreach (var w in plan.Messages) b.Append(w.Level == MessageLevel.Warning ? "<li class=\"open\">" : "<li>").Append(H(w.Text)).Append("</li>");
        b.Append("</ul><h2>Teslim</h2><table class=\"sign\"><tr><td>Devreye alan (ad, imza)</td><td>Teslim alan (ad, imza)</td></tr></table>");
        b.Append("<p><small>Veri kaynağı: ").Append(H(plan.Drive.Source)).Append("</small></p></body></html>");
        return b.ToString();

        void Registers(string title, IReadOnlyList<DriveRegister> registers)
        {
            if (registers.Count == 0) return;
            b.Append("<h2>").Append(H(title)).Append("</h2><table><thead><tr><th>Ad</th><th>Adres</th><th>Açıklama</th></tr></thead>");
            foreach (var r in registers) Cells(("", r.Name), ("c", r.AddressText), ("", r.Description));
            b.Append("</table>");
        }

        void Row(string name, string value) =>
            b.Append("<tr><th style=\"width:32%\">").Append(H(name)).Append("</th><td>").Append(string.IsNullOrWhiteSpace(value) ? "&nbsp;" : H(value)).Append("</td></tr>");

        void Cells(params ReadOnlySpan<(string Css, string Text)> cells)
        {
            b.Append("<tr>");
            foreach (var (css, text) in cells) b.Append("<td class=\"").Append(css).Append("\">").Append(H(text)).Append("</td>");
            b.Append("</tr>");
        }
    }

    private static string H(string s) => WebUtility.HtmlEncode(s);
}
