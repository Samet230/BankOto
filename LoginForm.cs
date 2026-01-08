using System;
using System.Data.SqlClient;
using DevExpress.XtraEditors;

namespace BankaOto
{
    /// <summary>
    /// Giriş Formu - DevExpress Premium UI
    /// SHA256 şifre hashleme ve config-based admin doğrulama
    /// </summary>
    public partial class LoginForm : XtraForm
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            // Tema ayarları Program.cs'de yapıldı
        }

        /// <summary>
        /// Admin Giriş - Config'den okunan hash ile karşılaştırma
        /// </summary>
        private void btnAdminGiris_Click(object sender, EventArgs e)
        {
            string kAdi = txtAdminUser.Text.Trim();
            string sifre = txtAdminSifre.Text;

            // Admin bilgilerini config'den al
            var (adminUsername, adminPasswordHash) = VeritabaniBaglantisi.AdminBilgileriGetir();

            // Girilen şifreyi hashle ve karşılaştır
            if (kAdi == adminUsername && SifrelemeHelper.HashKarsilastir(sifre, adminPasswordHash))
            {
                XtraMessageBox.Show("Admin girişi başarılı!", "Bilgi", 
                    System.Windows.Forms.MessageBoxButtons.OK, 
                    System.Windows.Forms.MessageBoxIcon.Information);
                
                AdminForm adminForm = new AdminForm();
                adminForm.Show();
                this.Hide();
            }
            else
            {
                XtraMessageBox.Show("Hatalı kullanıcı adı veya şifre!", "Hata", 
                    System.Windows.Forms.MessageBoxButtons.OK, 
                    System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Müşteri Giriş - SHA256 hash ile şifre doğrulama
        /// </summary>
        private void btnGiris_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMusteriNo.Text, out int girilenNo))
            {
                XtraMessageBox.Show("Lütfen geçerli bir müşteri numarası giriniz.", "Uyarı", 
                    System.Windows.Forms.MessageBoxButtons.OK, 
                    System.Windows.Forms.MessageBoxIcon.Warning);
                return;
            }

            string girilenSifre = txtSifre.Text;
            // Şifreyi SHA256 ile hashle
            string sifreHash = SifrelemeHelper.SHA256Hash(girilenSifre);

            try
            {
                using (var baglanti = VeritabaniBaglantisi.BaglantiGetir())
                {
                    baglanti.Open();
                    
                    // Hash'lenmiş şifre ile karşılaştır
                    // Banlimi kolonu olmayabilir diye try-catch ile veya güvenli şekilde alalım
                    // Ancak AdminForm'da migration eklediğimiz için burada var varsayabiliriz.
                    // Yine de eski veritabanı sürümlerinde patlamaması için * yerine kolonları sayabiliriz veya
                    // SELECT * diyip okurken kontrol edebiliriz.
                    string sorgu = "SELECT * FROM Musteriler WHERE MusteriNo = @no AND Sifre = @sifre";
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@no", girilenNo);
                    komut.Parameters.AddWithValue("@sifre", sifreHash);

                    using (SqlDataReader oku = komut.ExecuteReader())
                    {
                        if (oku.Read())
                        {
                            // Ban durumunu kontrol et (Kolon varsa)
                            bool banlimi = false;
                            try { banlimi = oku["Banlimi"] != DBNull.Value && Convert.ToBoolean(oku["Banlimi"]); } catch { }

                            if (banlimi)
                            {
                                XtraMessageBox.Show("🚫 Hesabınız yönetim tarafından yasaklanmıştır!\n\nLütfen müşteri hizmetleri ile iletişime geçiniz.", "Hesap Banlı", 
                                    System.Windows.Forms.MessageBoxButtons.OK, 
                                    System.Windows.Forms.MessageBoxIcon.Error);
                                return;
                            }

                            bool aktifMi = Convert.ToBoolean(oku["AktifMi"]);
                            if (!aktifMi)
                            {
                                XtraMessageBox.Show("⏳ Hesabınız henüz onaylanmadı!\n\nAdmin onayı bekleniyor.\nLütfen daha sonra tekrar deneyiniz.", "Onay Bekleniyor", 
                                    System.Windows.Forms.MessageBoxButtons.OK, 
                                    System.Windows.Forms.MessageBoxIcon.Warning);
                                return;
                            }

                            string ad = oku["Ad"]?.ToString() ?? "";
                            string soyad = oku["Soyad"]?.ToString() ?? "";
                            decimal bakiye = Convert.ToDecimal(oku["Bakiye"]);
                            int musteriNo = Convert.ToInt32(oku["MusteriNo"]);

                            Musteri bulunanMusteri = new Musteri(ad, soyad, musteriNo, bakiye);
                            
                            // YENİ: Döviz Bakiyelerini Yükle
                            // Eğer kolonlar NULL ise 0 olarak al (DB'de default 0 ama yine de safe duralım)
                            bulunanMusteri.BakiyeDolar = oku["BakiyeDolar"] != DBNull.Value ? Convert.ToDecimal(oku["BakiyeDolar"]) : 0;
                            bulunanMusteri.BakiyeEuro = oku["BakiyeEuro"] != DBNull.Value ? Convert.ToDecimal(oku["BakiyeEuro"]) : 0;
                            bulunanMusteri.BakiyeAltin = oku["BakiyeAltin"] != DBNull.Value ? Convert.ToDecimal(oku["BakiyeAltin"]) : 0;
                            
                            XtraMessageBox.Show($"Hoşgeldiniz Sayın {bulunanMusteri.Ad} {bulunanMusteri.Soyad}", 
                                "Giriş Başarılı", 
                                System.Windows.Forms.MessageBoxButtons.OK, 
                                System.Windows.Forms.MessageBoxIcon.Information);

                            MusteriForm musteriForm = new MusteriForm(bulunanMusteri);
                            musteriForm.Show();
                            this.Hide();
                        }
                        else
                        {
                            XtraMessageBox.Show("Müşteri numarası veya şifre hatalı!", "Hata", 
                                System.Windows.Forms.MessageBoxButtons.OK, 
                                System.Windows.Forms.MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Giriş hatası: " + ex.Message, "Hata", 
                    System.Windows.Forms.MessageBoxButtons.OK, 
                    System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Kayıt Ol - SHA256 hash ile şifre kaydetme ve benzersiz müşteri no
        /// </summary>
        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            string ad = txtKayitAd.Text.Trim();
            string soyad = txtKayitSoyad.Text.Trim();
            string sifre = txtKayitSifre.Text;

            if (string.IsNullOrWhiteSpace(ad) || string.IsNullOrWhiteSpace(soyad) || string.IsNullOrWhiteSpace(sifre))
            {
                XtraMessageBox.Show("Lütfen tüm alanları doldurunuz.", "Uyarı", 
                    System.Windows.Forms.MessageBoxButtons.OK, 
                    System.Windows.Forms.MessageBoxIcon.Warning);
                return;
            }

            if (sifre.Length < 4)
            {
                XtraMessageBox.Show("Şifre en az 4 karakter olmalıdır.", "Uyarı", 
                    System.Windows.Forms.MessageBoxButtons.OK, 
                    System.Windows.Forms.MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var baglanti = VeritabaniBaglantisi.BaglantiGetir())
                {
                    baglanti.Open();

                    // Benzersiz müşteri numarası al (veritabanından MAX+1)
                    string noSorgu = "SELECT ISNULL(MAX(MusteriNo), 10000) + 1 FROM Musteriler";
                    SqlCommand noKomut = new SqlCommand(noSorgu, baglanti);
                    int yeniNo = Convert.ToInt32(noKomut.ExecuteScalar());

                    // Şifreyi SHA256 ile hashle
                    string sifreHash = SifrelemeHelper.SHA256Hash(sifre);

                    string sorgu = "INSERT INTO Musteriler (Ad, Soyad, MusteriNo, Bakiye, Sifre, AktifMi) VALUES (@ad, @soyad, @no, 0, @sifre, 0)";
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@ad", ad);
                    komut.Parameters.AddWithValue("@soyad", soyad);
                    komut.Parameters.AddWithValue("@no", yeniNo);
                    komut.Parameters.AddWithValue("@sifre", sifreHash);

                    komut.ExecuteNonQuery();

                    XtraMessageBox.Show($"Hesabınız oluşturuldu!\n\nMüşteri Numaranız: {yeniNo}\n\n⏳ Admin onayı bekleniyor.\nOnay verildikten sonra giriş yapabilirsiniz.", 
                        "Kayıt Başarılı - Onay Bekleniyor", 
                        System.Windows.Forms.MessageBoxButtons.OK, 
                        System.Windows.Forms.MessageBoxIcon.Information);
                    
                    // Kayıt alanlarını temizle
                    txtKayitAd.Text = "";
                    txtKayitSoyad.Text = "";
                    txtKayitSifre.Text = "";
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Kayıt hatası: " + ex.Message, "Hata", 
                    System.Windows.Forms.MessageBoxButtons.OK, 
                    System.Windows.Forms.MessageBoxIcon.Error);
            }
        }
    }
}
