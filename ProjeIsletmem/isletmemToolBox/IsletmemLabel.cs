using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

public class IsletmemLabel : Label
{
    private int borderRadius = 0;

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
            this.Invalidate();
        }
    }

    public IsletmemLabel()
    {
        this.BackColor = Color.FromArgb(47, 62, 51);
        this.ForeColor = Color.FromArgb(245, 239, 230);
        this.Padding = new Padding(8, 4, 8, 4);
        this.TextAlign = ContentAlignment.MiddleCenter;
        this.DoubleBuffered = true;
        this.ResizeRedraw = true;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (this.Width <= 0 || this.Height <= 0) return;

        IsletmemDrawHelper.MaskRoundedCorners(e.Graphics, this, borderRadius);
    }
}
