# 🏦 BankaOto - Banka Otomasyonu

Modern bankacılık işlemlerini simüle eden, C# .NET 8 tabanlı masaüstü uygulaması.

## 🚀 Özellikler

### 💰 Temel Bankacılık
- Para yatırma / çekme
- Hesaplar arası havale (5 TL işlem ücreti)
- Fatura ödeme (Elektrik, Su, Doğalgaz, İnternet, Telefon)
- İşlem geçmişi takibi

### 💱 Yatırım İşlemleri
- Döviz alım/satım (USD, EUR)
- Altın alım/satım (Gram)
- TCMB'den canlı kur bilgisi
- Anlık yatırım grafiği

### 💳 Kredi Kartı Sistemi
- Yeni kart başvurusu (Classic, Gold, Platinum)
- Admin onay mekanizması
- Nakit avans çekme
- Borç ödeme (Faiz hesaplaması dahil)

### 🤖 AI Finansal Danışman
- Google Gemini entegrasyonu
- Kişiselleştirilmiş finansal tavsiyeler
- Harcama analizi

### 👨‍💼 Admin Paneli
- Müşteri yönetimi (CRUD)
- Hesap onaylama / banlama
- Kredi kartı başvuru onayları

## 🛠️ Teknolojiler

| Teknoloji | Kullanım Alanı |
|-----------|----------------|
| C# / .NET 8 | Ana programlama dili |
| Windows Forms | Masaüstü arayüz |
| DevExpress | Premium UI bileşenleri |
| SQL Server | Veritabanı |
| ADO.NET | Veritabanı erişimi |
| TCMB XML API | Canlı döviz kurları |
| OpenRouter API | AI Asistan (Gemini) |

## 📦 Kurulum

### Gereksinimler
- .NET 8.0 SDK
- SQL Server (Express veya üzeri)
- DevExpress WinForms (Lisans gerekli)

### Adımlar
1. Repoyu klonlayın:
   ```bash
   git clone https://github.com/Samet230/BankOto.git
   ```

2. Veritabanını oluşturun:
   - `BankaDb.sql` dosyasını SQL Server'da çalıştırın

3. Bağlantı ayarlarını yapın:
   - `appsettings.json` dosyasındaki connection string'i düzenleyin

4. Uygulamayı çalıştırın:
   ```bash
   dotnet run
   ```

## 🔐 Varsayılan Kullanıcılar

| Rol | Kullanıcı | Şifre |
|-----|-----------|-------|
| Admin | admin | 123 |
| Müşteri | 1001 | 1234 |
| Müşteri | 1002 | 1234 |

## 📁 Proje Yapısı

```
BankaOto/
├── LoginForm.cs          # Giriş ekranı
├── MusteriForm.cs        # Ana müşteri paneli
├── AdminForm.cs          # Yönetici paneli
├── AsistanForm.cs        # AI danışman
├── Musteri.cs            # Müşteri modeli
├── KrediKarti.cs         # Kredi kartı modeli
├── GeminiAiService.cs    # AI servisi
├── VeritabaniBaglantisi.cs # DB bağlantı yönetimi
├── SifrelemeHelper.cs    # SHA-256 şifreleme
├── BankaDb.sql           # Veritabanı şeması
└── appsettings.json      # Yapılandırma
```

## 🔒 Güvenlik

- ✅ SHA-256 ile şifre hashleme
- ✅ Parametreli SQL sorguları (SQL Injection koruması)
- ✅ Transaction yönetimi (ACID prensipleri)
- ✅ Bağlantı cümlesi harici dosyada

## 📄 Lisans

Bu proje eğitim amaçlı geliştirilmiştir.

---

**Geliştirici:** Samet Şahin  
**Kurum:** Fırat Üniversitesi
