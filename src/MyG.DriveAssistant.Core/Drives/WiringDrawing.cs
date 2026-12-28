using System.Globalization;
using System.Net;
using System.Text;

namespace MyG.DriveAssistant.Core.Drives;

public enum InkStyle { Frame, Shield, Wire, Power }
public enum LabelStyle { Terminal, Text, Caption, Warning }

public abstract record DrawShape;
public sealed record DrawLine(double X1, double Y1, double X2, double Y2, InkStyle Ink) : DrawShape;
public sealed record DrawBox(double X, double Y, double Width, double Height, InkStyle Ink) : DrawShape;
public sealed record DrawCircle(double X, double Y, double Radius, InkStyle Ink, bool Filled) : DrawShape;
/// <summary>Y, yazının dikey ortasıdır.</summary>
public sealed record DrawLabel(double X, double Y, string Text, LabelStyle Style, bool AlignRight = false) : DrawShape;

/// <summary>
/// Plandaki bağlantıların çizimi. Ekran ve rapor aynı şekilleri çizer; bağlantı bilgisi yalnız <see cref="SetupPlan.Connections"/>'tan gelir.
/// </summary>
public sealed partial record WiringDrawing(double Width, double Height, IReadOnlyList<DrawShape> Shapes)
{
    private const double Edge = 240, Bus = 400, Row = 32;

    public static WiringDrawing From(SetupPlan plan)
    {
        ArgumentNullException.ThrowIfNull(plan);
        var shapes = new List<DrawShape>();
        double y = 26;
        shapes.Add(new DrawLabel(32, y, plan.Drive.ToString(), LabelStyle.Text));
        Power();
        foreach (var group in plan.Connections.GroupBy(c => (c.Kind, c.To)))
        {
            Caption(group.Key.Kind switch
            {
                ConnectionKind.Contact => "Kumanda girişleri",
                ConnectionKind.Bridge => "Köprü",
                ConnectionKind.Relay => "Arıza rölesi",
                ConnectionKind.Rs485 => "RS-485",
                _ => "Hız potu",
            });
            if (group.Key.To is { } common) Switched([.. group], common);
            else External([.. group], group.Key.Kind);
        }
        shapes.Insert(0, new DrawBox(20, 8, Edge - 20, y + 12, InkStyle.Frame));
        return new WiringDrawing(760, y + 28, shapes);

        void Caption(string text)
        {
            y += 38;
            shapes.Add(new DrawLabel(32, y, text, LabelStyle.Caption));
            y += 28;
        }

        void Terminal(string name, double x2, InkStyle ink = InkStyle.Wire)
        {
            shapes.Add(new DrawLabel(Edge - 12, y, name, LabelStyle.Terminal, AlignRight: true));
            shapes.Add(new DrawCircle(Edge, y, 4, ink, Filled: false));
            if (x2 > Edge) shapes.Add(new DrawLine(Edge + 4, y, x2, y, ink));
        }

        void Contact(double from, double to, InkStyle ink)
        {
            shapes.Add(new DrawLine(Edge + 4, y, from, y, ink));
            shapes.Add(new DrawLine(from, y, to - 2, y - 13, ink));
            shapes.Add(new DrawLine(to, y, Bus, y, ink));
        }

        void Power()
        {
            Caption("Güç");
            Terminal("Şebeke girişi", 0, InkStyle.Power);
            Contact(310, 340, InkStyle.Power);
            shapes.Add(new DrawLabel(Bus + 14, y, $"Sigorta / şalter → şebeke, {plan.Supply.Name}", LabelStyle.Text));
            y += Row + 4;
            Terminal("U  V  W", Bus, InkStyle.Power);
            shapes.Add(new DrawCircle(Bus + 16, y, 16, InkStyle.Power, Filled: false));
            shapes.Add(new DrawLabel(Bus + 10, y, "M", LabelStyle.Terminal));
            var m = plan.Motor;
            shapes.Add(new DrawLabel(Bus + 44, y, string.Create(CultureInfo.GetCultureInfo("tr-TR"), $"{m.Power:0.##} kW · {m.Voltage:0.#} V · {m.Current:0.##} A"), LabelStyle.Text));
            y += Row + 4;
            Terminal("PE", Bus);
            for (var i = 0; i < 3; i++) shapes.Add(new DrawLine(Bus + (i * 5), y - 10 + (i * 3), Bus + (i * 5), y + 10 - (i * 3), InkStyle.Wire));
            shapes.Add(new DrawLabel(Bus + 24, y, "Sürücü ve motor gövdesi topraklanır", LabelStyle.Text));
            y += 26;
            shapes.Add(new DrawLabel(Edge + 14, y, "Şebekeyi U, V, W klemenslerine bağlama: sürücü yanar.", LabelStyle.Warning));
        }

        // Her eleman giriş ile ortak klemens arasında
        void Switched(IReadOnlyList<PlanConnection> rows, string common)
        {
            var top = y;
            foreach (var c in rows)
            {
                if (c.Kind == ConnectionKind.Bridge)
                {
                    Terminal(c.From, Bus);
                }
                else
                {
                    Terminal(c.From, 0);
                    Contact(310, 340, InkStyle.Wire);
                }
                shapes.Add(new DrawLabel(Bus + 14, y, c.Via, LabelStyle.Text));
                if (y > top) shapes.Add(new DrawCircle(Bus, y, 3, InkStyle.Wire, Filled: true));
                y += Row;
            }
            Terminal(common, Bus);
            shapes.Add(new DrawLine(Bus, top, Bus, y, InkStyle.Wire));
        }

        // Teller sürücü dışındaki elemanda biter
        void External(IReadOnlyList<PlanConnection> rows, ConnectionKind kind)
        {
            var top = y;
            foreach (var c in rows)
            {
                // Potun orta ucu dirence okla gelir
                Terminal(c.From, Bus);
                if (kind == ConnectionKind.Pot && c != rows[0] && c != rows[^1])
                {
                    shapes.Add(new DrawLine(Bus - 9, y - 5, Bus, y, InkStyle.Wire));
                    shapes.Add(new DrawLine(Bus - 9, y + 5, Bus, y, InkStyle.Wire));
                }
                shapes.Add(new DrawLabel(Bus + 26, y, c.Via, LabelStyle.Text));
                y += Row;
            }
            y -= Row;
            if (kind == ConnectionKind.Pot)
            {
                shapes.Add(new DrawBox(Bus, top - 8, 14, y - top + 16, InkStyle.Wire));
                return;
            }
            shapes.Add(new DrawBox(Bus, top - 15, 340, y - top + 30, InkStyle.Frame));
            if (kind != ConnectionKind.Rs485) return;
            shapes.Add(new DrawBox(290, top - 11, 60, y - top + 22, InkStyle.Shield));
            y += 28;
            shapes.Add(new DrawLabel(Edge + 14, y, "Bükümlü çift, ekranlı kablo. Hattın iki ucunda 120 Ω sonlandırma.", LabelStyle.Caption));
        }
    }

