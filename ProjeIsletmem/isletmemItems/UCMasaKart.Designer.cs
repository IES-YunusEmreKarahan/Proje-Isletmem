namespace ProjeIsletmem.isletmemItems
{
    partial class UCMasaKart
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
            this.PnlOrnekMasaKart = new IsletmemPanel();
            this.PnlOrnekMasaAlt = new System.Windows.Forms.Panel();
            this.PnlOrnekMasaDurum = new System.Windows.Forms.Panel();
            this.LblMasaDurum = new System.Windows.Forms.Label();
            this.PnlOrnekMasaDurumBaslik = new System.Windows.Forms.Panel();
            this.LblOrnekMasaDurumBaslik = new System.Windows.Forms.Label();
            this.PnlOrnekMasaOrta = new System.Windows.Forms.Panel();
            this.PnlOrnekMasaKisi = new System.Windows.Forms.Panel();
            this.LblMasaKapasite = new System.Windows.Forms.Label();
            this.PnlOrnekMasaAd = new System.Windows.Forms.Panel();
            this.LblMasaAd = new System.Windows.Forms.Label();
            this.PnlOrnekMasaUst = new System.Windows.Forms.Panel();
            this.PicOrnekMasaIkon = new FontAwesome.Sharp.IconPictureBox();
            this.PnlOrnekMasaKart.SuspendLayout();
            this.PnlOrnekMasaAlt.SuspendLayout();
            this.PnlOrnekMasaDurum.SuspendLayout();
            this.PnlOrnekMasaDurumBaslik.SuspendLayout();
            this.PnlOrnekMasaOrta.SuspendLayout();
            this.PnlOrnekMasaKisi.SuspendLayout();
            this.PnlOrnekMasaAd.SuspendLayout();
            this.PnlOrnekMasaUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PicOrnekMasaIkon)).BeginInit();
            this.SuspendLayout();
            // 
            // PnlOrnekMasaKart
            // 
            this.PnlOrnekMasaKart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.PnlOrnekMasaKart.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(230)))), ((int)(((byte)(224)))));
            this.PnlOrnekMasaKart.BorderRadius = 10;
            this.PnlOrnekMasaKart.Controls.Add(this.PnlOrnekMasaAlt);
            this.PnlOrnekMasaKart.Controls.Add(this.PnlOrnekMasaOrta);
            this.PnlOrnekMasaKart.Controls.Add(this.PnlOrnekMasaUst);
            this.PnlOrnekMasaKart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PnlOrnekMasaKart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.PnlOrnekMasaKart.Location = new System.Drawing.Point(0, 0);
            this.PnlOrnekMasaKart.Margin = new System.Windows.Forms.Padding(16, 12, 0, 0);
            this.PnlOrnekMasaKart.Name = "PnlOrnekMasaKart";
            this.PnlOrnekMasaKart.Padding = new System.Windows.Forms.Padding(9);
            this.PnlOrnekMasaKart.Size = new System.Drawing.Size(201, 156);
            this.PnlOrnekMasaKart.TabIndex = 2;
            // 
            // PnlOrnekMasaAlt
            // 
            this.PnlOrnekMasaAlt.Controls.Add(this.PnlOrnekMasaDurum);
            this.PnlOrnekMasaAlt.Controls.Add(this.PnlOrnekMasaDurumBaslik);
            this.PnlOrnekMasaAlt.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlOrnekMasaAlt.Location = new System.Drawing.Point(9, 78);
            this.PnlOrnekMasaAlt.Margin = new System.Windows.Forms.Padding(4);
            this.PnlOrnekMasaAlt.Name = "PnlOrnekMasaAlt";
            this.PnlOrnekMasaAlt.Padding = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.PnlOrnekMasaAlt.Size = new System.Drawing.Size(183, 27);
            this.PnlOrnekMasaAlt.TabIndex = 10;
            // 
            // PnlOrnekMasaDurum
            // 
            this.PnlOrnekMasaDurum.Controls.Add(this.LblMasaDurum);
            this.PnlOrnekMasaDurum.Dock = System.Windows.Forms.DockStyle.Left;
            this.PnlOrnekMasaDurum.Location = new System.Drawing.Point(58, 2);
            this.PnlOrnekMasaDurum.Margin = new System.Windows.Forms.Padding(4);
            this.PnlOrnekMasaDurum.Name = "PnlOrnekMasaDurum";
            this.PnlOrnekMasaDurum.Padding = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.PnlOrnekMasaDurum.Size = new System.Drawing.Size(68, 25);
            this.PnlOrnekMasaDurum.TabIndex = 1;
            // 
            // LblMasaDurum
            // 
            this.LblMasaDurum.AutoSize = true;
            this.LblMasaDurum.Dock = System.Windows.Forms.DockStyle.Left;
            this.LblMasaDurum.Font = new System.Drawing.Font("Segoe UI Variable Display Semib", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblMasaDurum.Location = new System.Drawing.Point(0, 5);
            this.LblMasaDurum.Margin = new System.Windows.Forms.Padding(13, 0, 4, 0);
            this.LblMasaDurum.Name = "LblMasaDurum";
            this.LblMasaDurum.Size = new System.Drawing.Size(30, 16);
            this.LblMasaDurum.TabIndex = 4;
            this.LblMasaDurum.Text = "BOŞ";
            this.LblMasaDurum.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // PnlOrnekMasaDurumBaslik
            // 
            this.PnlOrnekMasaDurumBaslik.AutoSize = true;
            this.PnlOrnekMasaDurumBaslik.Controls.Add(this.LblOrnekMasaDurumBaslik);
            this.PnlOrnekMasaDurumBaslik.Dock = System.Windows.Forms.DockStyle.Left;
            this.PnlOrnekMasaDurumBaslik.Location = new System.Drawing.Point(0, 2);
            this.PnlOrnekMasaDurumBaslik.Margin = new System.Windows.Forms.Padding(4);
            this.PnlOrnekMasaDurumBaslik.Name = "PnlOrnekMasaDurumBaslik";
            this.PnlOrnekMasaDurumBaslik.Padding = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.PnlOrnekMasaDurumBaslik.Size = new System.Drawing.Size(58, 25);
            this.PnlOrnekMasaDurumBaslik.TabIndex = 0;
            // 
            // LblOrnekMasaDurumBaslik
            // 
            this.LblOrnekMasaDurumBaslik.AutoSize = true;
            this.LblOrnekMasaDurumBaslik.Dock = System.Windows.Forms.DockStyle.Left;
            this.LblOrnekMasaDurumBaslik.Font = new System.Drawing.Font("Segoe UI Variable Display", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblOrnekMasaDurumBaslik.Location = new System.Drawing.Point(0, 2);
            this.LblOrnekMasaDurumBaslik.Margin = new System.Windows.Forms.Padding(13, 0, 4, 0);
            this.LblOrnekMasaDurumBaslik.Name = "LblOrnekMasaDurumBaslik";
            this.LblOrnekMasaDurumBaslik.Size = new System.Drawing.Size(58, 20);
            this.LblOrnekMasaDurumBaslik.TabIndex = 4;
            this.LblOrnekMasaDurumBaslik.Text = "Durum";
            this.LblOrnekMasaDurumBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // PnlOrnekMasaOrta
            // 
            this.PnlOrnekMasaOrta.Controls.Add(this.PnlOrnekMasaKisi);
            this.PnlOrnekMasaOrta.Controls.Add(this.PnlOrnekMasaAd);
            this.PnlOrnekMasaOrta.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlOrnekMasaOrta.Location = new System.Drawing.Point(9, 53);
            this.PnlOrnekMasaOrta.Margin = new System.Windows.Forms.Padding(4);
            this.PnlOrnekMasaOrta.Name = "PnlOrnekMasaOrta";
            this.PnlOrnekMasaOrta.Size = new System.Drawing.Size(183, 25);
            this.PnlOrnekMasaOrta.TabIndex = 9;
            // 
            // PnlOrnekMasaKisi
            // 
            this.PnlOrnekMasaKisi.Controls.Add(this.LblMasaKapasite);
            this.PnlOrnekMasaKisi.Dock = System.Windows.Forms.DockStyle.Left;
            this.PnlOrnekMasaKisi.Location = new System.Drawing.Point(65, 0);
            this.PnlOrnekMasaKisi.Margin = new System.Windows.Forms.Padding(4);
            this.PnlOrnekMasaKisi.Name = "PnlOrnekMasaKisi";
            this.PnlOrnekMasaKisi.Padding = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.PnlOrnekMasaKisi.Size = new System.Drawing.Size(68, 25);
            this.PnlOrnekMasaKisi.TabIndex = 1;
            // 
            // LblMasaKapasite
            // 
            this.LblMasaKapasite.AutoSize = true;
            this.LblMasaKapasite.Dock = System.Windows.Forms.DockStyle.Left;
            this.LblMasaKapasite.Font = new System.Drawing.Font("Segoe UI Variable Display Semib", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblMasaKapasite.Location = new System.Drawing.Point(0, 5);
            this.LblMasaKapasite.Margin = new System.Windows.Forms.Padding(13, 0, 4, 0);
            this.LblMasaKapasite.Name = "LblMasaKapasite";
            this.LblMasaKapasite.Size = new System.Drawing.Size(34, 16);
            this.LblMasaKapasite.TabIndex = 4;
            this.LblMasaKapasite.Text = "2 kişi";
            this.LblMasaKapasite.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // PnlOrnekMasaAd
            // 
            this.PnlOrnekMasaAd.AutoSize = true;
            this.PnlOrnekMasaAd.Controls.Add(this.LblMasaAd);
            this.PnlOrnekMasaAd.Dock = System.Windows.Forms.DockStyle.Left;
            this.PnlOrnekMasaAd.Location = new System.Drawing.Point(0, 0);
            this.PnlOrnekMasaAd.Margin = new System.Windows.Forms.Padding(4);
            this.PnlOrnekMasaAd.Name = "PnlOrnekMasaAd";
            this.PnlOrnekMasaAd.Padding = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.PnlOrnekMasaAd.Size = new System.Drawing.Size(65, 25);
            this.PnlOrnekMasaAd.TabIndex = 0;
            // 
            // LblMasaAd
            // 
            this.LblMasaAd.AutoSize = true;
            this.LblMasaAd.Dock = System.Windows.Forms.DockStyle.Left;
            this.LblMasaAd.Font = new System.Drawing.Font("Segoe UI Variable Display", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblMasaAd.Location = new System.Drawing.Point(0, 2);
            this.LblMasaAd.Margin = new System.Windows.Forms.Padding(13, 0, 4, 0);
            this.LblMasaAd.Name = "LblMasaAd";
            this.LblMasaAd.Size = new System.Drawing.Size(65, 20);
            this.LblMasaAd.TabIndex = 4;
            this.LblMasaAd.Text = "Masa 01";
            this.LblMasaAd.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // PnlOrnekMasaUst
            // 
            this.PnlOrnekMasaUst.Controls.Add(this.PicOrnekMasaIkon);
            this.PnlOrnekMasaUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlOrnekMasaUst.Location = new System.Drawing.Point(9, 9);
            this.PnlOrnekMasaUst.Margin = new System.Windows.Forms.Padding(4);
            this.PnlOrnekMasaUst.Name = "PnlOrnekMasaUst";
            this.PnlOrnekMasaUst.Size = new System.Drawing.Size(183, 44);
            this.PnlOrnekMasaUst.TabIndex = 8;
            // 
            // PicOrnekMasaIkon
            // 
            this.PicOrnekMasaIkon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.PicOrnekMasaIkon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.PicOrnekMasaIkon.IconChar = FontAwesome.Sharp.IconChar.BellConcierge;
            this.PicOrnekMasaIkon.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.PicOrnekMasaIkon.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.PicOrnekMasaIkon.IconSize = 37;
            this.PicOrnekMasaIkon.Location = new System.Drawing.Point(4, 4);
            this.PicOrnekMasaIkon.Margin = new System.Windows.Forms.Padding(0);
            this.PicOrnekMasaIkon.Name = "PicOrnekMasaIkon";
            this.PicOrnekMasaIkon.Size = new System.Drawing.Size(40, 37);
            this.PicOrnekMasaIkon.TabIndex = 7;
            this.PicOrnekMasaIkon.TabStop = false;
            // 
            // UCMasaKart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.Controls.Add(this.PnlOrnekMasaKart);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "UCMasaKart";
            this.Size = new System.Drawing.Size(201, 156);
            this.PnlOrnekMasaKart.ResumeLayout(false);
            this.PnlOrnekMasaAlt.ResumeLayout(false);
            this.PnlOrnekMasaAlt.PerformLayout();
            this.PnlOrnekMasaDurum.ResumeLayout(false);
            this.PnlOrnekMasaDurum.PerformLayout();
            this.PnlOrnekMasaDurumBaslik.ResumeLayout(false);
            this.PnlOrnekMasaDurumBaslik.PerformLayout();
            this.PnlOrnekMasaOrta.ResumeLayout(false);
            this.PnlOrnekMasaOrta.PerformLayout();
            this.PnlOrnekMasaKisi.ResumeLayout(false);
            this.PnlOrnekMasaKisi.PerformLayout();
            this.PnlOrnekMasaAd.ResumeLayout(false);
            this.PnlOrnekMasaAd.PerformLayout();
            this.PnlOrnekMasaUst.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.PicOrnekMasaIkon)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private IsletmemPanel PnlOrnekMasaKart;
        private System.Windows.Forms.Panel PnlOrnekMasaAlt;
        private System.Windows.Forms.Panel PnlOrnekMasaDurum;
        private System.Windows.Forms.Label LblMasaDurum;
        private System.Windows.Forms.Panel PnlOrnekMasaDurumBaslik;
        private System.Windows.Forms.Label LblOrnekMasaDurumBaslik;
        private System.Windows.Forms.Panel PnlOrnekMasaOrta;
        private System.Windows.Forms.Panel PnlOrnekMasaKisi;
        private System.Windows.Forms.Label LblMasaKapasite;
        private System.Windows.Forms.Panel PnlOrnekMasaAd;
        private System.Windows.Forms.Label LblMasaAd;
        private System.Windows.Forms.Panel PnlOrnekMasaUst;
        private FontAwesome.Sharp.IconPictureBox PicOrnekMasaIkon;
    }
}
