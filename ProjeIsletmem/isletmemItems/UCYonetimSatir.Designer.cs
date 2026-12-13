namespace ProjeIsletmem.isletmemItems
{
    partial class UCYonetimSatir
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Bileşen Tasarımcısı üretimi kod

        private void InitializeComponent()
        {
            this.PnlBilgi = new System.Windows.Forms.Panel();
            this.PnlAlt = new System.Windows.Forms.Panel();
            this.LblAltBilgi = new System.Windows.Forms.Label();
            this.PnlOrta = new System.Windows.Forms.Panel();
            this.LblDetay = new System.Windows.Forms.Label();
            this.PnlUst = new System.Windows.Forms.Panel();
            this.LblBaslik = new System.Windows.Forms.Label();
            this.PnlAksiyon = new System.Windows.Forms.Panel();
            this.BtnSil = new IsletmemButton();
            this.BtnDuzenle = new IsletmemButton();
            this.PnlCizgi = new System.Windows.Forms.Panel();
            this.PnlBilgi.SuspendLayout();
            this.PnlAlt.SuspendLayout();
            this.PnlOrta.SuspendLayout();
            this.PnlUst.SuspendLayout();
            this.PnlAksiyon.SuspendLayout();
            this.SuspendLayout();
            // 
            // PnlBilgi
            // 
            this.PnlBilgi.Controls.Add(this.PnlAlt);
            this.PnlBilgi.Controls.Add(this.PnlOrta);
            this.PnlBilgi.Controls.Add(this.PnlUst);
            this.PnlBilgi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PnlBilgi.Location = new System.Drawing.Point(0, 0);
            this.PnlBilgi.Name = "PnlBilgi";
            this.PnlBilgi.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.PnlBilgi.Size = new System.Drawing.Size(776, 79);
            this.PnlBilgi.TabIndex = 0;
            // 
            // PnlAlt
            // 
            this.PnlAlt.Controls.Add(this.LblAltBilgi);
            this.PnlAlt.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlAlt.Location = new System.Drawing.Point(0, 50);
            this.PnlAlt.Name = "PnlAlt";
            this.PnlAlt.Padding = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.PnlAlt.Size = new System.Drawing.Size(776, 22);
            this.PnlAlt.TabIndex = 2;
            // 
            // LblAltBilgi
            // 
            this.LblAltBilgi.AutoEllipsis = true;
            this.LblAltBilgi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblAltBilgi.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblAltBilgi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.LblAltBilgi.Location = new System.Drawing.Point(5, 5);
            this.LblAltBilgi.Margin = new System.Windows.Forms.Padding(0);
            this.LblAltBilgi.Name = "LblAltBilgi";
            this.LblAltBilgi.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.LblAltBilgi.Size = new System.Drawing.Size(771, 17);
            this.LblAltBilgi.TabIndex = 2;
            this.LblAltBilgi.Text = "Domates, Fesleğen, Zeytinyağı";
            // 
            // PnlOrta
            // 
            this.PnlOrta.Controls.Add(this.LblDetay);
            this.PnlOrta.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlOrta.Location = new System.Drawing.Point(0, 28);
            this.PnlOrta.Name = "PnlOrta";
            this.PnlOrta.Padding = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.PnlOrta.Size = new System.Drawing.Size(776, 22);
            this.PnlOrta.TabIndex = 1;
            // 
            // LblDetay
            // 
            this.LblDetay.AutoEllipsis = true;
            this.LblDetay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblDetay.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblDetay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.LblDetay.Location = new System.Drawing.Point(5, 5);
            this.LblDetay.Margin = new System.Windows.Forms.Padding(0);
            this.LblDetay.Name = "LblDetay";
            this.LblDetay.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.LblDetay.Size = new System.Drawing.Size(771, 17);
            this.LblDetay.TabIndex = 1;
            this.LblDetay.Text = "Başlangıçlar - MG01 - ₺420,00";
            // 
            // PnlUst
            // 
            this.PnlUst.Controls.Add(this.LblBaslik);
            this.PnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlUst.Location = new System.Drawing.Point(0, 6);
            this.PnlUst.Name = "PnlUst";
            this.PnlUst.Padding = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.PnlUst.Size = new System.Drawing.Size(776, 22);
            this.PnlUst.TabIndex = 0;
            // 
            // LblBaslik
            // 
            this.LblBaslik.AutoEllipsis = true;
            this.LblBaslik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblBaslik.Font = new System.Drawing.Font("Segoe UI Variable Display", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.LblBaslik.Location = new System.Drawing.Point(5, 5);
            this.LblBaslik.Margin = new System.Windows.Forms.Padding(0);
            this.LblBaslik.Name = "LblBaslik";
            this.LblBaslik.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.LblBaslik.Size = new System.Drawing.Size(771, 17);
            this.LblBaslik.TabIndex = 0;
            this.LblBaslik.Text = "Burrata";
            // 
            // PnlAksiyon
            // 
            this.PnlAksiyon.Controls.Add(this.BtnSil);
            this.PnlAksiyon.Controls.Add(this.BtnDuzenle);
            this.PnlAksiyon.Dock = System.Windows.Forms.DockStyle.Right;
            this.PnlAksiyon.Location = new System.Drawing.Point(776, 0);
            this.PnlAksiyon.Name = "PnlAksiyon";
            this.PnlAksiyon.Size = new System.Drawing.Size(140, 79);
            this.PnlAksiyon.TabIndex = 1;
            // 
            // BtnSil
            // 
            this.BtnSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.BtnSil.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(230)))), ((int)(((byte)(224)))));
            this.BtnSil.BorderRadius = 5;
            this.BtnSil.BorderSize = 2;
            this.BtnSil.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnSil.FlatAppearance.BorderSize = 0;
            this.BtnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnSil.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnSil.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnSil.IconChar = FontAwesome.Sharp.IconChar.None;
            this.BtnSil.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnSil.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BtnSil.IconSize = 20;
            this.BtnSil.Location = new System.Drawing.Point(80, 22);
            this.BtnSil.Margin = new System.Windows.Forms.Padding(0);
            this.BtnSil.Name = "BtnSil";
            this.BtnSil.Size = new System.Drawing.Size(55, 34);
            this.BtnSil.TabIndex = 1;
            this.BtnSil.Text = "Sil";
            this.BtnSil.UseVisualStyleBackColor = false;
            // 
            // BtnDuzenle
            // 
            this.BtnDuzenle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.BtnDuzenle.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(230)))), ((int)(((byte)(224)))));
            this.BtnDuzenle.BorderRadius = 5;
            this.BtnDuzenle.BorderSize = 2;
            this.BtnDuzenle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnDuzenle.FlatAppearance.BorderSize = 0;
            this.BtnDuzenle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnDuzenle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnDuzenle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnDuzenle.IconChar = FontAwesome.Sharp.IconChar.None;
            this.BtnDuzenle.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnDuzenle.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BtnDuzenle.IconSize = 20;
            this.BtnDuzenle.Location = new System.Drawing.Point(5, 22);
            this.BtnDuzenle.Margin = new System.Windows.Forms.Padding(0);
            this.BtnDuzenle.Name = "BtnDuzenle";
            this.BtnDuzenle.Size = new System.Drawing.Size(70, 34);
            this.BtnDuzenle.TabIndex = 0;
            this.BtnDuzenle.Text = "Düzenle";
            this.BtnDuzenle.UseVisualStyleBackColor = false;
            // 
            // PnlCizgi
            // 
            this.PnlCizgi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(230)))), ((int)(((byte)(224)))));
            this.PnlCizgi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.PnlCizgi.Location = new System.Drawing.Point(0, 79);
            this.PnlCizgi.Name = "PnlCizgi";
            this.PnlCizgi.Size = new System.Drawing.Size(916, 1);
            this.PnlCizgi.TabIndex = 2;
            // 
            // UCYonetimSatir
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.Controls.Add(this.PnlBilgi);
            this.Controls.Add(this.PnlAksiyon);
            this.Controls.Add(this.PnlCizgi);
            this.Name = "UCYonetimSatir";
            this.Size = new System.Drawing.Size(916, 80);
            this.PnlBilgi.ResumeLayout(false);
            this.PnlAlt.ResumeLayout(false);
            this.PnlOrta.ResumeLayout(false);
            this.PnlUst.ResumeLayout(false);
            this.PnlAksiyon.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel PnlBilgi;
        private System.Windows.Forms.Panel PnlAlt;
        private System.Windows.Forms.Label LblAltBilgi;
        private System.Windows.Forms.Panel PnlOrta;
        private System.Windows.Forms.Label LblDetay;
        private System.Windows.Forms.Panel PnlUst;
        private System.Windows.Forms.Label LblBaslik;
        private System.Windows.Forms.Panel PnlAksiyon;
        private IsletmemButton BtnSil;
        private IsletmemButton BtnDuzenle;
        private System.Windows.Forms.Panel PnlCizgi;
    }
}
