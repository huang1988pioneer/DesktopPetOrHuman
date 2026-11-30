using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace DesktopPetOrHuman;

// The portrait is printed over a light grid with a circular field and registration marks.
public sealed class PortraitBackdrop : Control
{
    private static readonly IBrush Ground = Brush.Parse("#E4EADA");
    private static readonly IBrush Field = Brush.Parse("#F6F3D9");
    private static readonly IBrush Shadow = Brush.Parse("#CCD7BC");
    private static readonly Pen GridLine = new(Brush.Parse("#2B96A58E"), 1);
    private static readonly Pen Mark = new(Brush.Parse("#92A18A"), 1.3);

    public override void Render(DrawingContext context)
    {
        var width = Bounds.Width;
        var height = Bounds.Height;
        var center = new Point(width / 2, height * .56);
        var radius = Math.Min(width * .39, height * .40);
        context.FillRectangle(Ground, new Rect(Bounds.Size));
        context.DrawEllipse(Field, null, center, radius, radius);
        for (var x = width / 2 % 16; x < width; x += 16)
            context.DrawLine(GridLine, new Point(x, 0), new Point(x, height));
        for (var y = height / 2 % 16; y < height; y += 16)
            context.DrawLine(GridLine, new Point(0, y), new Point(width, y));
        context.DrawEllipse(Shadow, null, new Point(center.X, height - 9), radius * .48, 3);
        DrawCross(context, width - 17, 17);
        DrawCross(context, 17, height - 17);
    }

    private static void DrawCross(DrawingContext context, double x, double y)
    {
        context.DrawLine(Mark, new Point(x - 4, y), new Point(x + 4, y));
        context.DrawLine(Mark, new Point(x, y - 4), new Point(x, y + 4));
    }
}
