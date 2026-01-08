# FIRAT ÜNİVERSİTESİ TEKNOLOJİ FAKÜLTESİ
## Yazılım Mühendisliği Bölümü
## NESNE TABANLI PROGRAMLAMA - Proje Raporu

---

# **BankaOto - Banka Otomasyonu**

**Geliştiren:** Samet Şahin - 23054106  
**Teslim Tarihi:** 6 Ocak 2025

---

## ÖNSÖZ
Bu projeyi geliştirme süresince desteklerini esirgemeyen aileme ve arkadaşlarıma teşekkür ederim.

---

# 1. GİRİŞ

## 1.1 Geliştirici Hakkında
Ben Samet Şahin, Fırat Üniversitesi Yazılım Mühendisliği 2. sınıf öğrencisiyim. C#, Python ve web teknolojileri konularında tecrübem bulunmaktadır. Bu proje ile masaüstü uygulama geliştirme, veritabanı yönetimi ve yapay zeka entegrasyonu konularında kendimi geliştirdim.

## 1.2 Projenin Amacı
- Gerçek bankacılık işlemlerini simüle eden masaüstü uygulaması geliştirmek
- SHA256 ile güvenli şifre yönetimi sağlamak
- Google Gemini AI ile finansal danışmanlık sunmak
- DevExpress ile modern, profesyonel arayüz tasarlamak
- TCMB API'sinden canlı döviz kurları çekmek

## 1.3 Projenin Kapsamı
| Özellik | Açıklama |
|---------|----------|
| Para Yatırma/Çekme | Hesap işlemleri |
| Havale/EFT | Müşteriler arası transfer |
| Fatura Ödeme | 5 farklı fatura tipi |
| AI Asistan | Yapay zeka danışman |
| Dark/Light Tema | Tema desteği |
| Admin Paneli | Müşteri yönetimi |

## 1.4 Teknik Tanımlamalar
| Teknoloji | Kullanım |
|-----------|----------|
| C# / .NET 8.0 | Ana dil ve framework |
| Windows Forms + DevExpress | UI bileşenleri |
| MS SQL Server | Veritabanı |
| Google Gemini AI API | Yapay zeka |
| SHA256 | Şifreleme |
| TCMB XML API | Döviz kurları |

---

# 2. PROJE PLANI

## 2.1 GANTT İş Akış Diyagramı

```
Hafta        | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 |
-------------|---|---|---|---|---|---|---|---|
Analiz       |███|   |   |   |   |   |   |   |
Veritabanı   |   |███|   |   |   |   |   |   |
Login/Kayıt  |   |███|███|   |   |   |   |   |
Müşteri      |   |   |███|███|   |   |   |   |
Admin        |   |   |   |███|   |   |   |   |
AI Asistan   |   |   |   |   |███|███|   |   |
Tema/UI      |   |   |   |   |   |███|   |   |
Test         |   |   |   |   |   |   |███|   |
Dokümantasyon|   |   |   |   |   |   |███|███|
```

## 2.2 İşlevsel İhtiyaçlar
1. Müşteri/Admin giriş sistemi (SHA256)
2. Para yatırma, çekme, havale
3. Fatura ödeme (5 tip)
4. İşlem geçmişi kaydı
5. AI finansal danışman
6. Hesap banlama

## 2.3 İşlevsel Olmayan İhtiyaçlar
- SHA256 şifreleme güvenliği
- DevExpress profesyonel UI
- Async API çağrıları
- OOP mimarisi

---

# 3. SİSTEM ÇÖZÜMLEMESİ

## 3.1 Mevcut Sistemlerle Karşılaştırma

| Özellik | Diğer Projeler | BankaOto |
|---------|----------------|----------|
| Şifreleme | Plain text veya MD5 | **SHA256** |
| AI Entegrasyonu | Yok | **Google Gemini AI** |
| Döviz Kurları | Statik/Manuel | **TCMB API (Canlı)** |
| UI Framework | Standart WinForms | **DevExpress Premium** |
| Tema Desteği | Yok | **Dark/Light Mode** |
| Hesap Güvenliği | Yok | **Ban sistemi** |

**Farklar:** Projemde yapay zeka ile finansal analiz, canlı döviz kurları ve SHA256 güvenliği gibi özellikler bulunmaktadır. Bu özellikler benzer projelerde genellikle eksiktir.

## 3.2 Arayüz Gereklilikleri

**LoginForm:**
- 3 sekme: Müşteri Girişi, Kayıt Ol, Admin
- Butonlar: 120x40 px, mavi/yeşil tonları
- TextBox: 200x30 px, placeholder text

**MusteriForm:**
- Header: 1260x130 px, gradient mavi
- GroupBox paneller: 380x140 px
- Grid: Dock=Fill, satır yüksekliği 40 px
- AI Asistan butonu: Sağ üst, mor renk

**AdminForm:**
- GridControl: Dock=Fill, müşteri listesi
- CRUD butonları: Alt panelde

---

# 4. SİSTEM TASARIMI

## 4.1 Mimari Yapı
```
┌─────────────────────────────────────────┐
│           SUNUM KATMANI                 │
│  LoginForm | MusteriForm | AdminForm    │
│           AsistanForm                   │
├─────────────────────────────────────────┤
│           İŞ KATMANI                    │
│  SifrelemeHelper | TemaYardimcisi       │
│  GeminiAiService | IAiService           │
├─────────────────────────────────────────┤
│           VERİ KATMANI                  │
│  VeritabaniBaglantisi | Musteri         │
│  Hareket                                │
├─────────────────────────────────────────┤
│           VERİTABANI                    │
│  MS SQL Server - BankaOtoDb             │
└─────────────────────────────────────────┘
```

