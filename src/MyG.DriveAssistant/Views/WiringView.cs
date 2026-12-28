using System.Globalization;
using System.Windows;
using System.Windows.Media;
using MyG.DriveAssistant.Core.Drives;

namespace MyG.DriveAssistant.Views;

/// <summary><see cref="WiringDrawing"/> şekillerini ekrana çizer; genişliğe göre ölçeklenir.</summary>
public sealed class WiringView : FrameworkElement
{
    public static readonly DependencyProperty PlanProperty = DependencyProperty.Register(
        nameof(Plan), typeof(SetupPlan), typeof(WiringView),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender,
            (d, e) => ((WiringView)d)._drawing = e.NewValue is SetupPlan p ? WiringDrawing.From(p) : null));

    /// <summary>Kılavuz şekli; <see cref="Plan"/> yerine verilir.</summary>
    public static readonly DependencyProperty DiagramProperty = DependencyProperty.Register(
        nameof(Diagram), typeof(ManualDiagram), typeof(WiringView),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender,
            (d, e) => ((WiringView)d)._drawing = e.NewValue is ManualDiagram m ? WiringDrawing.From(m) : null));

    private WiringDrawing? _drawing;

    public SetupPlan? Plan
    {
        get => (SetupPlan?)GetValue(PlanProperty);
        set => SetValue(PlanProperty, value);
    }

    public ManualDiagram? Diagram
    {
        get => (ManualDiagram?)GetValue(DiagramProperty);
        set => SetValue(DiagramProperty, value);
    }

    private static double ScaleFor(WiringDrawing d, double width) => double.IsFinite(width) ? Math.Min(1.25, width / d.Width) : 1;

    protected override Size MeasureOverride(Size availableSize)
    {
        if (_drawing is not { } d) return default;
        var s = ScaleFor(d, availableSize.Width);
        return new Size(d.Width * s, d.Height * s);
    }

    protected override void OnRender(DrawingContext drawingContext)
    {
        if (_drawing is not { } d) return;
        var scale = ScaleFor(d, ActualWidth);
        var dpi = VisualTreeHelper.GetDpi(this).PixelsPerDip;
        drawingContext.PushTransform(new ScaleTransform(scale, scale));
        foreach (var shape in d.Shapes)
        {
            switch (shape)
            {
                case DrawLine l:
                    drawingContext.DrawLine(Ink(l.Ink), new Point(l.X1, l.Y1), new Point(l.X2, l.Y2));
                    break;
                case DrawBox r:
                    drawingContext.DrawRoundedRectangle(null, Ink(r.Ink), new Rect(r.X, r.Y, r.Width, r.Height), 3, 3);
                    break;
                case DrawCircle c:
                    drawingContext.DrawEllipse(c.Filled ? Ink(c.Ink).Brush : Theme("Bg"), Ink(c.Ink), new Point(c.X, c.Y), c.Radius, c.Radius);
                    break;
                case DrawLabel t:
                    var strong = t.Style is LabelStyle.Terminal or LabelStyle.Warning;
                    var text = new FormattedText(t.Text, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight,
                        new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, strong ? FontWeights.SemiBold : FontWeights.Normal, FontStretches.Normal),
                        t.Style is LabelStyle.Caption or LabelStyle.Warning ? 12 : 13,
                        Theme(t.Style switch { LabelStyle.Caption => "Muted", LabelStyle.Warning => "Orange", _ => "Text" }), dpi);
                    drawingContext.DrawText(text, new Point(t.AlignRight ? t.X - text.Width : t.X, t.Y - (text.Height / 2)));
                    break;
            }
        }
        drawingContext.Pop();
    }

    private Pen Ink(InkStyle ink) => new(Theme(ink switch { InkStyle.Power => "Orange", InkStyle.Wire => "Accent", _ => "Dim" }), ink == InkStyle.Power ? 2.4 : 1.5)
    {
        DashStyle = ink == InkStyle.Shield ? DashStyles.Dash : DashStyles.Solid,
    };

    private Brush Theme(string key) => (Brush)FindResource(key);
}
