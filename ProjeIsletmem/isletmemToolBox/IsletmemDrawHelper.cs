using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

internal static class IsletmemDrawHelper
{
    public static GraphicsPath CreateRoundedPath(RectangleF rect, float radius)
    {
        GraphicsPath path = new GraphicsPath();
        if (rect.Width <= 0 || rect.Height <= 0)
            return path;

        float maxRadius = Math.Min(rect.Width, rect.Height) / 2F;
        float r = Math.Min(radius, maxRadius);
        float curveSize = r * 2F;

        if (curveSize <= 0.1F)
        {
            path.AddRectangle(rect);
            return path;
        }

        path.StartFigure();
        path.AddArc(rect.X, rect.Y, curveSize, curveSize, 180, 90);
        path.AddArc(rect.Right - curveSize, rect.Y, curveSize, curveSize, 270, 90);
        path.AddArc(rect.Right - curveSize, rect.Bottom - curveSize, curveSize, curveSize, 0, 90);
        path.AddArc(rect.X, rect.Bottom - curveSize, curveSize, curveSize, 90, 90);
        path.CloseFigure();
        return path;
    }

    public static Color GetParentBackColor(Control control)
    {
        Control parent = control?.Parent;
        while (parent != null && parent.BackColor == Color.Transparent)
            parent = parent.Parent;
        return parent?.BackColor ?? SystemColors.Control;
    }

    public static void MaskRoundedCorners(Graphics graphics, Control control, int borderRadius)
    {
        if (borderRadius <= 2 || control.Width <= 0 || control.Height <= 0)
            return;

        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

        RectangleF rectSurface = new RectangleF(0.5F, 0.5F, control.Width - 1F, control.Height - 1F);
        RectangleF rectOuter = new RectangleF(-1F, -1F, control.Width + 2F, control.Height + 2F);

        using (GraphicsPath pathSurface = CreateRoundedPath(rectSurface, borderRadius))
        using (GraphicsPath pathMask = new GraphicsPath(FillMode.Alternate))
        using (SolidBrush brushParent = new SolidBrush(GetParentBackColor(control)))
        {
            pathMask.AddRectangle(rectOuter);
            pathMask.AddPath(pathSurface, false);
            graphics.FillPath(brushParent, pathMask);
        }
    }

    public static void DrawRoundedBorder(Graphics graphics, Control control, int borderRadius, int borderSize, Color borderColor)
    {
        if (borderSize < 1 || control.Width <= 0 || control.Height <= 0)
            return;

        if (borderRadius > 2)
        {
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            float maxRadius = Math.Min(control.Width - 1F, control.Height - 1F) / 2F;
            float radius = Math.Min(borderRadius, maxRadius);
            float inset = (borderSize / 2F) + 0.5F;
            RectangleF rectBorder = new RectangleF(inset, inset, control.Width - (inset * 2F), control.Height - (inset * 2F));

            if (rectBorder.Width <= 0 || rectBorder.Height <= 0)
                return;

            float innerRadius = Math.Max(0.5F, radius - (borderSize / 2F));
            using (GraphicsPath pathBorder = CreateRoundedPath(rectBorder, innerRadius))
            using (Pen penBorder = new Pen(borderColor, borderSize))
            {
                graphics.DrawPath(penBorder, pathBorder);
            }
        }
        else
        {
            graphics.SmoothingMode = SmoothingMode.None;
            float half = borderSize / 2F;
            using (Pen penBorder = new Pen(borderColor, borderSize))
            {
                graphics.DrawRectangle(penBorder, half, half, control.Width - borderSize, control.Height - borderSize);
            }
        }
    }
}