## 4.2 Süreç Tasarımı
Projede **Çevik (Agile)** metodoloji kullanılmıştır:
- Sprint bazlı geliştirme (2 haftalık)
- İteratif iyileştirmeler
- Sürekli test ve entegrasyon

## 4.3 Modül Tanımları

### Kimlik Doğrulama Modülü
- `LoginForm.cs`: Giriş/kayıt işlemleri
- `SifrelemeHelper.cs`: SHA256 hashleme

### Bankacılık İşlemleri Modülü
- `MusteriForm.cs`: Para yatırma, çekme, havale, fatura

### Yapay Zeka Modülü
- `IAiService.cs`: Arayüz tanımı
- `GeminiAiService.cs`: Gemini API entegrasyonu
- `AsistanForm.cs`: Chat arayüzü

### Yönetim Modülü
- `AdminForm.cs`: Müşteri CRUD, banlama

### Arayüz Modülü
- `TemaYardimcisi.cs`: Dark/Light tema

## 4.4 UML Diyagramları

### Use Case Diyagramı
```
  Müşteri ──── Giriş Yap
     │──────── Para Yatır/Çek
     │──────── Havale Yap
     │──────── Fatura Öde
     │──────── AI Asistan
     └──────── Şifre Değiştir
     
  Admin ────── Müşteri Listele
     │──────── Müşteri Ekle
     └──────── Hesap Banla
```

### Class Diyagramı
```
┌──────────────┐     ┌──────────────┐
│   Musteri    │     │   Hareket    │
├──────────────┤     ├──────────────┤
│ Ad: string   │     │ ID: int      │
│ Soyad: string│     │ MusteriID: int│
│ MusteriNo:int│     │ IslemTuru    │
│ Bakiye:dec   │     │ Tutar: dec   │
└──────────────┘     │ Tarih: Date  │
                     └──────────────┘

┌────────────────┐   ┌─────────────────┐
│ <<interface>>  │   │ GeminiAiService │
│  IAiService    │◄──│                 │
├────────────────┤   ├─────────────────┤
│ AnalizEtAsync()│   │ _apiKey: string │
│ BaglantiKontrol│   │ AnalizEtAsync() │
└────────────────┘   └─────────────────┘
```

### Sequence Diyagramı (Para Yatırma)
```
Müşteri    MusteriForm    Veritabanı
   │            │              │
   │──Tutar Gir─►│              │
   │            │──UPDATE Bakiye─►│
   │            │◄──OK───────────│
   │            │──INSERT Hareket─►│
   │            │◄──OK───────────│
   │◄─Başarılı──│              │
```

---

# 5. ORTAK ALT SİSTEMLER

## 5.1 Güvenlik
- **SHA256 Şifreleme:** Tüm şifreler hash olarak saklanır
- **Hesap Banlama:** Admin banlanmış hesaplara giriş engelleyebilir
- **Config Güvenliği:** Admin şifresi appsettings.json'da hash olarak

## 5.2 Veri Yedekleme
- SQL Server otomatik backup özelliği
- Transaction log ile geri dönüş imkanı
- Foreign key ile veri bütünlüğü

---

# 6. GERÇEKLEŞTİRİM

## 6.1 Programlama Dili Seçimi
**C# (.NET 8.0)** seçilme nedenleri:
- Windows masaüstü için en uygun
- DevExpress desteği
- Güçlü OOP özellikleri
- Async/await kolaylığı
- SQL Server uyumu

## 6.2 McCabe Karmaşıklık Hesabı

| Fonksiyon | Karar Noktası | V(G) |
|-----------|--------------|------|
| btnGiris_Click | 4 | 5 |
| btnYatir_Click | 2 | 3 |
| btnCek_Click | 3 | 4 |
| btnHavale_Click | 4 | 5 |
| btnFaturaOde_Click | 3 | 4 |
| DurumDegistir | 2 | 3 |
| AnalizEtAsync | 3 | 4 |
| SHA256Hash | 1 | 2 |

**Ortalama V(G): 3.75** (Kabul edilebilir karmaşıklık)

---

# 7. DOĞRULAMA VE GEÇERLEME

## 7.1 Beyaz Kutu Test Sonuçları

| Test Senaryosu | Beklenen | Sonuç |
|----------------|----------|-------|
| Doğru şifre ile giriş | Müşteri paneli açılır | ✓ BAŞARILI |
| Yanlış şifre ile giriş | Hata mesajı | ✓ BAŞARILI |
| Yetersiz bakiye çekme | Uyarı mesajı | ✓ BAŞARILI |
| Geçersiz müşteri no havale | Hata mesajı | ✓ BAŞARILI |
| Banlanmış hesap girişi | Erişim engeli | ✓ BAŞARILI |
| Fatura ödeme | Bakiye düşer, kayıt oluşur | ✓ BAŞARILI |
| Tema değiştirme | UI güncellenir | ✓ BAŞARILI |
| AI soru sorma | Yanıt döner | ✓ BAŞARILI |

---

# 8. SONUÇ

## 8.1 Değerlendirme
**Artılar:** DevExpress UI, SHA256 güvenlik, AI entegrasyonu, canlı döviz, tema desteği

**Eksiler:** Sadece Windows, mobil uygulama yok

## 8.2 Kişisel Katkı
Bu projeyle OOP, veritabanı yönetimi, API entegrasyonu ve modern UI tasarımı konularında önemli deneyim kazandım. Özellikle Google Gemini AI entegrasyonu çok öğretici oldu.

---

# 9. KAYNAKLAR
1. Microsoft .NET Docs - docs.microsoft.com/dotnet
2. DevExpress Docs - docs.devexpress.com
3. Google Gemini AI - ai.google.dev/docs
4. TCMB API - tcmb.gov.tr/kurlar/today.xml

---
**Samet Şahin (23054106) - 6 Ocak 2025**
