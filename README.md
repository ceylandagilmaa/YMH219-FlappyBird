# YMH219 - Flappy Bird Masaüstü Oyunu

Bu proje, **Nesne Tabanlı Programlama (YMH 219)** dersi ek uygulama ödevi kapsamında C# ve .NET (Windows Forms) kullanılarak geliştirilmiş bir masaüstü **Flappy Bird** oyunudur. Oyun; nesne yönelimli programlama prensipleri (Kalıtım, Kapsülleme, Çok Biçimlilik ve Soyutlama), olay tabanlı yönetim (Event-Driven Programming) ve çift arabellekli (Double Buffered) 60 FPS grafik motoru mimarisi ile sıfırdan geliştirilmiştir.

---

## 📸 Ekran Görüntüleri

| 1. Oynanış ve Seviye Ekranı (Gameplay) | 2. Oyun Bitti ve Madalya Tablosu (Game Over) |
| :---: | :---: |
| ![Gameplay](screenshots/gameplay.png) | ![Game Over](screenshots/gameover.png) |

---

## 🛠️ Kullanılan Teknoloji ve NuGet Paketleri

- **Programlama Dili**: C# (.NET 10.0 / Windows Forms)
- **Arayüz & Grafik Çerçevesi**: Windows Forms & GDI+ (`System.Drawing`, `System.Drawing.Drawing2D`)
- **Veri Saklama**: `System.Text.Json` (JSON Serialization)
- **Ek Paketler**: Harici bağımlılık gerektirmeksizin saf .NET BCL (Base Class Library) bileşenleri ile hafif ve hızlı mimari.

---

## 🚀 Uygulamanın Temel Özellikleri

- **Asgari Gereksinimler**:
  - Kuş klavye (`SPACE` / `Yukarı Ok` / `Sol Fare Tıkı`) ile kanat çırpar ve yerçekimi ivmesiyle aşağı süzülür.
  - Engeller (çift borular) sağdan sola doğru kayar ve ekrandan çıktığında rastgele yüksekliklerle yeniden üretilir.
  - Borulara veya zemine çarpıldığında oyun anında durur ve Game Over paneli gösterilir.
  - Boruların arasından başarıyla geçildikçe skor artar.
  - `R` tuşu veya buton ile tek hamlede "Yeniden Başlat / Yeni Oyun" yapılabilir.
  - Hız, skor ve oyun durumları `GameEngine`, `ScoreManager` ve `Bird` sınıfları üzerinden kapsüllenerek yönetilir.

- **İsteğe Bağlı Geliştirmeler (Föy Kapsamında Eksiksiz Eklendi)**:
  - 💾 **Kalıcı Yüksek Skor**: En yüksek skor `highscore.json` dosyasına otomatik kaydedilir ve oyun açıldığında geri yüklenir.
  - ⚡ **Seviye ve Hız Artışı**: Her 5 skorda bir seviye atlanır (`SEVİYE 1`, `SEVİYE 2`...) ve oyunun yatay akış hızı kademeli olarak artar.
  - 🔊 **Ses Efektleri**: Kanat çırpma, skor kazanma ve çarpma durumları için arka plan ses efektleri mevcuttur (`M` tuşu ile kapatılabilir).
  - 🏅 **Madalya Ödül Sistemi**: Skora göre Bronz, Gümüş, Altın ve Platin madalya kazanımı.

---

## 🏛️ Nesne Tabanlı Programlama (OOP) Mimarisi

- **Soyutlama (Abstraction)**: Çarpışma algılama arayüzü `ICollidable` ve soyut temel sınıf `GameObject`.
- **Kalıtım (Inheritance)**: `Bird`, `Pipe` ve `Ground` sınıfları ortak konum (`X`, `Y`), boyut (`Width`, `Height`) ve aktiflik özelliklerini `GameObject`'ten devralır.
- **Kapsülleme (Encapsulation)**: Fizik değişkenleri (yerçekimi, hız), madalya ve skor bilgileri `private` alanlarla saklanıp kontrollü property'ler ile dışarı açılmıştır.
- **Çok Biçimlilik (Polymorphism)**: `Update(float deltaTime)` ve `Draw(Graphics g)` metotları her türemiş sınıfta özelleştirilmiştir.
- **Bileşim (Composition)**: `PipePair` sınıfı iki adet `Pipe` nesnesini bir araya getirerek boşluk ve skor geçişini koordine eder.

---

## 🎮 Kontroller

| Tuş / Eylem | İşlev |
| :--- | :--- |
| **Boşluk (SPACE) / Yukarı Ok / Sol Tık** | Kuşu zıplat (Flap) / Oyunu Başlat |
| **P Tuşu** | Oyunu Duraklat / Devam Ettir (Pause/Resume) |
| **R Tuşu** | Oyunu Yeniden Başlat (Restart) |
| **M Tuşu** | Sesi Aç / Kapat (Mute/Unmute) |
| **ESC Tuşu** | Oyundan Çıkış |

---

## ⚙️ Kurulum ve Çalıştırma Adımları

1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/<kullanici-adiniz>/YMH219-FlappyBird.git
   cd YMH219-FlappyBird
   ```
2. Projeyi derleyin:
   ```bash
   dotnet build
   ```
3. Uygulamayı çalıştırın:
   ```bash
   dotnet run
   ```

---

## 📌 Bilinen Sınırlamalar / Geliştirme Notları

- Oyun penceresi yeniden boyutlandırılamaz (FixedSingle) olarak tasarlanmıştır; bu sayede retro piksel ve fizik koordinatları tüm ekranlarda sabit ve dengeli kalır.
- Ses efektleri Windows dahili ses sistemi üzerinden asenkron çalışır; ses kartı olmayan veya kısıtlı ortamlarda oyun çökmeden sessiz modda çalışmaya devam eder.
- Gelecek versiyonlar için boruların yanı sıra hareketli bulut/gece teması ve ekstra engeller eklenebilir.

---

## 👤 Öğrenci Bilgileri

- **Adı Soyadı**: [Adınız Soyadınız]
- **Öğrenci Numarası**: [Öğrenci Numaranız]
- **Ders**: Nesne Tabanlı Programlama (YMH 219)
- **Dönem**: 2026 Güz
