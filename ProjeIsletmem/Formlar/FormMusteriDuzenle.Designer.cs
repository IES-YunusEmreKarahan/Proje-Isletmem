namespace ProjeIsletmem.Formlar
{
    partial class FormMusteriDuzenle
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.LblBaslik = new System.Windows.Forms.Label();
            this.LblMusteriAdi = new System.Windows.Forms.Label();
            this.TxtMusteriAdi = new System.Windows.Forms.TextBox();
            this.LblAciklama = new System.Windows.Forms.Label();
            this.TxtAciklama = new System.Windows.Forms.TextBox();
            this.LblBakiye = new System.Windows.Forms.Label();
            this.TxtBakiye = new System.Windows.Forms.TextBox();
            this.BtnIptal = new IsletmemButton();
            this.BtnKaydet = new IsletmemButton();
            this.SuspendLayout();
            // 
            // LblBaslik
            // 
            this.LblBaslik.AutoSize = true;
            this.LblBaslik.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.LblBaslik.Location = new System.Drawing.Point(17, 15);
            this.LblBaslik.Name = "LblBaslik";
            this.LblBaslik.Size = new System.Drawing.Size(90, 21);
            this.LblBaslik.TabIndex = 5;
            this.LblBaslik.Text = "Müşteri Ekle";
            // 
            // LblMusteriAdi
            // 
            this.LblMusteriAdi.AutoSize = true;
            this.LblMusteriAdi.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblMusteriAdi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.LblMusteriAdi.Location = new System.Drawing.Point(18, 55);
            this.LblMusteriAdi.Name = "LblMusteriAdi";
            this.LblMusteriAdi.Size = new System.Drawing.Size(60, 13);
            this.LblMusteriAdi.TabIndex = 6;
            this.LblMusteriAdi.Text = "Müşteri Adı";
            // 
            // TxtMusteriAdi
            // 
            this.TxtMusteriAdi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.TxtMusteriAdi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtMusteriAdi.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.TxtMusteriAdi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.TxtMusteriAdi.Location = new System.Drawing.Point(20, 73);
            this.TxtMusteriAdi.Name = "TxtMusteriAdi";
            this.TxtMusteriAdi.Size = new System.Drawing.Size(340, 25);
            this.TxtMusteriAdi.TabIndex = 0;
            // 
            // LblAciklama
            // 
            this.LblAciklama.AutoSize = true;
            this.LblAciklama.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblAciklama.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.LblAciklama.Location = new System.Drawing.Point(18, 117);
            this.LblAciklama.Name = "LblAciklama";
            this.LblAciklama.Size = new System.Drawing.Size(60, 13);
            this.LblAciklama.TabIndex = 7;
            this.LblAciklama.Text = "Açıklama";
            // 
            // TxtAciklama
            // 
            this.TxtAciklama.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.TxtAciklama.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtAciklama.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.TxtAciklama.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.TxtAciklama.Location = new System.Drawing.Point(20, 135);
            this.TxtAciklama.Name = "TxtAciklama";
            this.TxtAciklama.Size = new System.Drawing.Size(340, 25);
            this.TxtAciklama.TabIndex = 1;
            // 
            // LblBakiye
            // 
            this.LblBakiye.AutoSize = true;
            this.LblBakiye.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LblBakiye.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.LblBakiye.Location = new System.Drawing.Point(18, 179);
            this.LblBakiye.Name = "LblBakiye";
            this.LblBakiye.Size = new System.Drawing.Size(60, 13);
            this.LblBakiye.TabIndex = 8;
            this.LblBakiye.Text = "Cari Bakiye (₺)";
            // 
            // TxtBakiye
            // 
            this.TxtBakiye.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.TxtBakiye.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtBakiye.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.TxtBakiye.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.TxtBakiye.Location = new System.Drawing.Point(20, 197);
            this.TxtBakiye.Name = "TxtBakiye";
            this.TxtBakiye.Size = new System.Drawing.Size(340, 25);
            this.TxtBakiye.TabIndex = 2;
            // 
            // BtnIptal
            // 
            this.BtnIptal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.BtnIptal.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(230)))), ((int)(((byte)(224)))));
            this.BtnIptal.BorderRadius = 5;
            this.BtnIptal.BorderSize = 2;
            this.BtnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.BtnIptal.FlatAppearance.BorderSize = 0;
            this.BtnIptal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnIptal.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnIptal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnIptal.IconChar = FontAwesome.Sharp.IconChar.None;
            this.BtnIptal.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnIptal.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BtnIptal.Location = new System.Drawing.Point(170, 249);
            this.BtnIptal.Name = "BtnIptal";
            this.BtnIptal.Size = new System.Drawing.Size(90, 35);
            this.BtnIptal.TabIndex = 4;
            this.BtnIptal.Text = "İptal";
            this.BtnIptal.UseVisualStyleBackColor = false;
            // 
            // BtnKaydet
            // 
            this.BtnKaydet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnKaydet.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnKaydet.BorderRadius = 5;
            this.BtnKaydet.BorderSize = 0;
            this.BtnKaydet.FlatAppearance.BorderSize = 0;
            this.BtnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnKaydet.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnKaydet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.BtnKaydet.IconChar = FontAwesome.Sharp.IconChar.None;
            this.BtnKaydet.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.BtnKaydet.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BtnKaydet.Location = new System.Drawing.Point(270, 249);
            this.BtnKaydet.Name = "BtnKaydet";
            this.BtnKaydet.Size = new System.Drawing.Size(90, 35);
            this.BtnKaydet.TabIndex = 3;
            this.BtnKaydet.Text = "Kaydet";
            this.BtnKaydet.UseVisualStyleBackColor = false;
            // 
            // FormMusteriDuzenle
            // 
            this.AcceptButton = this.BtnKaydet;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.CancelButton = this.BtnIptal;
            this.ClientSize = new System.Drawing.Size(380, 304);
            this.Controls.Add(this.BtnKaydet);
            this.Controls.Add(this.BtnIptal);
            this.Controls.Add(this.TxtBakiye);
            this.Controls.Add(this.LblBakiye);
            this.Controls.Add(this.TxtAciklama);
            this.Controls.Add(this.LblAciklama);
            this.Controls.Add(this.TxtMusteriAdi);
            this.Controls.Add(this.LblMusteriAdi);
            this.Controls.Add(this.LblBaslik);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormMusteriDuzenle";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Müşteri Ekle";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LblBaslik;
        private System.Windows.Forms.Label LblMusteriAdi;
        private System.Windows.Forms.TextBox TxtMusteriAdi;
        private System.Windows.Forms.Label LblAciklama;
        private System.Windows.Forms.TextBox TxtAciklama;
        private System.Windows.Forms.Label LblBakiye;
        private System.Windows.Forms.TextBox TxtBakiye;
        private IsletmemButton BtnIptal;
        private IsletmemButton BtnKaydet;
    }
}
