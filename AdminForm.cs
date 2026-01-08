using System;
using System.Data;
using System.Data.SqlClient;
using DevExpress.XtraEditors;

namespace BankaOto
{
    // DevExpress XtraForm kullanılarak modernize edildi
    public partial class AdminForm : XtraForm
    {
        // Tab Kontrolleri
        private DevExpress.XtraTab.XtraTabControl tabControl;
        private DevExpress.XtraTab.XtraTabPage tabMusteriler;
        private DevExpress.XtraTab.XtraTabPage tabKartTalepleri;

        // Kart Onay Kontrolleri
        private DevExpress.XtraGrid.GridControl gridKartBasvuru;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewKartBasvuru;
        private DevExpress.XtraEditors.SimpleButton btnKartOnayla;
        private DevExpress.XtraEditors.SimpleButton btnKartReddet;

        public AdminForm()
        {
            InitializeComponent();
        }

        // Form yüklendiğinde listeyi güncelle
        private void AdminForm_Load(object sender, EventArgs e)
        {
            VeritabaniGuncelle();
            TabYapisinıOlustur();
            ListeyiGuncelle();
            KartTalepleriSekmesiniHazirla();
            KartBasvurulariniYukle();
        }

        // Veritabanına Banlimi kolonunu ekler (Eğer yoksa)
        private void VeritabaniGuncelle()
        {
            try
            {
                using (var baglanti = VeritabaniBaglantisi.BaglantiGetir())
                {
                    baglanti.Open();
                    // Banlimi kolonu var mı kontrol et, yoksa ekle
                    string kontrolSorgu = "IF NOT EXISTS(SELECT * FROM sys.columns WHERE Name = N'Banlimi' AND Object_ID = Object_ID(N'Musteriler')) BEGIN ALTER TABLE Musteriler ADD Banlimi bit NOT NULL DEFAULT 0 END";
                    SqlCommand komut = new SqlCommand(kontrolSorgu, baglanti);
                    komut.ExecuteNonQuery();
                }
            }
            catch { /* Hata olursa yoksay (Zaten varsa veya yetki yoksa) */ }
        }

