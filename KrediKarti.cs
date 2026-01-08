using System;

namespace BankaOto
{
    /// <summary>
    /// Kredi kartı bilgilerini tutan model sınıfı
    /// </summary>
    public class KrediKarti
    {
        public int ID { get; set; }
        public int MusteriID { get; set; }
        public string KartNo { get; set; } = string.Empty;
        public string KartAdi { get; set; } = string.Empty;
        
        // Limit bilgileri
        public decimal Limit { get; set; }
        public decimal KullanilanLimit { get; set; }
        public decimal KalanLimit => Limit - KullanilanLimit;
        
        // Faiz ve borç
        public decimal FaizOrani { get; set; }
        public decimal Borc { get; set; }
        
        // Onay durumu: 0=Bekliyor, 1=Onaylandı, 2=Reddedildi
        public int OnayDurumu { get; set; }
        public string OnayDurumuText => OnayDurumu switch
        {
            0 => "⏳  Onay Bekliyor",
            1 => "✅  Onaylandı",
            2 => "❌  Reddedildi",
            _ => "Bilinmiyor"
        };
        
        public DateTime BasvuruTarihi { get; set; }
        public DateTime? OnayTarihi { get; set; }
        
        // Müşteri bilgileri (join için)
        public string MusteriAd { get; set; } = string.Empty;
        public string MusteriSoyad { get; set; } = string.Empty;
        public int MusteriNo { get; set; }
        public decimal MusteriBakiye { get; set; }
        
        /// <summary>
        /// Kredi kartı ile harcama yapar ve borç hesaplar
        /// </summary>
        public decimal HarcamaYap(decimal tutar)
        {
            if (tutar > KalanLimit)
                throw new InvalidOperationException("Yetersiz kredi limiti!");
            
            KullanilanLimit += tutar;
            // Faizli borç hesapla
            decimal faizliBorç = tutar * (1 + FaizOrani / 100);
            Borc += faizliBorç;
            
            return faizliBorç;
        }
        
        /// <summary>
        /// Borç ödemesi yapar
        /// </summary>
        public void BorcOde(decimal tutar)
        {
            if (tutar > Borc)
                tutar = Borc;
            
            Borc -= tutar;
            
            // Ödenen tutarı kullanılan limitten düş
            decimal anaParaOrani = tutar / (1 + FaizOrani / 100);
            KullanilanLimit -= anaParaOrani;
            if (KullanilanLimit < 0) KullanilanLimit = 0;
        }
        
        /// <summary>
        /// Kart numarasını maskelenmiş gösterir
        /// </summary>
        public string MaskeliKartNo => KartNo.Length == 16 
            ? $"**** **** **** {KartNo.Substring(12)}" 
            : KartNo;
        
        public override string ToString()
        {
            return $"{KartAdi} ({MaskeliKartNo}) - Limit: {Limit:C2}";
        }
    }
}
