namespace ProjeIsletmem.isletmemItems
{
    partial class UCAdisyonSatir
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
            this.PnlSatirKart = new IsletmemPanel();
            this.BtnKalemSil = new IsletmemButton();
            this.LblKalemTutar = new IsletmemLabel();
            this.LblKalemAd = new IsletmemLabel();
            this.PnlSatirKart.SuspendLayout();
            this.SuspendLayout();
            // 
            // PnlSatirKart
            // 
            this.PnlSatirKart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.PnlSatirKart.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(230)))), ((int)(((byte)(224)))));
            this.PnlSatirKart.BorderRadius = 6;
            this.PnlSatirKart.BorderSize = 1;
            this.PnlSatirKart.Controls.Add(this.LblKalemAd);
            this.PnlSatirKart.Controls.Add(this.LblKalemTutar);
            this.PnlSatirKart.Controls.Add(this.BtnKalemSil);
            this.PnlSatirKart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PnlSatirKart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.PnlSatirKart.Location = new System.Drawing.Point(0, 0);
            this.PnlSatirKart.Name = "PnlSatirKart";
            this.PnlSatirKart.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.PnlSatirKart.Size = new System.Drawing.Size(413, 47);
            this.PnlSatirKart.TabIndex = 0;
            // 
            // BtnKalemSil
            // 
            this.BtnKalemSil.BackColor = System.Drawing.Color.Transparent;
            this.BtnKalemSil.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnKalemSil.Dock = System.Windows.Forms.DockStyle.Right;
            this.BtnKalemSil.FlatAppearance.BorderSize = 0;
            this.BtnKalemSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnKalemSil.ForeColor = System.Drawing.Color.Transparent;
            this.BtnKalemSil.IconChar = FontAwesome.Sharp.IconChar.TrashAlt;
            this.BtnKalemSil.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.BtnKalemSil.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BtnKalemSil.IconSize = 36;
            this.BtnKalemSil.Location = new System.Drawing.Point(364, 4);
            this.BtnKalemSil.Name = "BtnKalemSil";
            this.BtnKalemSil.Padding = new System.Windows.Forms.Padding(5, 4, 0, 0);
            this.BtnKalemSil.Size = new System.Drawing.Size(43, 39);
            this.BtnKalemSil.TabIndex = 0;
            this.BtnKalemSil.UseVisualStyleBackColor = false;
            // 
            // LblKalemTutar
            // 
            this.LblKalemTutar.AutoSize = true;
            this.LblKalemTutar.BackColor = System.Drawing.Color.Transparent;
            this.LblKalemTutar.Dock = System.Windows.Forms.DockStyle.Right;
            this.LblKalemTutar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblKalemTutar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.LblKalemTutar.Location = new System.Drawing.Point(258, 4);
            this.LblKalemTutar.Margin = new System.Windows.Forms.Padding(5, 0, 3, 0);
            this.LblKalemTutar.Name = "LblKalemTutar";
            this.LblKalemTutar.Padding = new System.Windows.Forms.Padding(8, 8, 8, 4);
            this.LblKalemTutar.Size = new System.Drawing.Size(106, 37);
            this.LblKalemTutar.TabIndex = 1;
            this.LblKalemTutar.Text = "₺420,00";
            this.LblKalemTutar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LblKalemAd
            // 
            this.LblKalemAd.AutoSize = true;
            this.LblKalemAd.BackColor = System.Drawing.Color.Transparent;
            this.LblKalemAd.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblKalemAd.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.LblKalemAd.Location = new System.Drawing.Point(10, 8);
            this.LblKalemAd.Name = "LblKalemAd";
            this.LblKalemAd.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.LblKalemAd.Size = new System.Drawing.Size(109, 30);
            this.LblKalemAd.TabIndex = 2;
            this.LblKalemAd.Text = "1x Burrata";
            this.LblKalemAd.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // UCAdisyonSatir
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.Controls.Add(this.PnlSatirKart);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "UCAdisyonSatir";
            this.Size = new System.Drawing.Size(413, 47);
            this.PnlSatirKart.ResumeLayout(false);
            this.PnlSatirKart.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private IsletmemPanel PnlSatirKart;
        private IsletmemButton BtnKalemSil;
        private IsletmemLabel LblKalemTutar;
        private IsletmemLabel LblKalemAd;
    }
}
