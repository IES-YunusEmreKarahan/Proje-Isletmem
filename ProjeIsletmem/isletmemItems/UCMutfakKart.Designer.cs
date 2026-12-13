namespace ProjeIsletmem.isletmemItems
{
    partial class UCMutfakKart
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
            this.PnlKartDis = new System.Windows.Forms.Panel();
            this.PnlKart = new IsletmemPanel();
            this.PnlIcerik = new System.Windows.Forms.Panel();
            this.PnlButon = new System.Windows.Forms.Panel();
            this.BtnDurum = new IsletmemButton();
            this.PnlKalemler = new System.Windows.Forms.Panel();
            this.LblKalemler = new System.Windows.Forms.Label();
            this.PnlUst = new System.Windows.Forms.Panel();
            this.LblIstasyon = new IsletmemLabel();
            this.LblSure = new System.Windows.Forms.Label();
            this.LblMasa = new System.Windows.Forms.Label();
            this.PnlKartDis.SuspendLayout();
            this.PnlKart.SuspendLayout();
            this.PnlIcerik.SuspendLayout();
            this.PnlButon.SuspendLayout();
            this.PnlKalemler.SuspendLayout();
            this.PnlUst.SuspendLayout();
            this.SuspendLayout();
            // 
            // PnlKartDis
            // 
            this.PnlKartDis.AutoSize = true;
            this.PnlKartDis.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.PnlKartDis.Controls.Add(this.PnlKart);
            this.PnlKartDis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PnlKartDis.Location = new System.Drawing.Point(0, 0);
            this.PnlKartDis.Name = "PnlKartDis";
            this.PnlKartDis.Padding = new System.Windows.Forms.Padding(5);
            this.PnlKartDis.Size = new System.Drawing.Size(24, 134);
            this.PnlKartDis.TabIndex = 0;
            // 
            // PnlKart
            // 
            this.PnlKart.AutoSize = true;
            this.PnlKart.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.PnlKart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.PnlKart.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(230)))), ((int)(((byte)(224)))));
            this.PnlKart.BorderRadius = 10;
            this.PnlKart.Controls.Add(this.PnlIcerik);
            this.PnlKart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PnlKart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.PnlKart.Location = new System.Drawing.Point(5, 5);
            this.PnlKart.Margin = new System.Windows.Forms.Padding(12, 10, 0, 0);
            this.PnlKart.Name = "PnlKart";
            this.PnlKart.Padding = new System.Windows.Forms.Padding(7);
            this.PnlKart.Size = new System.Drawing.Size(14, 124);
            this.PnlKart.TabIndex = 8;
            // 
            // PnlIcerik
            // 
            this.PnlIcerik.AutoSize = true;
            this.PnlIcerik.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.PnlIcerik.Controls.Add(this.PnlButon);
            this.PnlIcerik.Controls.Add(this.PnlKalemler);
            this.PnlIcerik.Controls.Add(this.PnlUst);
            this.PnlIcerik.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlIcerik.Location = new System.Drawing.Point(7, 7);
            this.PnlIcerik.Margin = new System.Windows.Forms.Padding(0);
            this.PnlIcerik.Name = "PnlIcerik";
            this.PnlIcerik.Padding = new System.Windows.Forms.Padding(2, 0, 10, 2);
            this.PnlIcerik.Size = new System.Drawing.Size(0, 110);
            this.PnlIcerik.TabIndex = 12;
            // 
            // PnlButon
            // 
            this.PnlButon.AutoSize = true;
            this.PnlButon.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.PnlButon.Controls.Add(this.BtnDurum);
            this.PnlButon.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlButon.Location = new System.Drawing.Point(2, 73);
            this.PnlButon.Margin = new System.Windows.Forms.Padding(0);
            this.PnlButon.Name = "PnlButon";
            this.PnlButon.Padding = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.PnlButon.Size = new System.Drawing.Size(0, 35);
            this.PnlButon.TabIndex = 17;
            // 
            // BtnDurum
            // 
            this.BtnDurum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.BtnDurum.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(230)))), ((int)(((byte)(224)))));
            this.BtnDurum.BorderRadius = 5;
            this.BtnDurum.BorderSize = 2;
            this.BtnDurum.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtnDurum.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnDurum.FlatAppearance.BorderSize = 0;
            this.BtnDurum.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnDurum.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnDurum.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnDurum.IconChar = FontAwesome.Sharp.IconChar.None;
            this.BtnDurum.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnDurum.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BtnDurum.IconSize = 20;
            this.BtnDurum.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.BtnDurum.Location = new System.Drawing.Point(5, 5);
            this.BtnDurum.Margin = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.BtnDurum.Name = "BtnDurum";
            this.BtnDurum.Size = new System.Drawing.Size(0, 30);
            this.BtnDurum.TabIndex = 14;
            this.BtnDurum.Text = "Hazırlamaya Başla";
            this.BtnDurum.UseVisualStyleBackColor = false;
            // 
            // PnlKalemler
            // 
            this.PnlKalemler.AutoSize = true;
            this.PnlKalemler.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.PnlKalemler.Controls.Add(this.LblKalemler);
            this.PnlKalemler.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlKalemler.Location = new System.Drawing.Point(2, 39);
            this.PnlKalemler.Margin = new System.Windows.Forms.Padding(0);
            this.PnlKalemler.Name = "PnlKalemler";
            this.PnlKalemler.Padding = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.PnlKalemler.Size = new System.Drawing.Size(0, 34);
            this.PnlKalemler.TabIndex = 16;
            // 
            // LblKalemler
            // 
            this.LblKalemler.AutoSize = true;
            this.LblKalemler.Dock = System.Windows.Forms.DockStyle.Top;
            this.LblKalemler.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblKalemler.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.LblKalemler.Location = new System.Drawing.Point(5, 5);
            this.LblKalemler.Margin = new System.Windows.Forms.Padding(0);
            this.LblKalemler.Name = "LblKalemler";
            this.LblKalemler.Padding = new System.Windows.Forms.Padding(5, 0, 0, 5);
            this.LblKalemler.Size = new System.Drawing.Size(79, 29);
            this.LblKalemler.TabIndex = 12;
            this.LblKalemler.Text = "1 x Cappuccino\r\n2 x Dana Bonfile\r\n";
            // 
            // PnlUst
            // 
            this.PnlUst.AutoSize = true;
            this.PnlUst.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.PnlUst.Controls.Add(this.LblIstasyon);
            this.PnlUst.Controls.Add(this.LblSure);
            this.PnlUst.Controls.Add(this.LblMasa);
            this.PnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlUst.Location = new System.Drawing.Point(2, 0);
            this.PnlUst.Margin = new System.Windows.Forms.Padding(0);
            this.PnlUst.Name = "PnlUst";
            this.PnlUst.Padding = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.PnlUst.Size = new System.Drawing.Size(0, 39);
            this.PnlUst.TabIndex = 15;
            // 
            // LblIstasyon
            // 
            this.LblIstasyon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.LblIstasyon.AutoSize = true;
            this.LblIstasyon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(230)))), ((int)(((byte)(224)))));
            this.LblIstasyon.BorderRadius = 5;
            this.LblIstasyon.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblIstasyon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.LblIstasyon.Location = new System.Drawing.Point(-39, 5);
            this.LblIstasyon.Name = "LblIstasyon";
            this.LblIstasyon.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.LblIstasyon.Size = new System.Drawing.Size(36, 20);
            this.LblIstasyon.TabIndex = 13;
            this.LblIstasyon.Text = "Bar";
            this.LblIstasyon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LblSure
            // 
            this.LblSure.AutoSize = true;
            this.LblSure.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.LblSure.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblSure.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.LblSure.Location = new System.Drawing.Point(5, 34);
            this.LblSure.Margin = new System.Windows.Forms.Padding(0);
            this.LblSure.Name = "LblSure";
            this.LblSure.Padding = new System.Windows.Forms.Padding(2, 0, 0, 5);
            this.LblSure.Size = new System.Drawing.Size(68, 17);
            this.LblSure.TabIndex = 12;
            this.LblSure.Text = "6dk - Bekliyor";
            // 
            // LblMasa
            // 
            this.LblMasa.AutoSize = true;
            this.LblMasa.Dock = System.Windows.Forms.DockStyle.Top;
            this.LblMasa.Font = new System.Drawing.Font("Segoe UI Variable Display", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblMasa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.LblMasa.Location = new System.Drawing.Point(5, 5);
            this.LblMasa.Margin = new System.Windows.Forms.Padding(8);
            this.LblMasa.Name = "LblMasa";
            this.LblMasa.Size = new System.Drawing.Size(57, 17);
            this.LblMasa.TabIndex = 10;
            this.LblMasa.Text = "Masa 02";
            // 
            // UCMutfakKart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.Controls.Add(this.PnlKartDis);
            this.Name = "UCMutfakKart";
            this.Size = new System.Drawing.Size(24, 134);
            this.PnlKartDis.ResumeLayout(false);
            this.PnlKartDis.PerformLayout();
            this.PnlKart.ResumeLayout(false);
            this.PnlKart.PerformLayout();
            this.PnlIcerik.ResumeLayout(false);
            this.PnlIcerik.PerformLayout();
            this.PnlButon.ResumeLayout(false);
            this.PnlKalemler.ResumeLayout(false);
            this.PnlKalemler.PerformLayout();
            this.PnlUst.ResumeLayout(false);
            this.PnlUst.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel PnlKartDis;
        private IsletmemPanel PnlKart;
        private System.Windows.Forms.Panel PnlIcerik;
        private System.Windows.Forms.Panel PnlButon;
        private IsletmemButton BtnDurum;
        private System.Windows.Forms.Panel PnlKalemler;
        private System.Windows.Forms.Label LblKalemler;
        private System.Windows.Forms.Panel PnlUst;
        private IsletmemLabel LblIstasyon;
        private System.Windows.Forms.Label LblSure;
        private System.Windows.Forms.Label LblMasa;
    }
}
