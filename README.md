# Flappy Bird - C# / .NET Nesne Tabanlı Programlama Ödevi

Bu proje, **Nesne Tabanlı Programlama (OOP)** dersi kapsamında C# ve .NET 10 (Windows Forms) kullanılarak sıfırdan geliştirilmiş bir **Flappy Bird** oyunudur. Oyun, retro piksel ve arcade estetiğine sahip olup, nesne yönelimli yazılım mimarisi prensipleri (Kalıtım, Kapsülleme, Çok Biçimlilik ve Soyutlama) eksiksiz uygulanarak tasarlanmıştır.

---

## 📸 Ekran Görüntüleri

| 1. Oynanış Ekranı (Gameplay) | 2. Oyun Bitti ve Skor Paneli (Game Over) |
| :---: | :---: |
| ![Gameplay](screenshots/gameplay.png) | ![Game Over](screenshots/gameover.png) |

---

## 🚀 Proje Özellikleri

- **60 FPS Titreşimsiz Grafik Motoru**: Windows Forms `DoubleBuffered` ve yüksek çözünürlüklü zamanlayıcı (High-Resolution Timer) ile akıcı oyun deneyimi.
- **Gerçekçi Fizik ve Animasyon**: Yerçekimi ivmesi, dikey hız sınırlaması, zıplama darbesi ve hıza bağlı burun açısı yönelimi (tilt/rotation).
- **Kusursuz Çarpışma Algılama (Hitbox)**: Adil ve keyifli bir oynanış sunan hassas sınır kutusu (AABB) hesaplamaları.
- **Skor ve Madalya Sistemi**:
  - Skor >= 10: 🥉 Bronz Madalya
  - Skor >= 20: 🥈 Gümüş Madalya
  - Skor >= 30: 🥇 Altın Madalya
  - Skor >= 40: 💎 Platin Madalya
- **Kalıcı Yüksek Skor (Persistence)**: En yüksek skor otomatik olarak JSON formatında (`highscore.json`) kaydedilir ve oyun tekrar açıldığında yüklenir.
- **Ses Efektleri**: Kanat çırpma, puan kazanma ve çarpma durumlarında anlık ses geri bildirimleri (M tuşu ile sessize alınabilir).
- **Duraklatma ve Yeniden Başlatma**: İstenildiğinde oyunu duraklatıp devam ettirebilme veya tek tuşla sıfırlama.

---

## 🛠️ Kullanılan Teknolojiler

- **Programlama Dili**: C# 13.0
- **Çalışma Zamanı**: .NET 10.0 (Windows Desktop SDK)
- **Arayüz & Grafik Çerçevesi**: Windows Forms (WinForms) & GDI+ (`System.Drawing`)
- **Veri Saklama**: `System.Text.Json` (JSON Serialization/Deserialization)
- **Sürüm Kontrol**: Git & GitHub

---

## 🏛️ Nesne Tabanlı Programlama (OOP) Mimarisi

Proje, temiz kod (Clean Code) ve SOLID ilkelerine uygun katmanlı bir mimariye sahiptir:

```
FlappyBird/
├── Core/
│   ├── GameEngine.cs       # Oyun döngüsü, fizik ve durum yönetimi
│   ├── GameState.cs        # Oyun durum numaralandırması (FSM)
│   ├── ICollidable.cs      # Çarpışma arayüzü (Soyutlama - Abstraction)
│   ├── ScoreManager.cs     # Skor takibi, madalyalar ve JSON kayıt (Kapsülleme)
│   └── SoundManager.cs     # Ses efektleri yöneticisi
├── Entities/
│   ├── GameObject.cs       # Tüm varlıkların soyut temel sınıfı (Kalıtım)
│   ├── Bird.cs             # Kuş fiziği, animasyonu ve çizimi (Çok Biçimlilik)
│   ├── Pipe.cs             # Tekil boru varlığı
│   ├── PipePair.cs         # Boru çifti kompozisyonu (Composition)
│   └── Ground.cs           # Kayan sonsuz zemin dokusu
├── Rendering/
│   └── SpriteRenderer.cs   # Vektörel arka plan, paneller ve madalya çizimleri
├── Forms/
│   └── MainForm.cs         # Windows Forms penceresi ve kullanıcı girişleri
├── screenshots/            # Uygulama ekran görüntüleri
├── Program.cs              # Uygulama giriş noktası
├── FlappyBird.csproj       # Proje yapılandırma dosyası
└── .gitignore              # Git yoksayma kuralları
```

### OOP Prensiplerinin Uygulanışı:

1. **Soyutlama (Abstraction)**: 
   - `ICollidable` arayüzü ile nesnelerin detaylarına bakılmaksızın çarpışabilirliği standartlaştırılmıştır.
   - `GameObject` sınıfındaki soyut `Draw(Graphics g)` metodu ile her nesnenin kendi çizim biçimini belirlemesi sağlanmıştır.
2. **Kalıtım (Inheritance)**:
   - `Bird`, `Pipe` ve `Ground` sınıfları ortak konum (`X`, `Y`), boyut (`Width`, `Height`), aktiflik ve çarpışma davranışını `GameObject` temel sınıfından devralır.
3. **Kapsülleme (Encapsulation)**:
   - `Bird` sınıfındaki yerçekimi, zıplama kuvveti ve açılar; `ScoreManager` sınıfındaki skor değişkenleri dışarıdan doğrudan müdahaleye kapatılmış, kontrollü metotlar ve property'ler üzerinden erişime açılmıştır.
4. **Çok Biçimlilik (Polymorphism)**:
   - `GameObject` içerisindeki `Update(float deltaTime)` ve `Draw(Graphics g)` metotları her alt sınıfta `override` edilerek kendi davranışlarını sergiler.

---

## 🎮 Kontroller

| Tuş / Eylem | İşlev |
| :--- | :--- |
| **Boşluk (SPACE) / Yukarı Ok / Sol Tık** | Kuşu zıplat (Flap) / Oyuna Başla / Tekrar Oyna |
| **P Tuşu** | Oyunu Duraklat / Devam Ettir (Pause/Resume) |
| **R Tuşu** | Oyunu Yeniden Başlat (Restart) |
| **M Tuşu** | Sesi Aç / Kapat (Mute/Unmute) |
| **ESC Tuşu** | Oyundan Çıkış |

---

## ⚙️ Kurulum ve Çalıştırma Adımları

### Gereksinimler
- [.NET 10.0 SDK](https://dotnet.microsoft.com/download) veya [.NET 8.0/9.0 SDK] kurulu olmalıdır.
- Windows İşletim Sistemi.

### 1. Depoyu Klonlayın
```bash
git clone https://github.com/<kullanici-adiniz>/FlappyBird.git
cd FlappyBird
```

### 2. Projeyi Derleyin
```bash
dotnet build
```

### 3. Oyunu Çalıştırın
```bash
dotnet run
```

*(İsteğe bağlı olarak Visual Studio üzerinden `FlappyBird.csproj` dosyasını açıp doğrudan `F5` tuşu ile de çalıştırabilirsiniz.)*

---

## 👤 Geliştirici

- **Öğrenci**: [Adınız Soyadınız]
- **Ders**: Nesne Tabanlı Programlama
- **Teslim Tarihi**: Kasım 2026