        // GridControl'ü temizleyip güncel müşteri listesini yükler
        private void ListeyiGuncelle()
        {
            try
            {
                using (var baglanti = VeritabaniBaglantisi.BaglantiGetir())
                {
                    baglanti.Open();
                    string sorgu = @"
                        SELECT MusteriNo, Ad, Soyad, Bakiye, 
                        CASE 
                            WHEN Banlimi = 1 THEN 'Banlı' 
                            WHEN AktifMi = 1 THEN 'Aktif' 
                            ELSE 'Onay Bekliyor' 
                        END AS Durum 
                        FROM Musteriler 
                        ORDER BY Banlimi DESC, AktifMi ASC, MusteriNo DESC";
                    
                    SqlDataAdapter adapter = new SqlDataAdapter(sorgu, baglanti);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    
                    gridMusteriler.DataSource = dt;
                    gridViewMusteriler.BestFitColumns();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Liste hatası: " + ex.Message + "\nSütun eksik olabilir, lütfen uygulamayı yeniden başlatın.", "Hata", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        // Yeni Müşteri Ekleme Butonu - SHA256 şifre hashleme ile
        private void btnEkle_Click(object sender, EventArgs e)
        {
            string ad = txtYeniAd.Text.Trim();
            string soyad = txtYeniSoyad.Text.Trim();
            
            if (string.IsNullOrWhiteSpace(ad) || string.IsNullOrWhiteSpace(soyad))
            {
                XtraMessageBox.Show("Lütfen ad ve soyad giriniz.", "Uyarı", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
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

                    // Varsayılan şifre '1234' - SHA256 ile hashlenmiş
                    string varsayilanSifreHash = SifrelemeHelper.SHA256Hash("1234");

                    // Yeni müşteri 0 bakiye ile başlar, Banlimi default 0
                    string sorgu = "INSERT INTO Musteriler (Ad, Soyad, MusteriNo, Bakiye, Sifre, AktifMi, Banlimi) VALUES (@ad, @soyad, @no, 0, @sifre, 1, 0)";
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@ad", ad);
                    komut.Parameters.AddWithValue("@soyad", soyad);
                    komut.Parameters.AddWithValue("@no", yeniNo);
                    komut.Parameters.AddWithValue("@sifre", varsayilanSifreHash);

                    komut.ExecuteNonQuery();
                    
                    XtraMessageBox.Show($"Müşteri eklendi!\n\nMüşteri No: {yeniNo}\nVarsayılan Şifre: 1234", "Başarılı", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
                    txtYeniAd.Text = "";
                    txtYeniSoyad.Text = "";
                    ListeyiGuncelle();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Ekleme hatası: " + ex.Message, "Hata", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        // Listeyi yenileme butonu
        private void btnYenile_Click(object sender, EventArgs e)
        {
            ListeyiGuncelle();
        }

        // Çıkış butonu
        private void btnCikis_Click(object sender, EventArgs e)
        {
            var result = XtraMessageBox.Show("Yönetici panelinden çıkmak istiyor musunuz?", "Çıkış", 
                System.Windows.Forms.MessageBoxButtons.YesNo, System.Windows.Forms.MessageBoxIcon.Question);
            
            if (result == System.Windows.Forms.DialogResult.Yes)
            {
                var loginForm = new LoginForm();
                loginForm.Show();
                this.Close();
            }
        }

        // Banlama İşlemi
        private void btnBanla_Click(object sender, EventArgs e)
        {
            DurumDegistir(false);
        }

        // Ban Kaldırma İşlemi
        private void btnBanKaldir_Click(object sender, EventArgs e)
        {
            DurumDegistir(true);
        }

        // Hesap Kabul - Sadece onay bekleyen hesaplar için
        private void btnHesapKabul_Click(object sender, EventArgs e)
        {
            if (gridViewMusteriler.FocusedRowHandle < 0)
            {
                XtraMessageBox.Show("Lütfen listeden bir müşteri seçiniz.", "Uyarı", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                return;
            }

            object durumObj = gridViewMusteriler.GetFocusedRowCellValue("Durum");
            string durum = durumObj?.ToString() ?? "";

            if (!durum.Contains("Bekliyor"))
            {
                XtraMessageBox.Show("Bu buton sadece onay bekleyen hesaplar için kullanılabilir.", "Uyarı", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                return;
            }

            object musteriNoObj = gridViewMusteriler.GetFocusedRowCellValue("MusteriNo");
            object adObj = gridViewMusteriler.GetFocusedRowCellValue("Ad");
            object soyadObj = gridViewMusteriler.GetFocusedRowCellValue("Soyad");
            
            int musteriNo = Convert.ToInt32(musteriNoObj);
            string adSoyad = $"{adObj} {soyadObj}";

            var sonuc = XtraMessageBox.Show(
                $"Müşteri: {adSoyad} (No: {musteriNo})\n\nBu hesabı onaylamak istiyor musunuz?",
                "Hesap Onayı",
                System.Windows.Forms.MessageBoxButtons.YesNo,
                System.Windows.Forms.MessageBoxIcon.Question);

            if (sonuc == System.Windows.Forms.DialogResult.Yes)
            {
                HesabiOnayla(musteriNo);
            }
        }

        private void DurumDegistir(bool aktifYap)
        {
            // GridView'den seçili satırı al
            if (gridViewMusteriler.FocusedRowHandle < 0)
            {
                XtraMessageBox.Show("Lütfen listeden bir müşteri seçiniz.", "Uyarı", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                return;
            }

            // Seçili satırdan bilgileri al
            object musteriNoObj = gridViewMusteriler.GetFocusedRowCellValue("MusteriNo");
            object adObj = gridViewMusteriler.GetFocusedRowCellValue("Ad");
            object soyadObj = gridViewMusteriler.GetFocusedRowCellValue("Soyad");
            object durumObj = gridViewMusteriler.GetFocusedRowCellValue("Durum");
            if (musteriNoObj == null) return;

            int musteriNo = Convert.ToInt32(musteriNoObj);
            string adSoyad = $"{adObj} {soyadObj}";
            string mevcutDurum = durumObj?.ToString() ?? "";

            // Onay bekleyen hesap için onay/red sorusu
            if (mevcutDurum.Contains("Bekliyor"))
            {
                var sonuc = XtraMessageBox.Show(
                    $"Müşteri: {adSoyad} (No: {musteriNo})\n\nBu hesabı onaylıyor musunuz?",
                    "Hesap Onayı",
                    System.Windows.Forms.MessageBoxButtons.YesNoCancel,
                    System.Windows.Forms.MessageBoxIcon.Question);

                if (sonuc == System.Windows.Forms.DialogResult.Yes)
                {
                    // Onayla - AktifMi = 1, Banlimi = 0
                    HesabiOnayla(musteriNo);
                }
                else if (sonuc == System.Windows.Forms.DialogResult.No)
                {
                    // Reddet ve Sil
                    var silOnay = XtraMessageBox.Show(
                        $"⚠️ {adSoyad} hesabını SİLMEK istediğinize emin misiniz?\n\nBu işlem geri alınamaz!",
                        "Hesap Silme Onayı",
                        System.Windows.Forms.MessageBoxButtons.YesNo,
                        System.Windows.Forms.MessageBoxIcon.Warning);

                    if (silOnay == System.Windows.Forms.DialogResult.Yes)
                    {
                        HesabiSil(musteriNo);
                    }
                }
            }
            else
            {
                // Aktif/Banlı hesap için onay sorusu
                // aktifYap = true (Ban Kaldır) veya false (Banla)
                // Banlanacaksa: Banlimi=1, AktifMi=1 (Giriş yapamaz ama hesap aktif)
                // Ban kalkacaksa: Banlimi=0, AktifMi=1
                
                string soruMesaji = aktifYap 
                    ? $"Müşteri: {adSoyad} (No: {musteriNo})\n\nHesap banı kaldırılsın mı?"
                    : $"Müşteri: {adSoyad} (No: {musteriNo})\n\nHesap askıya alınsın (Banlansın) mı?";
                string baslik = aktifYap ? "Ban Kaldırma" : "Hesap Banlama";

                var onay = XtraMessageBox.Show(soruMesaji, baslik,
                    System.Windows.Forms.MessageBoxButtons.YesNo,
                    System.Windows.Forms.MessageBoxIcon.Question);

                if (onay != System.Windows.Forms.DialogResult.Yes) return;

                try
                {
                    using (var baglanti = VeritabaniBaglantisi.BaglantiGetir())
                    {
                        baglanti.Open();
                        // Ban Limi'yi güncelle
                        string sorgu = "UPDATE Musteriler SET Banlimi = @ban, AktifMi = 1 WHERE MusteriNo = @no";
                        SqlCommand komut = new SqlCommand(sorgu, baglanti);
                        komut.Parameters.AddWithValue("@ban", aktifYap ? 0 : 1); // aktifYap True ise Ban=0, False ise Ban=1
                        komut.Parameters.AddWithValue("@no", musteriNo);
                        
                        komut.ExecuteNonQuery();
                        
                        string islem = aktifYap ? "✅ Hesap banı kaldırıldı" : "🚫 Hesap banlandı";
                        XtraMessageBox.Show($"{islem}.", "Başarılı", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
                        ListeyiGuncelle();
                    }
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show("İşlem hatası: " + ex.Message, "Hata", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
                }
            }
        }

        private void HesabiOnayla(int musteriNo)
        {
            try
            {
                using (var baglanti = VeritabaniBaglantisi.BaglantiGetir())
                {
                    baglanti.Open();
                    string sorgu = "UPDATE Musteriler SET AktifMi = 1, Banlimi = 0 WHERE MusteriNo = @no";
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@no", musteriNo);
                    komut.ExecuteNonQuery();
                    
                    XtraMessageBox.Show("✅ Hesap onaylandı! Müşteri artık giriş yapabilir.", "Onay Başarılı", 
                        System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
                    ListeyiGuncelle();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Onay hatası: " + ex.Message, "Hata", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        private void HesabiSil(int musteriNo)
        {
            try
            {
                using (var baglanti = VeritabaniBaglantisi.BaglantiGetir())
                {
                    baglanti.Open();
                    // Önce ilişkili hareketleri sil
                    string silHareketler = "DELETE FROM Hareketler WHERE MusteriID = (SELECT ID FROM Musteriler WHERE MusteriNo = @no)";
                    SqlCommand komutHareketler = new SqlCommand(silHareketler, baglanti);
                    komutHareketler.Parameters.AddWithValue("@no", musteriNo);
                    komutHareketler.ExecuteNonQuery();

                    // Sonra müşteriyi sil
                    string silMusteri = "DELETE FROM Musteriler WHERE MusteriNo = @no";
                    SqlCommand komutMusteri = new SqlCommand(silMusteri, baglanti);
                    komutMusteri.Parameters.AddWithValue("@no", musteriNo);
                    komutMusteri.ExecuteNonQuery();
                    
                    XtraMessageBox.Show("❌ Hesap reddedildi ve silindi.", "Silme Başarılı", 
                        System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
                    ListeyiGuncelle();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Silme hatası: " + ex.Message, "Hata", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        private void TabYapisinıOlustur()
        {
            // Tab Control oluştur
            tabControl = new DevExpress.XtraTab.XtraTabControl();
            tabControl.Dock = System.Windows.Forms.DockStyle.Fill;

            tabMusteriler = new DevExpress.XtraTab.XtraTabPage();
            tabMusteriler.Text = "👥 Müşteriler";

            tabKartTalepleri = new DevExpress.XtraTab.XtraTabPage();
            tabKartTalepleri.Text = "💳 Kart Talepleri";

            // Mevcut kontrolleri Müşteriler sekmesine taşı
            int shiftY = 100; // Header yüksekliği

            MoveControlToTab(gridMusteriler, tabMusteriler);
            if (gridMusteriler != null) gridMusteriler.Top -= shiftY;

            MoveControlToTab(grpYeniMusteri, tabMusteriler);
            if (grpYeniMusteri != null) grpYeniMusteri.Top -= shiftY;

            MoveControlToTab(btnBanla, tabMusteriler);
            if (btnBanla != null) btnBanla.Top -= shiftY;

            MoveControlToTab(btnBanKaldir, tabMusteriler);
            if (btnBanKaldir != null) btnBanKaldir.Top -= shiftY;

            MoveControlToTab(btnHesapKabul, tabMusteriler);
            if (btnHesapKabul != null) btnHesapKabul.Top -= shiftY;

            MoveControlToTab(btnYenile, tabMusteriler);
            if (btnYenile != null) btnYenile.Top -= shiftY;

            tabControl.TabPages.Add(tabMusteriler);
            tabControl.TabPages.Add(tabKartTalepleri);

            this.Controls.Add(tabControl);
            panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            panelHeader.SendToBack();
            tabControl.BringToFront();
        }

        private void MoveControlToTab(System.Windows.Forms.Control ctrl, DevExpress.XtraTab.XtraTabPage page)
        {
            if (ctrl != null)
            {
                this.Controls.Remove(ctrl);
                page.Controls.Add(ctrl);
            }
        }

        private void KartTalepleriSekmesiniHazirla()
        {
            // Grid
            gridKartBasvuru = new DevExpress.XtraGrid.GridControl();
            gridViewKartBasvuru = new DevExpress.XtraGrid.Views.Grid.GridView();
            gridKartBasvuru.MainView = gridViewKartBasvuru;
            gridKartBasvuru.Location = new System.Drawing.Point(20, 20);
            gridKartBasvuru.Size = new System.Drawing.Size(800, 350);
            gridViewKartBasvuru.OptionsBehavior.Editable = false;
            gridViewKartBasvuru.OptionsView.ShowGroupPanel = false;
            gridViewKartBasvuru.Appearance.HeaderPanel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            gridViewKartBasvuru.Appearance.Row.Font = new System.Drawing.Font("Segoe UI", 10F);
            gridViewKartBasvuru.RowHeight = 30;

            // Onayla Butonu
            btnKartOnayla = new DevExpress.XtraEditors.SimpleButton();
            btnKartOnayla.Text = "✅ Başvuruyu Onayla";
            btnKartOnayla.Location = new System.Drawing.Point(20, 390);
            btnKartOnayla.Size = new System.Drawing.Size(250, 50);
            btnKartOnayla.Appearance.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            btnKartOnayla.Appearance.ForeColor = System.Drawing.Color.White;
            btnKartOnayla.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            btnKartOnayla.Click += BtnKartOnayla_Click;

            // Reddet Butonu
            btnKartReddet = new DevExpress.XtraEditors.SimpleButton();
            btnKartReddet.Text = "❌ Başvuruyu Reddet";
            btnKartReddet.Location = new System.Drawing.Point(290, 390);
            btnKartReddet.Size = new System.Drawing.Size(250, 50);
            btnKartReddet.Appearance.BackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            btnKartReddet.Appearance.ForeColor = System.Drawing.Color.White;
            btnKartReddet.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            btnKartReddet.Click += BtnKartReddet_Click;

            // Yenile butonu
            var btnKartYenile = new DevExpress.XtraEditors.SimpleButton();
            btnKartYenile.Text = "🔄 Listeyi Yenile";
            btnKartYenile.Location = new System.Drawing.Point(560, 390);
            btnKartYenile.Size = new System.Drawing.Size(200, 50);
            btnKartYenile.Appearance.BackColor = System.Drawing.Color.FromArgb(149, 165, 166);
            btnKartYenile.Appearance.ForeColor = System.Drawing.Color.White;
            btnKartYenile.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            btnKartYenile.Click += (s, e) => KartBasvurulariniYukle();

            tabKartTalepleri.Controls.Add(gridKartBasvuru);
            tabKartTalepleri.Controls.Add(btnKartOnayla);
            tabKartTalepleri.Controls.Add(btnKartReddet);
            tabKartTalepleri.Controls.Add(btnKartYenile);
        }

        private void KartBasvurulariniYukle()
        {
            try
            {
                using (var baglanti = VeritabaniBaglantisi.BaglantiGetir())
                {
                    baglanti.Open();
                    
                    // Tablo var mı kontrol et
                    string checkTable = "SELECT COUNT(*) FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[KrediKartlari]') AND type in (N'U')";
                    SqlCommand cmdCheck = new SqlCommand(checkTable, baglanti);
                    int tableExists = Convert.ToInt32(cmdCheck.ExecuteScalar());
                    
                    if (tableExists == 0) return; // Tablo yok

                    string sorgu = @"SELECT 
                        k.ID,
                        m.MusteriNo as [Müşteri No],
                        m.Ad + ' ' + m.Soyad as [Ad Soyad],
                        m.Bakiye as [Mevcut Bakiye],
                        k.KartAdi as [Kart Tipi],
                        k.[Limit] as [İstenen Limit],
                        k.FaizOrani as [Faiz %],
                        CASE k.OnayDurumu 
                            WHEN 0 THEN N'⏳ Onay Bekliyor' 
                            WHEN 1 THEN N'✅ Onaylı' 
                            WHEN 2 THEN N'❌ Reddedildi' 
                        END as [Durum]
                    FROM KrediKartlari k
                    INNER JOIN Musteriler m ON k.MusteriID = m.ID
                    ORDER BY k.OnayDurumu ASC, k.BasvuruTarihi DESC";

                    SqlDataAdapter adapter = new SqlDataAdapter(sorgu, baglanti);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    
                    gridKartBasvuru.DataSource = dt;
                    gridViewKartBasvuru.BestFitColumns();
                    
                    // ID kolonunu gizle
                    if (gridViewKartBasvuru.Columns["ID"] != null)
                        gridViewKartBasvuru.Columns["ID"].Visible = false;
                }
            }
            catch (Exception)
            {
                // Tablo henüz yok olabilir
            }
        }

        private void BtnKartOnayla_Click(object sender, EventArgs e)
        {
            KartDurumDegistir(1); // 1 = Onaylandı
        }

        private void BtnKartReddet_Click(object sender, EventArgs e)
        {
            KartDurumDegistir(2); // 2 = Reddedildi
        }

        private void KartDurumDegistir(int yeniDurum)
        {
            if (gridViewKartBasvuru.FocusedRowHandle < 0)
            {
                XtraMessageBox.Show("Lütfen listeden bir kart başvurusu seçiniz.", "Uyarı", 
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                return;
            }

            object kartIdObj = gridViewKartBasvuru.GetFocusedRowCellValue("ID");
            object durumObj = gridViewKartBasvuru.GetFocusedRowCellValue("Durum");
            object adSoyadObj = gridViewKartBasvuru.GetFocusedRowCellValue("Ad Soyad");
            object kartTipiObj = gridViewKartBasvuru.GetFocusedRowCellValue("Kart Tipi");
            object limitObj = gridViewKartBasvuru.GetFocusedRowCellValue("İstenen Limit");

            if (kartIdObj == null) return;

            string mevcutDurum = durumObj?.ToString() ?? "";
            if (!mevcutDurum.Contains("Bekliyor"))
            {
                XtraMessageBox.Show("Bu başvuru zaten işlenmiş.", "Bilgi", 
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
                return;
            }

            string islemBaslik = yeniDurum == 1 ? "✅ Kart Onayı" : "❌ Kart Reddi";
            string islemSoru = yeniDurum == 1 
                ? "Bu kredi kartı başvurusunu ONAYLAMAK istediğinize emin misiniz?\n\nMüşteri kartı hemen kullanmaya başlayabilecek."
                : "Bu kredi kartı başvurusunu REDDETMEK istediğinize emin misiniz?\n\nBaşvuru iptal edilecek.";

            var sonuc = XtraMessageBox.Show(
                $"Müşteri: {adSoyadObj}\n" +
                $"Kart: {kartTipiObj}\n" +
                $"Limit: {limitObj:N0} TL\n\n" +
                islemSoru,
                islemBaslik,
                System.Windows.Forms.MessageBoxButtons.YesNo,
                System.Windows.Forms.MessageBoxIcon.Question);

            if (sonuc != System.Windows.Forms.DialogResult.Yes) return;

            try
            {
                using (var baglanti = VeritabaniBaglantisi.BaglantiGetir())
                {
                    baglanti.Open();
                    string sorgu = "UPDATE KrediKartlari SET OnayDurumu = @durum, OnayTarihi = GETDATE() WHERE ID = @id";
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@durum", yeniDurum);
                    komut.Parameters.AddWithValue("@id", Convert.ToInt32(kartIdObj));
                    komut.ExecuteNonQuery();

                    string mesaj = yeniDurum == 1 
                        ? "✅ Kredi kartı onaylandı! Müşteri artık kartını kullanabilir." 
                        : "❌ Kredi kartı başvurusu reddedildi.";
                    
                    XtraMessageBox.Show(mesaj, "İşlem Başarılı", 
                        System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
                    
                    KartBasvurulariniYukle();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("İşlem hatası: " + ex.Message, "Hata", 
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
        }
    }
}
