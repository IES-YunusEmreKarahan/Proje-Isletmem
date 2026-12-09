using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public class IsletmemComboBox : ComboBox
{
    private const int WM_PAINT = 0x000F;
    private const int CB_SETITEMHEIGHT = 0x0153;

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

    private int borderRadius = 7;
    private int borderSize = 2;
    private int kutuYuksekligi = 34;
    private Color borderColor = Color.FromArgb(235, 230, 224);
    private bool butonModu = true;

    [Category("Isletmem Görünüm")]
    [DefaultValue(7)]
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
    [DefaultValue(2)]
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
    [DefaultValue(34)]
    [Description("ComboBox kutusunun piksel cinsinden yüksekliği.")]
    public int KutuYuksekligi
    {
        get => kutuYuksekligi;
        set
        {
            int clamped = Math.Max(20, value);
            if (kutuYuksekligi == clamped) return;
            kutuYuksekligi = clamped;
            ApplyHeight();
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

    [Category("Isletmem Görünüm")]
    [DefaultValue(true)]
    [Description("True ise buton gibi tıklanıp seçim yapılır; False ise yazı yazılabilir.")]
    public bool ButonModu
    {
        get => butonModu;
        set
        {
            butonModu = value;
            ApplyMode();
        }
    }

    public IsletmemComboBox()
    {
        this.FlatStyle = FlatStyle.Flat;
        this.DrawMode = DrawMode.OwnerDrawFixed;
        this.ItemHeight = 26;
        this.BackColor = Color.FromArgb(250, 247, 243);
        this.ForeColor = Color.FromArgb(33, 48, 35);
        this.Font = new Font("Segoe UI", 9.5F);
        ApplyMode();
    }

    private void ApplyMode()
    {
        this.DropDownStyle = butonModu ? ComboBoxStyle.DropDownList : ComboBoxStyle.DropDown;
        this.Cursor = butonModu ? Cursors.Hand : Cursors.IBeam;
        ApplyHeight();
        this.Invalidate();
    }

    private void ApplyHeight()
    {
        if (this.IsHandleCreated)
        {
            int icYukseklik = Math.Max(14, kutuYuksekligi - 6);
            SendMessage(this.Handle, CB_SETITEMHEIGHT, (IntPtr)(-1), (IntPtr)icYukseklik);
            this.Refresh();
        }
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        ApplyHeight();
    }

    protected override void OnDrawItem(DrawItemEventArgs e)
    {
        if (e.Index < 0) return;

        bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
        Color bg = isSelected ? Color.FromArgb(47, 62, 51) : this.BackColor;
        Color fg = isSelected ? Color.FromArgb(245, 239, 230) : this.ForeColor;

        using (SolidBrush brush = new SolidBrush(bg))
        {
            e.Graphics.FillRectangle(brush, e.Bounds);
        }

        string text = this.GetItemText(this.Items[e.Index]);
        Rectangle textRect = new Rectangle(e.Bounds.X + 6, e.Bounds.Y, Math.Max(0, e.Bounds.Width - 10), e.Bounds.Height);
        TextRenderer.DrawText(
            e.Graphics,
            text,
            this.Font,
            textRect,
            fg,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis
        );
    }

    private void DrawArrow(Graphics g)
    {
        int arrowW = 8;
        int arrowH = 4;
        int x = this.Width - 16;
        int y = (this.Height - arrowH) / 2;

        g.SmoothingMode = SmoothingMode.AntiAlias;
        using (Pen pen = new Pen(this.ForeColor, 1.8F))
        {
            pen.StartCap = LineCap.Round;
            pen.EndCap = LineCap.Round;
            pen.LineJoin = LineJoin.Round;
            g.DrawLines(pen, new[]
            {
                new PointF(x, y),
                new PointF(x + (arrowW / 2F), y + arrowH),
                new PointF(x + arrowW, y)
            });
        }
    }

    protected override void WndProc(ref Message m)
    {
        base.WndProc(ref m);

        if (m.Msg != WM_PAINT || this.Width <= 0 || this.Height <= 0)
            return;

        using (Graphics g = Graphics.FromHwnd(this.Handle))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            if (butonModu)
            {
                g.Clear(IsletmemDrawHelper.GetParentBackColor(this));

                RectangleF rectSurface = new RectangleF(0.5F, 0.5F, this.Width - 1F, this.Height - 1F);
                using (GraphicsPath path = IsletmemDrawHelper.CreateRoundedPath(rectSurface, borderRadius))
                using (SolidBrush bgBrush = new SolidBrush(this.BackColor))
                {
                    g.FillPath(bgBrush, path);
                }

                Rectangle textRect = new Rectangle(8, 0, Math.Max(0, this.Width - 28), this.Height);
                TextRenderer.DrawText(
                    g,
                    this.Text,
                    this.Font,
                    textRect,
                    this.ForeColor,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis
                );

                DrawArrow(g);
                IsletmemDrawHelper.DrawRoundedBorder(g, this, borderRadius, borderSize, borderColor);
            }
            else
            {
                int arrowAreaWidth = SystemInformation.VerticalScrollBarWidth + 4;
                using (SolidBrush bgBrush = new SolidBrush(this.BackColor))
                {
                    g.FillRectangle(bgBrush, this.Width - arrowAreaWidth, 0, arrowAreaWidth, this.Height);
                    g.FillRectangle(bgBrush, 0, 0, this.Width, 3);
                    g.FillRectangle(bgBrush, 0, this.Height - 3, this.Width, 3);
                    g.FillRectangle(bgBrush, 0, 0, 3, this.Height);
                }

                DrawArrow(g);
                IsletmemDrawHelper.MaskRoundedCorners(g, this, borderRadius);
                IsletmemDrawHelper.DrawRoundedBorder(g, this, borderRadius, borderSize, borderColor);
            }
        }
    }
}
