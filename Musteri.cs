using System;

namespace BankaOto
{
    // Müşteri bilgilerini tutan temel sınıf
    public class Musteri
    {
        // Müşterinin adı
        public string Ad { get; set; } = string.Empty;

        // Müşterinin soyadı
        public string Soyad { get; set; } = string.Empty;

        // Müşteriye özel benzersiz numara (Giriş için kullanılacak)
        public int MusteriNo { get; set; }

        // Müşterinin hesabındaki mevcut para miktarı (TL)
        public decimal Bakiye { get; set; }

        // YENİ: Yatırım Hesapları
        public decimal BakiyeDolar { get; set; } = 0;
        public decimal BakiyeEuro { get; set; } = 0;
        public decimal BakiyeAltin { get; set; } = 0; // Gram cinsinden

        // Yapıcı metod (Constructor): Yeni bir müşteri oluşturulurken çağrılır
        public Musteri(string ad, string soyad, int musteriNo, decimal baslangicBakiyesi)
        {
            Ad = ad;
            Soyad = soyad;
            MusteriNo = musteriNo;
            Bakiye = baslangicBakiyesi;
            BakiyeDolar = 0;
            BakiyeEuro = 0;
            BakiyeAltin = 0;
        }

        // ListBox gibi kontrollerde müşteriyi düzgün göstermek için ToString metodunu eziyoruz
        public override string ToString()
        {
            return $"{MusteriNo} - {Ad} {Soyad} (Bakiye: {Bakiye:C2})";
        }
    }
}
