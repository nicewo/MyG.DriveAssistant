namespace MyG.DriveAssistant.Core.Drives;

public sealed partial record WiringDrawing
{
    // Yazı genişliği ölçülemez; 13 punto için cömert tahmin
    private const double CharWidth = 8, LineHeight = 18;

    /// <summary>
    /// Kılavuz şekli: her satır ayrı hizada; solda sürücü klemensi, ortada bağlantı sembolü, sağda karşı uç ve altında açıklaması.
    /// </summary>
    public static WiringDrawing From(ManualDiagram diagram)
    {
        ArgumentNullException.ThrowIfNull(diagram);
        var shapes = new List<DrawShape>();
        var edge = Math.Max(Edge, 44 + (diagram.Rows.Select(r => r.From.Length).DefaultIfEmpty(0).Max() * CharWidth));
        double a = edge + 60, b = edge + 100, end = edge + 160;
        // Başlık yoksa (ekran ayrıca yazıyor) ilk satır en üstte: y += Row sonrası 16 olur
        double y = 16 - Row, right = 0;
        if (!string.IsNullOrWhiteSpace(diagram.Title))
        {
            y = 26;
            Text(32, diagram.Title, LabelStyle.Text, 80);
            y += 18;
        }

        foreach (var row in diagram.Rows)
        {
            y += Row;
            var ink = row.Via is DiagramVia.Breaker or DiagramVia.Contactor ? InkStyle.Power : InkStyle.Wire;
            shapes.Add(new DrawLabel(edge - 12, y, row.From, LabelStyle.Terminal, AlignRight: true));
            shapes.Add(new DrawCircle(edge, y, 4, ink, Filled: false));
            Symbol(row.Via, ink);
            Text(end + 14, row.To, LabelStyle.Terminal, 48);
            if (!string.IsNullOrWhiteSpace(row.Label))
            {
                y += LineHeight;
                Text(end + 14, row.Label, LabelStyle.Caption, 56);
            }
        }

        if (diagram.Notes.Count > 0) y += 16;
        foreach (var note in diagram.Notes)
        {
            y += 24;
            Text(32, note, LabelStyle.Caption, 80);
        }
        return new WiringDrawing(Math.Max(760, right + 24), y + 28, shapes);

        // Uzun metni kelime sınırından böler; y son satırda kalır
        void Text(double x, string text, LabelStyle style, int max)
        {
            var first = true;
            foreach (var line in Wrap(text, max))
            {
                if (!first) y += LineHeight;
                shapes.Add(new DrawLabel(x, y, line, style));
                right = Math.Max(right, x + (line.Length * CharWidth));
                first = false;
            }
        }

        void Line(double x1, double y1, double x2, double y2, InkStyle ink) => shapes.Add(new DrawLine(x1, y1, x2, y2, ink));

        void Symbol(DiagramVia via, InkStyle ink)
        {
            if (via is DiagramVia.Wire or DiagramVia.Shield)
            {
                Line(edge + 4, y, end, y, ink);
                if (via == DiagramVia.Shield) shapes.Add(new DrawBox(a, y - 9, b - a, 18, InkStyle.Shield));
                return;
            }
            Line(edge + 4, y, a, y, ink);
            Line(b, y, end, y, ink);
            switch (via)
            {
                case DiagramVia.Contact:
                case DiagramVia.Breaker:
                case DiagramVia.Contactor:
                    Line(a, y, b - 2, y - 13, ink);
                    if (via == DiagramVia.Breaker)
                    {
                        Line(b - 4, y - 4, b + 4, y + 4, ink);
                        Line(b - 4, y + 4, b + 4, y - 4, ink);
                    }
                    if (via == DiagramVia.Contactor) shapes.Add(new DrawCircle(b, y, 4, ink, Filled: false));
                    break;
                case DiagramVia.Bridge:
                    Line(a, y, a, y - 9, ink);
                    Line(a, y - 9, b, y - 9, ink);
                    Line(b, y - 9, b, y, ink);
                    break;
                case DiagramVia.Pot:
                    var mid = (a + b) / 2;
                    shapes.Add(new DrawBox(a, y - 6, b - a, 12, ink));
                    Line(mid, y - 15, mid, y - 6, ink);
                    Line(mid - 4, y - 11, mid, y - 6, ink);
                    Line(mid + 4, y - 11, mid, y - 6, ink);
                    break;
                case DiagramVia.Relay:
                    shapes.Add(new DrawBox(a, y - 10, b - a, 20, ink));
                    Line(a, y + 10, b, y - 10, ink);
                    break;
                case DiagramVia.Resistor:
                    shapes.Add(new DrawBox(a, y - 6, b - a, 12, ink));
                    break;
                default:
                    throw new InvalidOperationException(via.ToString());
            }
        }
    }

    private static IEnumerable<string> Wrap(string text, int max)
    {
        var line = "";
        foreach (var word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (line.Length > 0 && line.Length + 1 + word.Length > max)
            {
                yield return line;
                line = "";
            }
            line = line.Length == 0 ? word : $"{line} {word}";
        }
        if (line.Length > 0) yield return line;
    }
}
