using FontAwesome.Sharp;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

public class IsletmemButton : IconButton
{
    private int borderRadius = 0;
    private int borderSize = 0;
    private Color borderColor = Color.FromArgb(47, 62, 51);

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

    [Category("Isletmem Görünüm")]
    [DefaultValue(0)]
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

    public IsletmemButton()
    {
        this.FlatStyle = FlatStyle.Flat;
        this.FlatAppearance.BorderSize = 0;
        this.UseVisualStyleBackColor = false;
        this.BackColor = Color.FromArgb(47, 62, 51);
        this.IconColor = Color.FromArgb(245, 239, 230);
        this.ForeColor = Color.FromArgb(245, 239, 230);
        this.DoubleBuffered = true;
        this.ResizeRedraw = true;
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        if (this.FlatAppearance.BorderSize != 0)
            this.FlatAppearance.BorderSize = 0;
    }

    protected override void OnPaint(PaintEventArgs pevent)
    {
        if (this.FlatAppearance.BorderSize != 0)
            this.FlatAppearance.BorderSize = 0;

        base.OnPaint(pevent);
        if (this.Width <= 0 || this.Height <= 0) return;

        IsletmemDrawHelper.MaskRoundedCorners(pevent.Graphics, this, borderRadius);
        IsletmemDrawHelper.DrawRoundedBorder(pevent.Graphics, this, borderRadius, borderSize, borderColor);
    }
}
