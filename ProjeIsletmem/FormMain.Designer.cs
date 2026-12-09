namespace ProjeIsletmem
{
    partial class FormMain
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.NavBar = new System.Windows.Forms.Panel();
            this.BtnMinimize = new FontAwesome.Sharp.IconButton();
            this.BtnMaximize = new FontAwesome.Sharp.IconButton();
            this.BtnExit = new FontAwesome.Sharp.IconButton();
            this.BtnServis = new IsletmemButton();
            this.BtnHesaplar = new IsletmemButton();
            this.MenuTopFLP = new System.Windows.Forms.FlowLayoutPanel();
            this.BtnMutfak = new IsletmemButton();
            this.BtnYonetim = new IsletmemButton();
            this.BtnRaporlar = new IsletmemButton();
            this.MenuPanel = new System.Windows.Forms.Panel();
            this.BtnKullanıcı = new IsletmemButton();
            this.ContentPanel = new System.Windows.Forms.Panel();
            this.NavBar.SuspendLayout();
            this.MenuTopFLP.SuspendLayout();
            this.MenuPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // NavBar
            // 
            this.NavBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(51)))), ((int)(((byte)(41)))));
            this.NavBar.Controls.Add(this.BtnMinimize);
            this.NavBar.Controls.Add(this.BtnMaximize);
            this.NavBar.Controls.Add(this.BtnExit);
            this.NavBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.NavBar.Location = new System.Drawing.Point(0, 0);
            this.NavBar.Margin = new System.Windows.Forms.Padding(0);
            this.NavBar.Name = "NavBar";
            this.NavBar.Size = new System.Drawing.Size(1050, 28);
            this.NavBar.TabIndex = 1;
            this.NavBar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.NavBar_MouseDown);
            // 
            // BtnMinimize
            // 
            this.BtnMinimize.Dock = System.Windows.Forms.DockStyle.Right;
            this.BtnMinimize.FlatAppearance.BorderSize = 0;
            this.BtnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnMinimize.IconChar = FontAwesome.Sharp.IconChar.Minus;
            this.BtnMinimize.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.BtnMinimize.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BtnMinimize.IconSize = 22;
            this.BtnMinimize.Location = new System.Drawing.Point(915, 0);
            this.BtnMinimize.Margin = new System.Windows.Forms.Padding(0);
            this.BtnMinimize.Name = "BtnMinimize";
            this.BtnMinimize.Padding = new System.Windows.Forms.Padding(3, 5, 0, 0);
            this.BtnMinimize.Size = new System.Drawing.Size(45, 28);
            this.BtnMinimize.TabIndex = 4;
            this.BtnMinimize.UseVisualStyleBackColor = true;
            this.BtnMinimize.Click += new System.EventHandler(this.BtnMinimize_Click);
            // 
            // BtnMaximize
            // 
            this.BtnMaximize.Dock = System.Windows.Forms.DockStyle.Right;
            this.BtnMaximize.FlatAppearance.BorderSize = 0;
            this.BtnMaximize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnMaximize.IconChar = FontAwesome.Sharp.IconChar.WindowMaximize;
            this.BtnMaximize.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.BtnMaximize.IconFont = FontAwesome.Sharp.IconFont.Regular;
            this.BtnMaximize.IconSize = 22;
            this.BtnMaximize.Location = new System.Drawing.Point(960, 0);
            this.BtnMaximize.Margin = new System.Windows.Forms.Padding(0);
            this.BtnMaximize.Name = "BtnMaximize";
            this.BtnMaximize.Size = new System.Drawing.Size(45, 28);
            this.BtnMaximize.TabIndex = 3;
            this.BtnMaximize.UseVisualStyleBackColor = true;
            this.BtnMaximize.Click += new System.EventHandler(this.BtnMaximize_Click);
            // 
            // BtnExit
            // 
            this.BtnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(51)))), ((int)(((byte)(41)))));
            this.BtnExit.Dock = System.Windows.Forms.DockStyle.Right;
            this.BtnExit.FlatAppearance.BorderSize = 0;
            this.BtnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnExit.IconChar = FontAwesome.Sharp.IconChar.Xmark;
            this.BtnExit.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.BtnExit.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BtnExit.IconSize = 23;
            this.BtnExit.Location = new System.Drawing.Point(1005, 0);
            this.BtnExit.Margin = new System.Windows.Forms.Padding(0);
            this.BtnExit.Name = "BtnExit";
            this.BtnExit.Size = new System.Drawing.Size(45, 28);
            this.BtnExit.TabIndex = 2;
            this.BtnExit.UseVisualStyleBackColor = false;
            this.BtnExit.Click += new System.EventHandler(this.BtnExit_Click);
            // 
            // BtnServis
            // 
            this.BtnServis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnServis.BorderRadius = 15;
            this.BtnServis.FlatAppearance.BorderSize = 0;
            this.BtnServis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnServis.Font = new System.Drawing.Font("Segoe UI Emoji", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnServis.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.BtnServis.IconChar = FontAwesome.Sharp.IconChar.Utensils;
            this.BtnServis.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.BtnServis.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BtnServis.IconSize = 28;
            this.BtnServis.Location = new System.Drawing.Point(0, 15);
            this.BtnServis.Margin = new System.Windows.Forms.Padding(0);
            this.BtnServis.Name = "BtnServis";
            this.BtnServis.Padding = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.BtnServis.Size = new System.Drawing.Size(55, 55);
            this.BtnServis.TabIndex = 0;
            this.BtnServis.Text = "Servis";
            this.BtnServis.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.BtnServis.UseVisualStyleBackColor = false;
            this.BtnServis.Click += new System.EventHandler(this.BtnServis_Click);
            // 
            // BtnHesaplar
            // 
            this.BtnHesaplar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnHesaplar.BorderRadius = 15;
            this.BtnHesaplar.FlatAppearance.BorderSize = 0;
            this.BtnHesaplar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnHesaplar.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnHesaplar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.BtnHesaplar.IconChar = FontAwesome.Sharp.IconChar.Receipt;
            this.BtnHesaplar.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.BtnHesaplar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BtnHesaplar.IconSize = 25;
            this.BtnHesaplar.Location = new System.Drawing.Point(0, 85);
            this.BtnHesaplar.Margin = new System.Windows.Forms.Padding(0, 15, 0, 0);
            this.BtnHesaplar.Name = "BtnHesaplar";
            this.BtnHesaplar.Padding = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.BtnHesaplar.Size = new System.Drawing.Size(55, 55);
            this.BtnHesaplar.TabIndex = 1;
            this.BtnHesaplar.Text = "Hesaplar";
            this.BtnHesaplar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.BtnHesaplar.UseVisualStyleBackColor = false;
            this.BtnHesaplar.Click += new System.EventHandler(this.BtnHesaplar_Click);
            // 
            // MenuTopFLP
            // 
            this.MenuTopFLP.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.MenuTopFLP.Controls.Add(this.BtnServis);
            this.MenuTopFLP.Controls.Add(this.BtnHesaplar);
            this.MenuTopFLP.Controls.Add(this.BtnMutfak);
            this.MenuTopFLP.Controls.Add(this.BtnYonetim);
            this.MenuTopFLP.Controls.Add(this.BtnRaporlar);
            this.MenuTopFLP.Dock = System.Windows.Forms.DockStyle.Top;
            this.MenuTopFLP.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.MenuTopFLP.Location = new System.Drawing.Point(10, 0);
            this.MenuTopFLP.Margin = new System.Windows.Forms.Padding(0);
            this.MenuTopFLP.Name = "MenuTopFLP";
            this.MenuTopFLP.Padding = new System.Windows.Forms.Padding(0, 15, 0, 0);
            this.MenuTopFLP.Size = new System.Drawing.Size(55, 400);
            this.MenuTopFLP.TabIndex = 2;
            // 
            // BtnMutfak
            // 
            this.BtnMutfak.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnMutfak.BorderRadius = 15;
            this.BtnMutfak.FlatAppearance.BorderSize = 0;
            this.BtnMutfak.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnMutfak.Font = new System.Drawing.Font("Segoe UI Emoji", 6.75F, System.Drawing.FontStyle.Bold);
            this.BtnMutfak.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.BtnMutfak.IconChar = FontAwesome.Sharp.IconChar.MortarPestle;
            this.BtnMutfak.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.BtnMutfak.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BtnMutfak.IconSize = 30;
            this.BtnMutfak.Location = new System.Drawing.Point(0, 155);
            this.BtnMutfak.Margin = new System.Windows.Forms.Padding(0, 15, 0, 0);
            this.BtnMutfak.Name = "BtnMutfak";
            this.BtnMutfak.Padding = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.BtnMutfak.Size = new System.Drawing.Size(55, 55);
            this.BtnMutfak.TabIndex = 2;
            this.BtnMutfak.Text = "Mutfak";
            this.BtnMutfak.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.BtnMutfak.UseVisualStyleBackColor = false;
            this.BtnMutfak.Click += new System.EventHandler(this.BtnMutfak_Click);
            // 
            // BtnYonetim
            // 
            this.BtnYonetim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnYonetim.BorderRadius = 15;
            this.BtnYonetim.FlatAppearance.BorderSize = 0;
            this.BtnYonetim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnYonetim.Font = new System.Drawing.Font("Segoe UI Emoji", 6.75F, System.Drawing.FontStyle.Bold);
            this.BtnYonetim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.BtnYonetim.IconChar = FontAwesome.Sharp.IconChar.Gear;
            this.BtnYonetim.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.BtnYonetim.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BtnYonetim.IconSize = 30;
            this.BtnYonetim.Location = new System.Drawing.Point(0, 225);
            this.BtnYonetim.Margin = new System.Windows.Forms.Padding(0, 15, 0, 0);
            this.BtnYonetim.Name = "BtnYonetim";
            this.BtnYonetim.Padding = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.BtnYonetim.Size = new System.Drawing.Size(55, 55);
            this.BtnYonetim.TabIndex = 3;
            this.BtnYonetim.Text = "Yönetim";
            this.BtnYonetim.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.BtnYonetim.UseVisualStyleBackColor = false;
            this.BtnYonetim.Click += new System.EventHandler(this.BtnYonetim_Click);
            // 
            // BtnRaporlar
            // 
            this.BtnRaporlar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnRaporlar.BorderRadius = 15;
            this.BtnRaporlar.FlatAppearance.BorderSize = 0;
            this.BtnRaporlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnRaporlar.Font = new System.Drawing.Font("Segoe UI Emoji", 6.75F, System.Drawing.FontStyle.Bold);
            this.BtnRaporlar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.BtnRaporlar.IconChar = FontAwesome.Sharp.IconChar.FileText;
            this.BtnRaporlar.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.BtnRaporlar.IconFont = FontAwesome.Sharp.IconFont.Regular;
            this.BtnRaporlar.IconSize = 26;
            this.BtnRaporlar.Location = new System.Drawing.Point(0, 295);
            this.BtnRaporlar.Margin = new System.Windows.Forms.Padding(0, 15, 0, 0);
            this.BtnRaporlar.Name = "BtnRaporlar";
            this.BtnRaporlar.Padding = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.BtnRaporlar.Size = new System.Drawing.Size(55, 55);
            this.BtnRaporlar.TabIndex = 4;
            this.BtnRaporlar.Text = "Raporlar";
            this.BtnRaporlar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.BtnRaporlar.UseVisualStyleBackColor = false;
            this.BtnRaporlar.Click += new System.EventHandler(this.BtnRaporlar_Click);
            // 
            // MenuPanel
            // 
            this.MenuPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.MenuPanel.Controls.Add(this.MenuTopFLP);
            this.MenuPanel.Controls.Add(this.BtnKullanıcı);
            this.MenuPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.MenuPanel.Location = new System.Drawing.Point(0, 28);
            this.MenuPanel.Name = "MenuPanel";
            this.MenuPanel.Padding = new System.Windows.Forms.Padding(10, 0, 10, 15);
            this.MenuPanel.Size = new System.Drawing.Size(75, 555);
            this.MenuPanel.TabIndex = 3;
            // 
            // BtnKullanıcı
            // 
            this.BtnKullanıcı.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.BtnKullanıcı.BorderRadius = 15;
            this.BtnKullanıcı.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.BtnKullanıcı.FlatAppearance.BorderSize = 0;
            this.BtnKullanıcı.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnKullanıcı.Font = new System.Drawing.Font("Segoe UI Emoji", 6.75F, System.Drawing.FontStyle.Bold);
            this.BtnKullanıcı.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.BtnKullanıcı.IconChar = FontAwesome.Sharp.IconChar.User;
            this.BtnKullanıcı.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.BtnKullanıcı.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BtnKullanıcı.IconSize = 30;
            this.BtnKullanıcı.Location = new System.Drawing.Point(10, 485);
            this.BtnKullanıcı.Margin = new System.Windows.Forms.Padding(0, 15, 0, 0);
            this.BtnKullanıcı.Name = "BtnKullanıcı";
            this.BtnKullanıcı.Padding = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.BtnKullanıcı.Size = new System.Drawing.Size(55, 55);
            this.BtnKullanıcı.TabIndex = 5;
            this.BtnKullanıcı.Text = "Kullanıcı";
            this.BtnKullanıcı.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.BtnKullanıcı.UseVisualStyleBackColor = false;
            // 
            // ContentPanel
            // 
            this.ContentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ContentPanel.Location = new System.Drawing.Point(75, 28);
            this.ContentPanel.Name = "ContentPanel";
            this.ContentPanel.Size = new System.Drawing.Size(975, 555);
            this.ContentPanel.TabIndex = 4;
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.ClientSize = new System.Drawing.Size(1050, 583);
            this.Controls.Add(this.ContentPanel);
            this.Controls.Add(this.MenuPanel);
            this.Controls.Add(this.NavBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormMain";
            this.Text = "FormMain";
            this.NavBar.ResumeLayout(false);
            this.MenuTopFLP.ResumeLayout(false);
            this.MenuPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel NavBar;
        private FontAwesome.Sharp.IconButton BtnMinimize;
        private FontAwesome.Sharp.IconButton BtnMaximize;
        private FontAwesome.Sharp.IconButton BtnExit;
        private System.Windows.Forms.FlowLayoutPanel MenuTopFLP;
        private System.Windows.Forms.Panel MenuPanel;
        private System.Windows.Forms.Panel ContentPanel;
        private IsletmemButton BtnServis;
        private IsletmemButton BtnHesaplar;
        private IsletmemButton BtnMutfak;
        private IsletmemButton BtnYonetim;
        private IsletmemButton BtnRaporlar;
        private IsletmemButton BtnKullanıcı;
    }
}

