using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankaOto
{
    public partial class AsistanForm : Form
    {
        private readonly Musteri _musteri;
        private readonly List<Hareket> _islemler;
        private IAiService _aiService;
        
        // Demo amaçlı API Key saklama (gerçek uygulamada güvenli saklanmalı)
        // Kullanıcıya soracağız
        private static string SavedApiKey = "";

        public AsistanForm(Musteri musteri, List<Hareket> islemler)
        {
            InitializeComponent();
            _musteri = musteri;
            _islemler = islemler;
        }

        private async void AsistanForm_Load(object sender, EventArgs e)
        {
            LogEkle("Asistan: Merhaba! Ben finansal asistanınızım. Size nasıl yardımcı olabilirim?", Color.Black, FontStyle.Italic);
            
            // API Key kontrolü
            if (string.IsNullOrEmpty(SavedApiKey))
            {
                string key = ApiKeyIste();
                if (!string.IsNullOrEmpty(key))
                {
                    SavedApiKey = key;
                    _aiService = new GeminiAiService(SavedApiKey);
                }
                else
                {
                    LogEkle("Sistem: API Anahtarı girilmediği için asistan demo modunda çalışacak (veya çalışmayacak).", Color.Red);
                    txtMesaj.Enabled = false;
                    btnGonder.Enabled = false;
                }
            }
            else
            {
                _aiService = new GeminiAiService(SavedApiKey);
            }
        }

        private string ApiKeyIste()
        {
            Form prompt = new Form()
            {
                Width = 500,
                Height = 180,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "Google Gemini API Anahtarı Girin",
                StartPosition = FormStartPosition.CenterScreen
            };
            Label textLabel = new Label() { Left = 50, Top = 20, Text = "API Key:", Width = 400 };
            TextBox textBox = new TextBox() { Left = 50, Top = 50, Width = 400 };
            Button confirmation = new Button() { Text = "Tamam", Left = 350, Width = 100, Height = 40, Top = 90, DialogResult = DialogResult.OK };
            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(textLabel);
            prompt.AcceptButton = confirmation;

            return prompt.ShowDialog() == DialogResult.OK ? textBox.Text.Trim() : "";
        }

        private async void btnGonder_Click(object sender, EventArgs e)
        {
            var mesaj = txtMesaj.Text.Trim();
            if (string.IsNullOrEmpty(mesaj)) return;

            MesajGonder(mesaj);
        }

        private void btnAnaliz_Click(object sender, EventArgs e)
        {
            MesajGonder("Son harcamalarımı analiz edip özetler misin?");
        }

        private void btnTasarruf_Click(object sender, EventArgs e)
        {
            MesajGonder("Bana harcama alışkanlıklarıma göre tasarruf tavsiyesi ver.");
        }

        private async void MesajGonder(string mesaj)
        {
            // Kullanıcı mesajını göster
            LogEkle($"Siz: {mesaj}", Color.Blue, FontStyle.Regular);
            txtMesaj.Clear();
            txtMesaj.Focus();

            if (_aiService == null)
            {
                 LogEkle("Hata: AI Servisi başlatılamadı.", Color.Red);
                 return;
            }

            // Yükleniyor durumu
            btnGonder.Enabled = false;
            txtMesaj.Enabled = false;
            var loadingText = "Asistan düşünüyor...";
            LogEkle(loadingText, Color.Gray, FontStyle.Italic);

            try
            {
                var yanit = await _aiService.AnalizEtAsync(_musteri, _islemler, mesaj);
                
                // "Düşünüyor..." yazısını sil (basitçe son satırı silmek zor, bu yüzden sadece yeni satır ekliyoruz)
                // Daha gelişmiş bir chat UI için ListBox veya HTML renderer kullanılabilir.
                // Burada basitçe alta ekliyoruz.
                
                LogEkle($"Asistan: {yanit}", Color.Black, FontStyle.Bold);
            }
            catch (Exception ex)
            {
                 LogEkle($"Hata: {ex.Message}", Color.Red);
            }
            finally
            {
                btnGonder.Enabled = true;
                txtMesaj.Enabled = true;
                txtMesaj.Focus();
                // Scroll to bottom
                rtbChat.SelectionStart = rtbChat.Text.Length;
                rtbChat.ScrollToCaret();
            }
        }

        private void LogEkle(string metin, Color renk, FontStyle stil = FontStyle.Regular)
        {
            rtbChat.SelectionStart = rtbChat.TextLength;
            rtbChat.SelectionLength = 0;

            rtbChat.SelectionColor = renk;
            rtbChat.SelectionFont = new Font(rtbChat.Font, stil);
            rtbChat.AppendText(metin + "\n\n");
            rtbChat.SelectionColor = rtbChat.ForeColor;
            
            rtbChat.ScrollToCaret();
        }
    }
}
