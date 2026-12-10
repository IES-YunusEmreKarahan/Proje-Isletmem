using ProjeIsletmem.Sayfalar;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjeIsletmem
{
    public partial class FormMain : Form
    {
        private FontAwesome.Sharp.IconButton seciliButton = null;
        private UCServis SayfaServis = new UCServis();
        private UCHesaplar SayfaHesaplar = new UCHesaplar();
        private UCMutfak SayfaMutfak = new UCMutfak();
        private UCYonetim SayfaYonetim = new UCYonetim();
        private UCRaporlar SayfaRaporlar = new UCRaporlar();

        // Windows API tanımlamaları
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;
        private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
        private const int DWMWCP_ROUND = 2;      // Standart Windows 11 yuvarlaklığı

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        public FormMain()
        {
            InitializeComponent();

            int preference = DWMWCP_ROUND;
            DwmSetWindowAttribute(this.Handle, DWMWA_WINDOW_CORNER_PREFERENCE, ref preference, sizeof(int));

            SeciliButton(BtnServis);
            SayfaGetir(SayfaServis);
        }

        private void SayfaGetir(UserControl sayfa)
        {
            if (PnlIcerik.Controls.Count == 1 && PnlIcerik.Controls[0] == sayfa)
                return;

            PnlIcerik.SuspendLayout();
            PnlIcerik.Controls.Clear();
            sayfa.Dock = DockStyle.Fill;
            PnlIcerik.Controls.Add(sayfa);
            PnlIcerik.ResumeLayout(true);
        }

        private void SeciliButton(FontAwesome.Sharp.IconButton tiklananButon)
        {
            if (seciliButton != null)
            {
                seciliButton.BackColor = Color.FromArgb(47, 62, 51);
                seciliButton.IconColor = Color.FromArgb(245, 239, 230);
                seciliButton.ForeColor = Color.FromArgb(245, 239, 230);
            }

            seciliButton = tiklananButon;
            seciliButton.BackColor = Color.FromArgb(245, 239, 230);
            seciliButton.IconColor = Color.FromArgb(47, 62, 51);
            seciliButton.ForeColor = Color.FromArgb(47, 62, 51);
        }

        private void PnlUstBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtnMaximize_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
            {
                this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
                this.WindowState = FormWindowState.Maximized;
            }
            else
            {
                this.WindowState = FormWindowState.Normal;
            }
        }

        private void BtnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void BtnServis_Click(object sender, EventArgs e)
        {
            SeciliButton(BtnServis);
            SayfaServis.VerileriYenile();
            SayfaGetir(SayfaServis);
        }

        private void BtnHesaplar_Click(object sender, EventArgs e)
        {
            SeciliButton(BtnHesaplar);
            SayfaHesaplar.VerileriYenile();
            SayfaGetir(SayfaHesaplar);
        }

        private void BtnMutfak_Click(object sender, EventArgs e)
        {
            SeciliButton(BtnMutfak);
            SayfaMutfak.VerileriYenile();
            SayfaGetir(SayfaMutfak);
        }

        private void BtnYonetim_Click(object sender, EventArgs e)
        {
            SeciliButton(BtnYonetim);
            SayfaYonetim.VerileriYenile();
            SayfaGetir(SayfaYonetim);
        }

        private void BtnRaporlar_Click(object sender, EventArgs e)
        {
            SeciliButton(BtnRaporlar);
            SayfaRaporlar.VerileriYenile();
            SayfaGetir(SayfaRaporlar);
        }
    }
}
