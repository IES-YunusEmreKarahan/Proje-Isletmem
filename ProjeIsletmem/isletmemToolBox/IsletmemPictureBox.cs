using System;
using System.ComponentModel;
using System.Windows.Forms;

public class IsletmemPictureBox : FontAwesome.Sharp.IconPictureBox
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

    public IsletmemPictureBox()
    {
        this.SizeMode = PictureBoxSizeMode.Zoom;
        this.DoubleBuffered = true;
        this.ResizeRedraw = true;
    }

    protected override void OnPaint(PaintEventArgs pe)
    {
        base.OnPaint(pe);
        if (this.Width <= 0 || this.Height <= 0) return;

        IsletmemDrawHelper.MaskRoundedCorners(pe.Graphics, this, borderRadius);
    }
}
