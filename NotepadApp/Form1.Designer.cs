namespace NotepadApp
{
    partial class Form1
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
            menuStrip1 = new MenuStrip();
            menuDosya = new ToolStripMenuItem();
            menuKaydet = new ToolStripMenuItem();
            menuYukle = new ToolStripMenuItem();
            menuDisaAktar = new ToolStripMenuItem();
            menuAyrac = new ToolStripSeparator();
            menuCikis = new ToolStripMenuItem();
            lblNotlar = new Label();
            lstNotlar = new ListBox();
            lblBaslik = new Label();
            txtBaslik = new TextBox();
            lblIcerik = new Label();
            txtIcerik = new TextBox();
            lblTarih = new Label();
            btnYeni = new Button();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnDisaAktar = new Button();
            statusStrip1 = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            //
            // menuStrip1
            //
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuDosya });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(784, 24);
            menuStrip1.TabIndex = 0;
            //
            // menuDosya
            //
            menuDosya.DropDownItems.AddRange(new ToolStripItem[] { menuKaydet, menuYukle, menuDisaAktar, menuAyrac, menuCikis });
            menuDosya.Name = "menuDosya";
            menuDosya.Size = new Size(51, 20);
            menuDosya.Text = "Dosya";
            //
            // menuKaydet
            //
            menuKaydet.Name = "menuKaydet";
            menuKaydet.ShortcutKeys = Keys.Control | Keys.S;
            menuKaydet.Size = new Size(220, 22);
            menuKaydet.Text = "Kaydet";
            menuKaydet.Click += menuKaydet_Click;
            //
            // menuYukle
            //
            menuYukle.Name = "menuYukle";
            menuYukle.ShortcutKeys = Keys.Control | Keys.O;
            menuYukle.Size = new Size(220, 22);
            menuYukle.Text = "Yükle";
            menuYukle.Click += menuYukle_Click;
            //
            // menuDisaAktar
            //
            menuDisaAktar.Name = "menuDisaAktar";
            menuDisaAktar.ShortcutKeys = Keys.Control | Keys.E;
            menuDisaAktar.Size = new Size(220, 22);
            menuDisaAktar.Text = "TXT Olarak Dışa Aktar";
            menuDisaAktar.Click += menuDisaAktar_Click;
            //
            // menuAyrac
            //
            menuAyrac.Name = "menuAyrac";
            menuAyrac.Size = new Size(217, 6);
            //
            // menuCikis
            //
            menuCikis.Name = "menuCikis";
            menuCikis.Size = new Size(220, 22);
            menuCikis.Text = "Çıkış";
            menuCikis.Click += menuCikis_Click;
            //
            // lblNotlar
            //
            lblNotlar.AutoSize = true;
            lblNotlar.Location = new Point(12, 34);
            lblNotlar.Name = "lblNotlar";
            lblNotlar.Size = new Size(40, 15);
            lblNotlar.TabIndex = 1;
            lblNotlar.Text = "Notlar";
            //
            // lstNotlar
            //
            lstNotlar.FormattingEnabled = true;
            lstNotlar.ItemHeight = 15;
            lstNotlar.Location = new Point(12, 54);
            lstNotlar.Name = "lstNotlar";
            lstNotlar.Size = new Size(250, 334);
            lstNotlar.TabIndex = 2;
            lstNotlar.SelectedIndexChanged += lstNotlar_SelectedIndexChanged;
            //
            // lblBaslik
            //
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(280, 34);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(37, 15);
            lblBaslik.TabIndex = 3;
            lblBaslik.Text = "Başlık";
            //
            // txtBaslik
            //
            txtBaslik.Location = new Point(280, 54);
            txtBaslik.Name = "txtBaslik";
            txtBaslik.Size = new Size(490, 23);
            txtBaslik.TabIndex = 4;
            //
            // lblIcerik
            //
            lblIcerik.AutoSize = true;
            lblIcerik.Location = new Point(280, 88);
            lblIcerik.Name = "lblIcerik";
            lblIcerik.Size = new Size(38, 15);
            lblIcerik.TabIndex = 5;
            lblIcerik.Text = "İçerik";
            //
            // txtIcerik
            //
            txtIcerik.Location = new Point(280, 108);
            txtIcerik.Multiline = true;
            txtIcerik.Name = "txtIcerik";
            txtIcerik.ScrollBars = ScrollBars.Vertical;
            txtIcerik.Size = new Size(490, 250);
            txtIcerik.TabIndex = 6;
            //
            // lblTarih
            //
            lblTarih.AutoSize = true;
            lblTarih.ForeColor = Color.DimGray;
            lblTarih.Location = new Point(280, 368);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(200, 15);
            lblTarih.TabIndex = 7;
            lblTarih.Text = "Oluşturma: -   |   Düzenleme: -";
            //
            // btnYeni
            //
            btnYeni.Location = new Point(12, 400);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(110, 32);
            btnYeni.TabIndex = 8;
            btnYeni.Text = "Yeni Not";
            btnYeni.UseVisualStyleBackColor = true;
            btnYeni.Click += btnYeni_Click;
            //
            // btnEkle
            //
            btnEkle.Location = new Point(280, 400);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(110, 32);
            btnEkle.TabIndex = 9;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            //
            // btnGuncelle
            //
            btnGuncelle.Location = new Point(400, 400);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(110, 32);
            btnGuncelle.TabIndex = 10;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            //
            // btnSil
            //
            btnSil.Location = new Point(520, 400);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(110, 32);
            btnSil.TabIndex = 11;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            //
            // btnDisaAktar
            //
            btnDisaAktar.Location = new Point(640, 400);
            btnDisaAktar.Name = "btnDisaAktar";
            btnDisaAktar.Size = new Size(130, 32);
            btnDisaAktar.TabIndex = 12;
            btnDisaAktar.Text = ".txt Dışa Aktar";
            btnDisaAktar.UseVisualStyleBackColor = true;
            btnDisaAktar.Click += btnDisaAktar_Click;
            //
            // statusStrip1
            //
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblDurum });
            statusStrip1.Location = new Point(0, 439);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(784, 22);
            statusStrip1.TabIndex = 13;
            //
            // lblDurum
            //
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(39, 17);
            lblDurum.Text = "Hazır.";
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(statusStrip1);
            Controls.Add(btnDisaAktar);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnEkle);
            Controls.Add(btnYeni);
            Controls.Add(lblTarih);
            Controls.Add(txtIcerik);
            Controls.Add(lblIcerik);
            Controls.Add(txtBaslik);
            Controls.Add(lblBaslik);
            Controls.Add(lstNotlar);
            Controls.Add(lblNotlar);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Not Defteri";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuDosya;
        private ToolStripMenuItem menuKaydet;
        private ToolStripMenuItem menuYukle;
        private ToolStripMenuItem menuDisaAktar;
        private ToolStripSeparator menuAyrac;
        private ToolStripMenuItem menuCikis;
        private Label lblNotlar;
        private ListBox lstNotlar;
        private Label lblBaslik;
        private TextBox txtBaslik;
        private Label lblIcerik;
        private TextBox txtIcerik;
        private Label lblTarih;
        private Button btnYeni;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnDisaAktar;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblDurum;
    }
}
