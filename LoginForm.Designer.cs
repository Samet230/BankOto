using DevExpress.XtraEditors;
using DevExpress.XtraTab;
using System.Drawing;

namespace BankaOto
{
    partial class LoginForm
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

        private void InitializeComponent()
        {
            // Ana Panel
            this.panelMain = new DevExpress.XtraEditors.PanelControl();
            
            // Başlık
            this.lblTitle = new DevExpress.XtraEditors.LabelControl();
            this.lblSubtitle = new DevExpress.XtraEditors.LabelControl();
            
            // Tab kontrolü
            this.tabMain = new DevExpress.XtraTab.XtraTabControl();
            this.tabMusteri = new DevExpress.XtraTab.XtraTabPage();
            this.tabKayit = new DevExpress.XtraTab.XtraTabPage();
            
            // Müşteri giriş kontrolleri
            this.lblMusteriNo = new DevExpress.XtraEditors.LabelControl();
            this.txtMusteriNo = new DevExpress.XtraEditors.TextEdit();
            this.lblSifre = new DevExpress.XtraEditors.LabelControl();
            this.txtSifre = new DevExpress.XtraEditors.TextEdit();
            this.btnGiris = new DevExpress.XtraEditors.SimpleButton();
            
            // Kayıt kontrolleri
            this.lblKayitAd = new DevExpress.XtraEditors.LabelControl();
            this.txtKayitAd = new DevExpress.XtraEditors.TextEdit();
            this.lblKayitSoyad = new DevExpress.XtraEditors.LabelControl();
            this.txtKayitSoyad = new DevExpress.XtraEditors.TextEdit();
            this.lblKayitSifre = new DevExpress.XtraEditors.LabelControl();
            this.txtKayitSifre = new DevExpress.XtraEditors.TextEdit();
            this.btnKayitOl = new DevExpress.XtraEditors.SimpleButton();
            
            // Admin paneli
            this.grpAdmin = new DevExpress.XtraEditors.GroupControl();
            this.lblAdminUser = new DevExpress.XtraEditors.LabelControl();
            this.txtAdminUser = new DevExpress.XtraEditors.TextEdit();
            this.lblAdminSifre = new DevExpress.XtraEditors.LabelControl();
            this.txtAdminSifre = new DevExpress.XtraEditors.TextEdit();
            this.btnAdminGiris = new DevExpress.XtraEditors.SimpleButton();

            ((System.ComponentModel.ISupportInitialize)(this.panelMain)).BeginInit();
            this.panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tabMain)).BeginInit();
            this.tabMain.SuspendLayout();
            this.tabMusteri.SuspendLayout();
            this.tabKayit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpAdmin)).BeginInit();
            this.grpAdmin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtMusteriNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSifre.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtKayitAd.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtKayitSoyad.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtKayitSifre.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAdminUser.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAdminSifre.Properties)).BeginInit();
            this.SuspendLayout();

            // 
            // panelMain - Gradient arka plan
            // 
            this.panelMain.Appearance.BackColor = Color.FromArgb(25, 35, 60);
            this.panelMain.Appearance.BackColor2 = Color.FromArgb(45, 65, 115);
            this.panelMain.Appearance.Options.UseBackColor = true;
            this.panelMain.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelMain.Controls.Add(this.lblTitle);
            this.panelMain.Controls.Add(this.lblSubtitle);
            this.panelMain.Controls.Add(this.tabMain);
            this.panelMain.Controls.Add(this.grpAdmin);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new Point(0, 0);
            this.panelMain.Size = new Size(800, 600);

            // 
            // lblTitle - Ana başlık
            // 
            this.lblTitle.Appearance.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            this.lblTitle.Appearance.ForeColor = Color.White;
            this.lblTitle.Appearance.Options.UseFont = true;
            this.lblTitle.Appearance.Options.UseForeColor = true;
            this.lblTitle.Location = new Point(40, 35);
            this.lblTitle.Text = "🏦 BANKA OTOMASYON";

            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Appearance.Font = new Font("Segoe UI", 12F);
            this.lblSubtitle.Appearance.ForeColor = Color.FromArgb(180, 200, 255);
            this.lblSubtitle.Appearance.Options.UseFont = true;
            this.lblSubtitle.Appearance.Options.UseForeColor = true;
            this.lblSubtitle.Location = new Point(45, 90);
            this.lblSubtitle.Text = "Güvenli ve modern bankacılık deneyimi";

            // 
            // tabMain - Tab kontrolü
            // 
            this.tabMain.Location = new Point(40, 140);
            this.tabMain.Size = new Size(430, 400);
            this.tabMain.TabPages.AddRange(new XtraTabPage[] { this.tabMusteri, this.tabKayit });
            this.tabMain.AppearancePage.Header.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.tabMain.AppearancePage.Header.Options.UseFont = true;

            // 
            // tabMusteri - Giriş tab
            // 
            this.tabMusteri.Controls.Add(this.lblMusteriNo);
            this.tabMusteri.Controls.Add(this.txtMusteriNo);
            this.tabMusteri.Controls.Add(this.lblSifre);
            this.tabMusteri.Controls.Add(this.txtSifre);
            this.tabMusteri.Controls.Add(this.btnGiris);
            this.tabMusteri.Text = "🔑 Giriş Yap";

            // 
            // Müşteri No Label
            // 
            this.lblMusteriNo.Appearance.Font = new Font("Segoe UI", 11F);
            this.lblMusteriNo.Location = new Point(30, 40);
            this.lblMusteriNo.Text = "Müşteri Numarası";

            // 
            // txtMusteriNo
            // 
            this.txtMusteriNo.Location = new Point(30, 70);
            this.txtMusteriNo.Size = new Size(360, 36);
            this.txtMusteriNo.Properties.Appearance.Font = new Font("Segoe UI", 14F);
            this.txtMusteriNo.Properties.Appearance.Options.UseFont = true;
            this.txtMusteriNo.Properties.NullValuePrompt = "Müşteri numaranızı girin";
            this.txtMusteriNo.Properties.NullValuePromptShowForEmptyValue = true;

            // 
            // Şifre Label
            // 
            this.lblSifre.Appearance.Font = new Font("Segoe UI", 11F);
            this.lblSifre.Location = new Point(30, 120);
            this.lblSifre.Text = "Şifre";

            // 
            // txtSifre
            // 
            this.txtSifre.Location = new Point(30, 150);
            this.txtSifre.Size = new Size(360, 36);
            this.txtSifre.Properties.Appearance.Font = new Font("Segoe UI", 14F);
            this.txtSifre.Properties.Appearance.Options.UseFont = true;
            this.txtSifre.Properties.PasswordChar = '●';
            this.txtSifre.Properties.NullValuePrompt = "Şifrenizi girin";
            this.txtSifre.Properties.NullValuePromptShowForEmptyValue = true;

            // 
            // btnGiris
            // 
            this.btnGiris.Appearance.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.btnGiris.Appearance.BackColor = Color.FromArgb(46, 204, 113);
            this.btnGiris.Appearance.ForeColor = Color.White;
            this.btnGiris.Appearance.Options.UseBackColor = true;
            this.btnGiris.Appearance.Options.UseForeColor = true;
            this.btnGiris.Appearance.Options.UseFont = true;
            this.btnGiris.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnGiris.Location = new Point(30, 220);
            this.btnGiris.Size = new Size(360, 55);
            this.btnGiris.Text = "GİRİŞ YAP";
            this.btnGiris.Click += new System.EventHandler(this.btnGiris_Click);

            // 
            // tabKayit - Kayıt tab
            // 
            this.tabKayit.Controls.Add(this.lblKayitAd);
            this.tabKayit.Controls.Add(this.txtKayitAd);
            this.tabKayit.Controls.Add(this.lblKayitSoyad);
            this.tabKayit.Controls.Add(this.txtKayitSoyad);
            this.tabKayit.Controls.Add(this.lblKayitSifre);
            this.tabKayit.Controls.Add(this.txtKayitSifre);
            this.tabKayit.Controls.Add(this.btnKayitOl);
            this.tabKayit.Text = "📝 Kayıt Ol";

            // 
            // Kayıt Ad
            // 
            this.lblKayitAd.Appearance.Font = new Font("Segoe UI", 10F);
            this.lblKayitAd.Location = new Point(30, 25);
            this.lblKayitAd.Text = "Ad";

            this.txtKayitAd.Location = new Point(30, 50);
            this.txtKayitAd.Size = new Size(360, 32);
            this.txtKayitAd.Properties.Appearance.Font = new Font("Segoe UI", 12F);
            this.txtKayitAd.Properties.Appearance.Options.UseFont = true;
            this.txtKayitAd.Properties.NullValuePrompt = "Adınız";
            this.txtKayitAd.Properties.NullValuePromptShowForEmptyValue = true;

            // 
            // Kayıt Soyad
            // 
            this.lblKayitSoyad.Appearance.Font = new Font("Segoe UI", 10F);
            this.lblKayitSoyad.Location = new Point(30, 90);
            this.lblKayitSoyad.Text = "Soyad";

            this.txtKayitSoyad.Location = new Point(30, 115);
            this.txtKayitSoyad.Size = new Size(360, 32);
            this.txtKayitSoyad.Properties.Appearance.Font = new Font("Segoe UI", 12F);
            this.txtKayitSoyad.Properties.Appearance.Options.UseFont = true;
            this.txtKayitSoyad.Properties.NullValuePrompt = "Soyadınız";
            this.txtKayitSoyad.Properties.NullValuePromptShowForEmptyValue = true;

            // 
            // Kayıt Şifre
            // 
            this.lblKayitSifre.Appearance.Font = new Font("Segoe UI", 10F);
            this.lblKayitSifre.Location = new Point(30, 155);
            this.lblKayitSifre.Text = "Şifre";

            this.txtKayitSifre.Location = new Point(30, 180);
            this.txtKayitSifre.Size = new Size(360, 32);
            this.txtKayitSifre.Properties.Appearance.Font = new Font("Segoe UI", 12F);
            this.txtKayitSifre.Properties.Appearance.Options.UseFont = true;
            this.txtKayitSifre.Properties.PasswordChar = '●';
            this.txtKayitSifre.Properties.NullValuePrompt = "Şifreniz (en az 4 karakter)";
            this.txtKayitSifre.Properties.NullValuePromptShowForEmptyValue = true;

            // 
            // btnKayitOl
            // 
            this.btnKayitOl.Appearance.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.btnKayitOl.Appearance.BackColor = Color.FromArgb(52, 152, 219);
            this.btnKayitOl.Appearance.ForeColor = Color.White;
            this.btnKayitOl.Appearance.Options.UseBackColor = true;
            this.btnKayitOl.Appearance.Options.UseForeColor = true;
            this.btnKayitOl.Appearance.Options.UseFont = true;
            this.btnKayitOl.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnKayitOl.Location = new Point(30, 240);
            this.btnKayitOl.Size = new Size(360, 50);
            this.btnKayitOl.Text = "HESAP OLUŞTUR";
            this.btnKayitOl.Click += new System.EventHandler(this.btnKayitOl_Click);

            // 
            // grpAdmin - Yönetici Paneli
            // 
            this.grpAdmin.Appearance.BackColor = Color.FromArgb(40, 50, 85);
            this.grpAdmin.Appearance.ForeColor = Color.White;
            this.grpAdmin.Appearance.Options.UseBackColor = true;
            this.grpAdmin.Appearance.Options.UseForeColor = true;
            this.grpAdmin.AppearanceCaption.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.grpAdmin.AppearanceCaption.ForeColor = Color.FromArgb(155, 89, 182);
            this.grpAdmin.AppearanceCaption.Options.UseFont = true;
            this.grpAdmin.AppearanceCaption.Options.UseForeColor = true;
            this.grpAdmin.Controls.Add(this.lblAdminUser);
            this.grpAdmin.Controls.Add(this.txtAdminUser);
            this.grpAdmin.Controls.Add(this.lblAdminSifre);
            this.grpAdmin.Controls.Add(this.txtAdminSifre);
            this.grpAdmin.Controls.Add(this.btnAdminGiris);
            this.grpAdmin.Location = new Point(500, 140);
            this.grpAdmin.Size = new Size(270, 280);
            this.grpAdmin.Text = "⚙️ Yönetici Paneli";

            // 
            // Admin User
            // 
            this.lblAdminUser.Appearance.Font = new Font("Segoe UI", 10F);
            this.lblAdminUser.Appearance.ForeColor = Color.FromArgb(200, 200, 220);
            this.lblAdminUser.Appearance.Options.UseFont = true;
            this.lblAdminUser.Appearance.Options.UseForeColor = true;
            this.lblAdminUser.Location = new Point(20, 40);
            this.lblAdminUser.Text = "Kullanıcı Adı";

            this.txtAdminUser.Location = new Point(20, 65);
            this.txtAdminUser.Size = new Size(225, 32);
            this.txtAdminUser.Properties.Appearance.Font = new Font("Segoe UI", 11F);
            this.txtAdminUser.Properties.Appearance.Options.UseFont = true;
            this.txtAdminUser.Properties.NullValuePrompt = "admin";
            this.txtAdminUser.Properties.NullValuePromptShowForEmptyValue = true;

            // 
            // Admin Şifre
            // 
            this.lblAdminSifre.Appearance.Font = new Font("Segoe UI", 10F);
            this.lblAdminSifre.Appearance.ForeColor = Color.FromArgb(200, 200, 220);
            this.lblAdminSifre.Appearance.Options.UseFont = true;
            this.lblAdminSifre.Appearance.Options.UseForeColor = true;
            this.lblAdminSifre.Location = new Point(20, 110);
            this.lblAdminSifre.Text = "Şifre";

            this.txtAdminSifre.Location = new Point(20, 135);
            this.txtAdminSifre.Size = new Size(225, 32);
            this.txtAdminSifre.Properties.Appearance.Font = new Font("Segoe UI", 11F);
            this.txtAdminSifre.Properties.Appearance.Options.UseFont = true;
            this.txtAdminSifre.Properties.PasswordChar = '●';

            // 
            // btnAdminGiris
            // 
            this.btnAdminGiris.Appearance.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnAdminGiris.Appearance.BackColor = Color.FromArgb(155, 89, 182);
            this.btnAdminGiris.Appearance.ForeColor = Color.White;
            this.btnAdminGiris.Appearance.Options.UseBackColor = true;
            this.btnAdminGiris.Appearance.Options.UseForeColor = true;
            this.btnAdminGiris.Appearance.Options.UseFont = true;
            this.btnAdminGiris.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnAdminGiris.Location = new Point(20, 195);
            this.btnAdminGiris.Size = new Size(225, 50);
            this.btnAdminGiris.Text = "YÖNETİCİ GİRİŞİ";
            this.btnAdminGiris.Click += new System.EventHandler(this.btnAdminGiris_Click);

            // 
            // LoginForm
            // 
            this.ClientSize = new Size(800, 600);
            this.Controls.Add(this.panelMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Banka Otomasyonu - Giriş";
            this.Load += new System.EventHandler(this.LoginForm_Load);

            ((System.ComponentModel.ISupportInitialize)(this.panelMain)).EndInit();
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tabMain)).EndInit();
            this.tabMain.ResumeLayout(false);
            this.tabMusteri.ResumeLayout(false);
            this.tabMusteri.PerformLayout();
            this.tabKayit.ResumeLayout(false);
            this.tabKayit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpAdmin)).EndInit();
            this.grpAdmin.ResumeLayout(false);
            this.grpAdmin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtMusteriNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSifre.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtKayitAd.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtKayitSoyad.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtKayitSifre.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAdminUser.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAdminSifre.Properties)).EndInit();
            this.ResumeLayout(false);
        }

        // Ana panel
        private DevExpress.XtraEditors.PanelControl panelMain;
        
        // Başlık
        private DevExpress.XtraEditors.LabelControl lblTitle;
        private DevExpress.XtraEditors.LabelControl lblSubtitle;
        
        // Tab kontrolleri
        private DevExpress.XtraTab.XtraTabControl tabMain;
        private DevExpress.XtraTab.XtraTabPage tabMusteri;
        private DevExpress.XtraTab.XtraTabPage tabKayit;
        
        // Müşteri giriş
        private DevExpress.XtraEditors.LabelControl lblMusteriNo;
        private DevExpress.XtraEditors.TextEdit txtMusteriNo;
        private DevExpress.XtraEditors.LabelControl lblSifre;
        private DevExpress.XtraEditors.TextEdit txtSifre;
        private DevExpress.XtraEditors.SimpleButton btnGiris;
        
        // Kayıt
        private DevExpress.XtraEditors.LabelControl lblKayitAd;
        private DevExpress.XtraEditors.TextEdit txtKayitAd;
        private DevExpress.XtraEditors.LabelControl lblKayitSoyad;
        private DevExpress.XtraEditors.TextEdit txtKayitSoyad;
        private DevExpress.XtraEditors.LabelControl lblKayitSifre;
        private DevExpress.XtraEditors.TextEdit txtKayitSifre;
        private DevExpress.XtraEditors.SimpleButton btnKayitOl;
        
        // Admin
        private DevExpress.XtraEditors.GroupControl grpAdmin;
        private DevExpress.XtraEditors.LabelControl lblAdminUser;
        private DevExpress.XtraEditors.TextEdit txtAdminUser;
        private DevExpress.XtraEditors.LabelControl lblAdminSifre;
        private DevExpress.XtraEditors.TextEdit txtAdminSifre;
        private DevExpress.XtraEditors.SimpleButton btnAdminGiris;
    }
}
