import markdown
import os

# Read markdown file
with open('BankaOto_Proje_Raporu.md', 'r', encoding='utf-8') as f:
    md_content = f.read()

# Convert markdown to HTML
html_content = markdown.markdown(md_content, extensions=['tables', 'fenced_code'])

# Add CSS styling and Mermaid.js for proper diagrams
styled_html = f"""
<!DOCTYPE html>
<html>
<head>
    <meta charset="UTF-8">
    <title>BankaOto Proje Raporu</title>
    <script src="https://cdn.jsdelivr.net/npm/mermaid/dist/mermaid.min.js"></script>
    <style>
        @page {{ size: A4; margin: 2cm; }}
        @media print {{ 
            body {{ -webkit-print-color-adjust: exact !important; print-color-adjust: exact !important; }}
            .no-print {{ display: none; }}
        }}
        body {{
            font-family: 'Segoe UI', Tahoma, sans-serif;
            font-size: 11pt;
            line-height: 1.6;
            color: #333;
            max-width: 900px;
            margin: 0 auto;
            padding: 20px;
        }}
        h1 {{ color: #1a5276; border-bottom: 3px solid #3498db; padding-bottom: 10px; margin-top: 40px; }}
        h2 {{ color: #2874a6; border-bottom: 1px solid #aed6f1; padding-bottom: 5px; margin-top: 30px; }}
        h3 {{ color: #5499c7; margin-top: 20px; }}
        table {{ width: 100%; border-collapse: collapse; margin: 15px 0; }}
        th, td {{ border: 1px solid #bdc3c7; padding: 10px 12px; text-align: left; }}
        th {{ background: linear-gradient(135deg, #3498db, #2980b9); color: white; }}
        tr:nth-child(even) {{ background-color: #f8f9fa; }}
        code {{ background-color: #f4f4f4; padding: 2px 6px; border-radius: 3px; font-family: Consolas, monospace; }}
        pre {{ background-color: #2c3e50; color: #ecf0f1; padding: 15px; border-radius: 8px; overflow-x: auto; }}
        hr {{ border: none; border-top: 2px solid #3498db; margin: 40px 0; }}
        .print-button {{ position: fixed; top: 20px; right: 20px; background: #27ae60; color: white; border: none; padding: 15px 30px; font-size: 16px; cursor: pointer; border-radius: 8px; box-shadow: 0 4px 15px rgba(0,0,0,0.2); }}
        .print-button:hover {{ background: #219a52; }}
        
        /* GANTT Chart Styles */
        .gantt-container {{ background: white; border-radius: 10px; padding: 20px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); margin: 20px 0; }}
        .gantt-table {{ width: 100%; border-collapse: collapse; }}
        .gantt-table th {{ background: #34495e; color: white; padding: 12px; text-align: center; font-size: 12px; }}
        .gantt-table td {{ padding: 8px; border: 1px solid #ecf0f1; }}
        .gantt-table .task-name {{ background: #f8f9fa; font-weight: bold; width: 150px; }}
        .gantt-bar {{ height: 25px; border-radius: 4px; }}
        .bar-analiz {{ background: linear-gradient(90deg, #e74c3c, #c0392b); }}
        .bar-veritabani {{ background: linear-gradient(90deg, #e67e22, #d35400); }}
        .bar-login {{ background: linear-gradient(90deg, #f1c40f, #f39c12); }}
        .bar-musteri {{ background: linear-gradient(90deg, #2ecc71, #27ae60); }}
        .bar-admin {{ background: linear-gradient(90deg, #1abc9c, #16a085); }}
        .bar-ai {{ background: linear-gradient(90deg, #3498db, #2980b9); }}
        .bar-tema {{ background: linear-gradient(90deg, #9b59b6, #8e44ad); }}
        .bar-test {{ background: linear-gradient(90deg, #34495e, #2c3e50); }}
        .bar-doc {{ background: linear-gradient(90deg, #95a5a6, #7f8c8d); }}
        
        /* Diagram Container */
        .diagram-container {{ background: #f8f9fa; border-radius: 10px; padding: 20px; margin: 20px 0; border: 1px solid #e0e0e0; }}
        .mermaid {{ text-align: center; }}
        
        /* Architecture Box */
        .arch-layer {{ margin: 10px 0; padding: 15px; border-radius: 8px; text-align: center; font-weight: bold; color: white; }}
        .layer-1 {{ background: linear-gradient(135deg, #3498db, #2980b9); }}
        .layer-2 {{ background: linear-gradient(135deg, #27ae60, #229954); }}
        .layer-3 {{ background: linear-gradient(135deg, #e67e22, #d35400); }}
        .layer-4 {{ background: linear-gradient(135deg, #9b59b6, #8e44ad); }}
        
        /* Test Result */
        .test-pass {{ color: #27ae60; font-weight: bold; }}
    </style>
</head>
<body>
    <button class="print-button no-print" onclick="window.print()">PDF Kaydet (Ctrl+P)</button>
    
    <h1 style="text-align:center; border:none;">FIRAT ÜNİVERSİTESİ TEKNOLOJİ FAKÜLTESİ</h1>
    <h2 style="text-align:center; border:none;">Yazılım Mühendisliği Bölümü</h2>
    <h2 style="text-align:center; border:none;">NESNE TABANLI PROGRAMLAMA - Proje Raporu</h2>
    <hr>
    <h1 style="text-align:center;">BankaOto - Banka Otomasyonu</h1>
    <p style="text-align:center;"><strong>Geliştiren:</strong> Samet Şahin - 23054106<br><strong>Teslim:</strong> 6 Ocak 2025</p>
    <hr>
    
    {html_content}
    
    <!-- GANTT Chart -->
    <h2>2.1 GANTT İş Akış Diyagramı</h2>
    <div class="gantt-container">
        <table class="gantt-table">
            <tr>
                <th>Görev</th>
                <th>H1</th><th>H2</th><th>H3</th><th>H4</th><th>H5</th><th>H6</th><th>H7</th><th>H8</th>
            </tr>
            <tr><td class="task-name">Analiz</td>
                <td><div class="gantt-bar bar-analiz"></div></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td></tr>
            <tr><td class="task-name">Veritabanı</td>
                <td></td><td><div class="gantt-bar bar-veritabani"></div></td><td></td><td></td><td></td><td></td><td></td><td></td></tr>
            <tr><td class="task-name">Login/Kayıt</td>
                <td></td><td><div class="gantt-bar bar-login"></div></td><td><div class="gantt-bar bar-login"></div></td><td></td><td></td><td></td><td></td><td></td></tr>
            <tr><td class="task-name">Müşteri Modülü</td>
                <td></td><td></td><td><div class="gantt-bar bar-musteri"></div></td><td><div class="gantt-bar bar-musteri"></div></td><td></td><td></td><td></td><td></td></tr>
            <tr><td class="task-name">Admin Modülü</td>
                <td></td><td></td><td></td><td><div class="gantt-bar bar-admin"></div></td><td></td><td></td><td></td><td></td></tr>
            <tr><td class="task-name">AI Asistan</td>
                <td></td><td></td><td></td><td></td><td><div class="gantt-bar bar-ai"></div></td><td><div class="gantt-bar bar-ai"></div></td><td></td><td></td></tr>
            <tr><td class="task-name">Tema/UI</td>
                <td></td><td></td><td></td><td></td><td></td><td><div class="gantt-bar bar-tema"></div></td><td></td><td></td></tr>
            <tr><td class="task-name">Test</td>
                <td></td><td></td><td></td><td></td><td></td><td></td><td><div class="gantt-bar bar-test"></div></td><td></td></tr>
            <tr><td class="task-name">Dokümantasyon</td>
                <td></td><td></td><td></td><td></td><td></td><td></td><td><div class="gantt-bar bar-doc"></div></td><td><div class="gantt-bar bar-doc"></div></td></tr>
        </table>
    </div>
    
    <!-- Architecture Diagram -->
    <h2>4.1 Mimari Yapı Diyagramı</h2>
    <div class="diagram-container">
        <div class="arch-layer layer-1">SUNUM KATMANI<br><small>LoginForm | MusteriForm | AdminForm | AsistanForm</small></div>
        <div style="text-align:center; font-size:24px;">↓</div>
        <div class="arch-layer layer-2">İŞ KATMANI<br><small>SifrelemeHelper | TemaYardimcisi | GeminiAiService</small></div>
        <div style="text-align:center; font-size:24px;">↓</div>
        <div class="arch-layer layer-3">VERİ KATMANI<br><small>VeritabaniBaglantisi | Musteri | Hareket</small></div>
        <div style="text-align:center; font-size:24px;">↓</div>
        <div class="arch-layer layer-4">VERİTABANI<br><small>MS SQL Server - BankaOtoDb</small></div>
    </div>
    
    <!-- Use Case Diagram with Mermaid -->
    <h2>UML Use Case Diyagramı</h2>
    <div class="diagram-container">
        <div class="mermaid">
        graph LR
            subgraph BankaOto Sistemi
                UC1[Giriş Yap]
                UC2[Para Yatır]
                UC3[Para Çek]
                UC4[Havale Yap]
                UC5[Fatura Öde]
                UC6[AI Asistan]
                UC7[Müşteri Listele]
                UC8[Müşteri Ekle]
                UC9[Hesap Banla]
                UC10[Kayıt Ol]
            end
            M((Müşteri)) --> UC1
            M --> UC2
            M --> UC3
            M --> UC4
            M --> UC5
            M --> UC6
            A((Admin)) --> UC7
            A --> UC8
            A --> UC9
            G((Misafir)) --> UC10
        </div>
    </div>
    
    <!-- Class Diagram with Mermaid -->
    <h2>UML Class Diyagramı</h2>
    <div class="diagram-container">
        <div class="mermaid">
        classDiagram
            class Musteri {{
                +string Ad
                +string Soyad
                +int MusteriNo
                +decimal Bakiye
                +ToString() string
            }}
            class Hareket {{
                +int ID
                +int MusteriID
                +string IslemTuru
                +decimal Tutar
                +DateTime Tarih
                +string Aciklama
            }}
            class IAiService {{
                &lt;&lt;interface&gt;&gt;
                +AnalizEtAsync()
                +BaglantiKontrolAsync()
            }}
            class GeminiAiService {{
                -string _apiKey
                -HttpClient _httpClient
                +AnalizEtAsync()
                -PromptHazirla()
            }}
            class SifrelemeHelper {{
                &lt;&lt;static&gt;&gt;
                +SHA256Hash() string
                +HashKarsilastir() bool
            }}
            IAiService <|.. GeminiAiService
            Musteri "1" --> "*" Hareket
        </div>
    </div>
    
    <!-- Sequence Diagram -->
    <h2>Sequence Diyagramı (Para Yatırma)</h2>
    <div class="diagram-container">
        <div class="mermaid">
        sequenceDiagram
            participant M as Müşteri
            participant F as MusteriForm
            participant DB as Veritabanı
            M->>F: Tutar Gir + Yatır Butonuna Tıkla
            F->>DB: UPDATE Bakiye SET Bakiye = Bakiye + Tutar
            DB-->>F: OK
            F->>DB: INSERT INTO Hareketler (IslemTuru, Tutar)
            DB-->>F: OK
            F-->>M: Başarılı Mesajı Göster
        </div>
    </div>
    
    <!-- ER Diagram -->
    <h2>Veritabanı ER Diyagramı</h2>
    <div class="diagram-container">
        <div class="mermaid">
        erDiagram
            MUSTERILER ||--o{{ HAREKETLER : has
            MUSTERILER {{
                int ID PK
                nvarchar Ad
                nvarchar Soyad
                int MusteriNo UK
                decimal Bakiye
                nvarchar Sifre
                bit AktifMi
            }}
            HAREKETLER {{
                int ID PK
                int MusteriID FK
                nvarchar IslemTuru
                decimal Tutar
                datetime Tarih
                nvarchar Aciklama
            }}
        </div>
    </div>
    
    <script>
        mermaid.initialize({{ startOnLoad: true, theme: 'default' }});
    </script>
</body>
</html>
"""

with open('BankaOto_Proje_Raporu.html', 'w', encoding='utf-8') as f:
    f.write(styled_html)

print("Profesyonel diyagramlarla HTML olusturuldu!")
print("Tarayicida acip Ctrl+P ile PDF kaydedebilirsiniz.")
