using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class IsletmemPanel : Panel
{
    private int borderRadius = 0;
    private int borderSize = 3;
    private Color borderColor = Color.FromArgb(235, 230, 224);

    [Category("Isletmem Görünüm")]
    [DefaultValue(0)]
    public int BorderRadius
    {
        get => borderRadius;
        set
        {
            int clamped = Math.Max(0, value);
            if (borderRadius == clamped) return;
            borderRadius = clamped;
            UpdateRegion();
            this.Invalidate();
        }
    }

    [Category("Isletmem Görünüm")]
    [DefaultValue(3)]
    public int BorderSize
    {
        get => borderSize;
        set
        {
            int clamped = Math.Max(0, value);
            if (borderSize == clamped) return;
            borderSize = clamped;
            this.Invalidate();
        }
    }

    [Category("Isletmem Görünüm")]
    public Color BorderColor
    {
        get => borderColor;
        set
        {
            if (borderColor == value) return;
            borderColor = value;
            this.Invalidate();
        }
    }

    public IsletmemPanel()
    {
        this.BackColor = Color.FromArgb(250, 247, 243);
        this.ForeColor = Color.FromArgb(33, 48, 35);
        this.DoubleBuffered = true;
        this.ResizeRedraw = true;
    }

    private void UpdateRegion()
    {
        if (this.Width <= 0 || this.Height <= 0) return;

        Region oldRegion = this.Region;
        if (borderRadius > 2)
        {
            RectangleF rectSurface = new RectangleF(0, 0, this.Width, this.Height);
            using (GraphicsPath path = IsletmemDrawHelper.CreateRoundedPath(rectSurface, borderRadius))
            {
                this.Region = new Region(path);
            }
        }
        else
        {
            this.Region = null;
        }
        oldRegion?.Dispose();
    }

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        UpdateRegion();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (this.Width <= 0 || this.Height <= 0) return;

        IsletmemDrawHelper.MaskRoundedCorners(e.Graphics, this, borderRadius);
        IsletmemDrawHelper.DrawRoundedBorder(e.Graphics, this, borderRadius, borderSize, borderColor);
    }
}
