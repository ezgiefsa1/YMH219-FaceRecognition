namespace YMH219_FaceRecognition
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlDurum = new System.Windows.Forms.Panel();
            this.lblDurum = new System.Windows.Forms.Label();
            this.picGoruntu = new System.Windows.Forms.PictureBox();
            this.lblBilgi = new System.Windows.Forms.Label();
            this.grpKaynak = new System.Windows.Forms.GroupBox();
            this.btnKameraBaslat = new System.Windows.Forms.Button();
            this.btnKameraDurdur = new System.Windows.Forms.Button();
            this.btnGoruntuSec = new System.Windows.Forms.Button();
            this.chkAyna = new System.Windows.Forms.CheckBox();
            this.grpEgitim = new System.Windows.Forms.GroupBox();
            this.lblEtiket = new System.Windows.Forms.Label();
            this.txtEtiket = new System.Windows.Forms.TextBox();
            this.btnOrnekEkle = new System.Windows.Forms.Button();
            this.btnModeliEgit = new System.Windows.Forms.Button();
            this.lstEtiketler = new System.Windows.Forms.ListBox();
            this.btnEtiketSil = new System.Windows.Forms.Button();
            this.btnKlasoruAc = new System.Windows.Forms.Button();
            this.grpSonuc = new System.Windows.Forms.GroupBox();
            this.lblTahminBaslik = new System.Windows.Forms.Label();
            this.lblTahmin = new System.Windows.Forms.Label();
            this.lblGuven = new System.Windows.Forms.Label();
            this.lblYuzSayisi = new System.Windows.Forms.Label();
            this.lblEsik = new System.Windows.Forms.Label();
            this.nudEsik = new System.Windows.Forms.NumericUpDown();
            this.btnYuzleriKaydet = new System.Windows.Forms.Button();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblModelDurumu = new System.Windows.Forms.ToolStripStatusLabel();
            this.kameraTimer = new System.Windows.Forms.Timer(this.components);
            this.pnlDurum.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picGoruntu)).BeginInit();
            this.grpKaynak.SuspendLayout();
            this.grpEgitim.SuspendLayout();
            this.grpSonuc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudEsik)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlDurum
            // 
            this.pnlDurum.BackColor = System.Drawing.Color.DimGray;
            this.pnlDurum.Controls.Add(this.lblDurum);
            this.pnlDurum.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDurum.Location = new System.Drawing.Point(0, 0);
            this.pnlDurum.Name = "pnlDurum";
            this.pnlDurum.Size = new System.Drawing.Size(1024, 36);
            this.pnlDurum.TabIndex = 0;
            // 
            // lblDurum
            // 
            this.lblDurum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDurum.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblDurum.ForeColor = System.Drawing.Color.White;
            this.lblDurum.Location = new System.Drawing.Point(0, 0);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblDurum.Size = new System.Drawing.Size(1024, 36);
            this.lblDurum.TabIndex = 0;
            this.lblDurum.Text = "Hazır";
            this.lblDurum.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // picGoruntu
            // 
            this.picGoruntu.BackColor = System.Drawing.Color.Black;
            this.picGoruntu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picGoruntu.Location = new System.Drawing.Point(12, 48);
            this.picGoruntu.Name = "picGoruntu";
            this.picGoruntu.Size = new System.Drawing.Size(640, 480);
            this.picGoruntu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picGoruntu.TabIndex = 1;
            this.picGoruntu.TabStop = false;
            // 
            // lblBilgi
            // 
            this.lblBilgi.ForeColor = System.Drawing.Color.DimGray;
            this.lblBilgi.Location = new System.Drawing.Point(12, 536);
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Size = new System.Drawing.Size(640, 40);
            this.lblBilgi.TabIndex = 2;
            this.lblBilgi.Text = "Kamera Başlat veya Görüntü Seç ile başlayın. Tanıma için önce etiket yazıp birkaç örnek ekleyin, sonra Modeli Eğit\'e basın.";
            // 
            // grpKaynak
            // 
            this.grpKaynak.Controls.Add(this.btnKameraBaslat);
            this.grpKaynak.Controls.Add(this.btnKameraDurdur);
            this.grpKaynak.Controls.Add(this.btnGoruntuSec);
            this.grpKaynak.Controls.Add(this.chkAyna);
            this.grpKaynak.Location = new System.Drawing.Point(668, 48);
            this.grpKaynak.Name = "grpKaynak";
            this.grpKaynak.Size = new System.Drawing.Size(340, 110);
            this.grpKaynak.TabIndex = 3;
            this.grpKaynak.TabStop = false;
            this.grpKaynak.Text = "Görüntü Kaynağı";
            // 
            // btnKameraBaslat
            // 
            this.btnKameraBaslat.Location = new System.Drawing.Point(12, 24);
            this.btnKameraBaslat.Name = "btnKameraBaslat";
            this.btnKameraBaslat.Size = new System.Drawing.Size(100, 48);
            this.btnKameraBaslat.TabIndex = 0;
            this.btnKameraBaslat.Text = "Kamera Başlat";
            this.btnKameraBaslat.UseVisualStyleBackColor = true;
            this.btnKameraBaslat.Click += new System.EventHandler(this.btnKameraBaslat_Click);
            // 
            // btnKameraDurdur
            // 
            this.btnKameraDurdur.Enabled = false;
            this.btnKameraDurdur.Location = new System.Drawing.Point(120, 24);
            this.btnKameraDurdur.Name = "btnKameraDurdur";
            this.btnKameraDurdur.Size = new System.Drawing.Size(100, 48);
            this.btnKameraDurdur.TabIndex = 1;
            this.btnKameraDurdur.Text = "Kamera Durdur";
            this.btnKameraDurdur.UseVisualStyleBackColor = true;
            this.btnKameraDurdur.Click += new System.EventHandler(this.btnKameraDurdur_Click);
            // 
            // btnGoruntuSec
            // 
            this.btnGoruntuSec.Location = new System.Drawing.Point(228, 24);
            this.btnGoruntuSec.Name = "btnGoruntuSec";
            this.btnGoruntuSec.Size = new System.Drawing.Size(100, 48);
            this.btnGoruntuSec.TabIndex = 2;
            this.btnGoruntuSec.Text = "Görüntü Seç";
            this.btnGoruntuSec.UseVisualStyleBackColor = true;
            this.btnGoruntuSec.Click += new System.EventHandler(this.btnGoruntuSec_Click);
            // 
            // chkAyna
            // 
            this.chkAyna.AutoSize = true;
            this.chkAyna.Checked = true;
            this.chkAyna.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAyna.Location = new System.Drawing.Point(12, 80);
            this.chkAyna.Name = "chkAyna";
            this.chkAyna.Size = new System.Drawing.Size(170, 17);
            this.chkAyna.TabIndex = 3;
            this.chkAyna.Text = "Kamerayı ayna gibi göster";
            this.chkAyna.UseVisualStyleBackColor = true;
            // 
            // grpEgitim
            // 
            this.grpEgitim.Controls.Add(this.lblEtiket);
            this.grpEgitim.Controls.Add(this.txtEtiket);
            this.grpEgitim.Controls.Add(this.btnOrnekEkle);
            this.grpEgitim.Controls.Add(this.btnModeliEgit);
            this.grpEgitim.Controls.Add(this.lstEtiketler);
            this.grpEgitim.Controls.Add(this.btnEtiketSil);
            this.grpEgitim.Controls.Add(this.btnKlasoruAc);
            this.grpEgitim.Location = new System.Drawing.Point(668, 164);
            this.grpEgitim.Name = "grpEgitim";
            this.grpEgitim.Size = new System.Drawing.Size(340, 248);
            this.grpEgitim.TabIndex = 4;
            this.grpEgitim.TabStop = false;
            this.grpEgitim.Text = "Eğitim (Örnek Ekleme)";
            // 
            // lblEtiket
            // 
            this.lblEtiket.AutoSize = true;
            this.lblEtiket.Location = new System.Drawing.Point(12, 27);
            this.lblEtiket.Name = "lblEtiket";
            this.lblEtiket.Size = new System.Drawing.Size(95, 13);
            this.lblEtiket.TabIndex = 0;
            this.lblEtiket.Text = "Etiket (kişi adı):";
            // 
            // txtEtiket
            // 
            this.txtEtiket.Location = new System.Drawing.Point(120, 24);
            this.txtEtiket.MaxLength = 30;
            this.txtEtiket.Name = "txtEtiket";
            this.txtEtiket.Size = new System.Drawing.Size(208, 20);
            this.txtEtiket.TabIndex = 1;
            // 
            // btnOrnekEkle
            // 
            this.btnOrnekEkle.Location = new System.Drawing.Point(12, 54);
            this.btnOrnekEkle.Name = "btnOrnekEkle";
            this.btnOrnekEkle.Size = new System.Drawing.Size(152, 34);
            this.btnOrnekEkle.TabIndex = 2;
            this.btnOrnekEkle.Text = "Örnek Ekle";
            this.btnOrnekEkle.UseVisualStyleBackColor = true;
            this.btnOrnekEkle.Click += new System.EventHandler(this.btnOrnekEkle_Click);
            // 
            // btnModeliEgit
            // 
            this.btnModeliEgit.Location = new System.Drawing.Point(176, 54);
            this.btnModeliEgit.Name = "btnModeliEgit";
            this.btnModeliEgit.Size = new System.Drawing.Size(152, 34);
            this.btnModeliEgit.TabIndex = 3;
            this.btnModeliEgit.Text = "Modeli Eğit";
            this.btnModeliEgit.UseVisualStyleBackColor = true;
            this.btnModeliEgit.Click += new System.EventHandler(this.btnModeliEgit_Click);
            // 
            // lstEtiketler
            // 
            this.lstEtiketler.FormattingEnabled = true;
            this.lstEtiketler.Location = new System.Drawing.Point(12, 96);
            this.lstEtiketler.Name = "lstEtiketler";
            this.lstEtiketler.Size = new System.Drawing.Size(316, 95);
            this.lstEtiketler.TabIndex = 4;
            this.lstEtiketler.SelectedIndexChanged += new System.EventHandler(this.lstEtiketler_SelectedIndexChanged);
            // 
            // btnEtiketSil
            // 
            this.btnEtiketSil.Location = new System.Drawing.Point(12, 202);
            this.btnEtiketSil.Name = "btnEtiketSil";
            this.btnEtiketSil.Size = new System.Drawing.Size(152, 32);
            this.btnEtiketSil.TabIndex = 5;
            this.btnEtiketSil.Text = "Seçili Etiketi Sil";
            this.btnEtiketSil.UseVisualStyleBackColor = true;
            this.btnEtiketSil.Click += new System.EventHandler(this.btnEtiketSil_Click);
            // 
            // btnKlasoruAc
            // 
            this.btnKlasoruAc.Location = new System.Drawing.Point(176, 202);
            this.btnKlasoruAc.Name = "btnKlasoruAc";
            this.btnKlasoruAc.Size = new System.Drawing.Size(152, 32);
            this.btnKlasoruAc.TabIndex = 6;
            this.btnKlasoruAc.Text = "Örnek Klasörünü Aç";
            this.btnKlasoruAc.UseVisualStyleBackColor = true;
            this.btnKlasoruAc.Click += new System.EventHandler(this.btnKlasoruAc_Click);
            // 
            // grpSonuc
            // 
            this.grpSonuc.Controls.Add(this.lblTahminBaslik);
            this.grpSonuc.Controls.Add(this.lblTahmin);
            this.grpSonuc.Controls.Add(this.lblGuven);
            this.grpSonuc.Controls.Add(this.lblYuzSayisi);
            this.grpSonuc.Controls.Add(this.lblEsik);
            this.grpSonuc.Controls.Add(this.nudEsik);
            this.grpSonuc.Controls.Add(this.btnYuzleriKaydet);
            this.grpSonuc.Location = new System.Drawing.Point(668, 418);
            this.grpSonuc.Name = "grpSonuc";
            this.grpSonuc.Size = new System.Drawing.Size(340, 158);
            this.grpSonuc.TabIndex = 5;
            this.grpSonuc.TabStop = false;
            this.grpSonuc.Text = "Sonuç";
            // 
            // lblTahminBaslik
            // 
            this.lblTahminBaslik.AutoSize = true;
            this.lblTahminBaslik.Location = new System.Drawing.Point(12, 30);
            this.lblTahminBaslik.Name = "lblTahminBaslik";
            this.lblTahminBaslik.Size = new System.Drawing.Size(46, 13);
            this.lblTahminBaslik.TabIndex = 0;
            this.lblTahminBaslik.Text = "Tahmin:";
            // 
            // lblTahmin
            // 
            this.lblTahmin.AutoSize = true;
            this.lblTahmin.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTahmin.Location = new System.Drawing.Point(70, 22);
            this.lblTahmin.Name = "lblTahmin";
            this.lblTahmin.Size = new System.Drawing.Size(20, 25);
            this.lblTahmin.TabIndex = 1;
            this.lblTahmin.Text = "-";
            // 
            // lblGuven
            // 
            this.lblGuven.AutoSize = true;
            this.lblGuven.Location = new System.Drawing.Point(12, 60);
            this.lblGuven.Name = "lblGuven";
            this.lblGuven.Size = new System.Drawing.Size(50, 13);
            this.lblGuven.TabIndex = 2;
            this.lblGuven.Text = "Güven: -";
            // 
            // lblYuzSayisi
            // 
            this.lblYuzSayisi.AutoSize = true;
            this.lblYuzSayisi.Location = new System.Drawing.Point(12, 84);
            this.lblYuzSayisi.Name = "lblYuzSayisi";
            this.lblYuzSayisi.Size = new System.Drawing.Size(95, 13);
            this.lblYuzSayisi.TabIndex = 3;
            this.lblYuzSayisi.Text = "Algılanan yüz: 0";
            // 
            // lblEsik
            // 
            this.lblEsik.AutoSize = true;
            this.lblEsik.Location = new System.Drawing.Point(12, 120);
            this.lblEsik.Name = "lblEsik";
            this.lblEsik.Size = new System.Drawing.Size(82, 13);
            this.lblEsik.TabIndex = 4;
            this.lblEsik.Text = "Eşik (mesafe):";
            // 
            // nudEsik
            // 
            this.nudEsik.Location = new System.Drawing.Point(100, 117);
            this.nudEsik.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            this.nudEsik.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            this.nudEsik.Name = "nudEsik";
            this.nudEsik.Size = new System.Drawing.Size(70, 20);
            this.nudEsik.TabIndex = 5;
            this.nudEsik.Value = new decimal(new int[] { 80, 0, 0, 0 });
            this.nudEsik.ValueChanged += new System.EventHandler(this.nudEsik_ValueChanged);
            // 
            // btnYuzleriKaydet
            // 
            this.btnYuzleriKaydet.Location = new System.Drawing.Point(188, 112);
            this.btnYuzleriKaydet.Name = "btnYuzleriKaydet";
            this.btnYuzleriKaydet.Size = new System.Drawing.Size(140, 30);
            this.btnYuzleriKaydet.TabIndex = 6;
            this.btnYuzleriKaydet.Text = "Algılanan Yüzleri Kaydet";
            this.btnYuzleriKaydet.UseVisualStyleBackColor = true;
            this.btnYuzleriKaydet.Click += new System.EventHandler(this.btnYuzleriKaydet_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblModelDurumu});
            this.statusStrip1.Location = new System.Drawing.Point(0, 588);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1024, 22);
            this.statusStrip1.TabIndex = 6;
            // 
            // lblModelDurumu
            // 
            this.lblModelDurumu.Name = "lblModelDurumu";
            this.lblModelDurumu.Size = new System.Drawing.Size(120, 17);
            this.lblModelDurumu.Text = "Model: eğitilmedi";
            // 
            // kameraTimer
            // 
            this.kameraTimer.Interval = 33;
            this.kameraTimer.Tick += new System.EventHandler(this.kameraTimer_Tick);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 610);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.grpSonuc);
            this.Controls.Add(this.grpEgitim);
            this.Controls.Add(this.grpKaynak);
            this.Controls.Add(this.lblBilgi);
            this.Controls.Add(this.picGoruntu);
            this.Controls.Add(this.pnlDurum);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "YMH219 - OpenCV ile Yüz Algılama ve Tanıma";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.pnlDurum.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picGoruntu)).EndInit();
            this.grpKaynak.ResumeLayout(false);
            this.grpKaynak.PerformLayout();
            this.grpEgitim.ResumeLayout(false);
            this.grpEgitim.PerformLayout();
            this.grpSonuc.ResumeLayout(false);
            this.grpSonuc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudEsik)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlDurum;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.PictureBox picGoruntu;
        private System.Windows.Forms.Label lblBilgi;
        private System.Windows.Forms.GroupBox grpKaynak;
        private System.Windows.Forms.Button btnKameraBaslat;
        private System.Windows.Forms.Button btnKameraDurdur;
        private System.Windows.Forms.Button btnGoruntuSec;
        private System.Windows.Forms.CheckBox chkAyna;
        private System.Windows.Forms.GroupBox grpEgitim;
        private System.Windows.Forms.Label lblEtiket;
        private System.Windows.Forms.TextBox txtEtiket;
        private System.Windows.Forms.Button btnOrnekEkle;
        private System.Windows.Forms.Button btnModeliEgit;
        private System.Windows.Forms.ListBox lstEtiketler;
        private System.Windows.Forms.Button btnEtiketSil;
        private System.Windows.Forms.Button btnKlasoruAc;
        private System.Windows.Forms.GroupBox grpSonuc;
        private System.Windows.Forms.Label lblTahminBaslik;
        private System.Windows.Forms.Label lblTahmin;
        private System.Windows.Forms.Label lblGuven;
        private System.Windows.Forms.Label lblYuzSayisi;
        private System.Windows.Forms.Label lblEsik;
        private System.Windows.Forms.NumericUpDown nudEsik;
        private System.Windows.Forms.Button btnYuzleriKaydet;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblModelDurumu;
        private System.Windows.Forms.Timer kameraTimer;
    }
}