    /// <summary>Rapora gömülecek SVG (beyaz kâğıt renkleriyle).</summary>
    public string ToSvg()
    {
        var b = new StringBuilder();
        b.Append(CultureInfo.InvariantCulture, $"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 {Width} {Height}\" style=\"width:100%;max-height:230mm;display:block\" font-family=\"Segoe UI,Arial,sans-serif\">");
        foreach (var shape in Shapes)
        {
            _ = shape switch
            {
                DrawLine l => b.Append(CultureInfo.InvariantCulture, $"<line x1=\"{l.X1}\" y1=\"{l.Y1}\" x2=\"{l.X2}\" y2=\"{l.Y2}\" {Stroke(l.Ink)}/>"),
                DrawBox r => b.Append(CultureInfo.InvariantCulture, $"<rect x=\"{r.X}\" y=\"{r.Y}\" width=\"{r.Width}\" height=\"{r.Height}\" rx=\"3\" fill=\"none\" {Stroke(r.Ink)}/>"),
                DrawCircle c => b.Append(CultureInfo.InvariantCulture, $"<circle cx=\"{c.X}\" cy=\"{c.Y}\" r=\"{c.Radius}\" fill=\"{(c.Filled ? Color(c.Ink) : "#fff")}\" {Stroke(c.Ink)}/>"),
                DrawLabel t => b.Append(CultureInfo.InvariantCulture, $"<text x=\"{t.X}\" y=\"{t.Y}\" dominant-baseline=\"central\"{(t.AlignRight ? " text-anchor=\"end\"" : "")} {Font(t.Style)}>{WebUtility.HtmlEncode(t.Text)}</text>"),
                _ => throw new InvalidOperationException(shape.GetType().Name),
            };
        }
        return b.Append("</svg>").ToString();

        static string Color(InkStyle ink) => ink switch { InkStyle.Power => "#c2410c", InkStyle.Wire => "#0b63b5", _ => "#7a848f" };
        static string Stroke(InkStyle ink) => $"stroke=\"{Color(ink)}\" stroke-width=\"{(ink == InkStyle.Power ? "2.4" : "1.5")}\"{(ink == InkStyle.Shield ? " stroke-dasharray=\"5 4\"" : "")}";
        static string Font(LabelStyle s) => s switch
        {
            LabelStyle.Terminal => "font-size=\"13\" font-weight=\"600\" fill=\"#16191d\"",
            LabelStyle.Caption => "font-size=\"12\" fill=\"#5a636d\"",
            LabelStyle.Warning => "font-size=\"12\" font-weight=\"600\" fill=\"#b45309\"",
            _ => "font-size=\"13\" fill=\"#16191d\"",
        };
    }
}
