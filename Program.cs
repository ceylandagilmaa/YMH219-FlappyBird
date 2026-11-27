using System.Drawing.Imaging;
using FlappyBird.Core;
using FlappyBird.Entities;
using FlappyBird.Forms;

namespace FlappyBird;

static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        // Eğer argüman olarak ekran görüntüsü oluşturma istendiyse
        if (args.Length > 0 && (args[0] == "--generate-screenshots" || args[0] == "-s"))
        {
            GenerateScreenshots();
            return;
        }

        try
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
        catch (Exception ex)
        {
            File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "crash.log"), ex.ToString());
            MessageBox.Show(ex.Message, "Flappy Bird Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// GitHub README ve dokümantasyon için doğrudan oyun motoru ile yüksek kaliteli ekran görüntüleri üretir.
    /// </summary>
    public static void GenerateScreenshots()
    {
        int width = 380;
        int height = 580;
        string screenshotDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "screenshots");
        if (!Directory.Exists(screenshotDir))
        {
            // Eğer BaseDirectory içinde yoksa proje kökündeki screenshots klasörüne yaz
            string projectRoot = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", ".."));
            screenshotDir = Path.Combine(projectRoot, "screenshots");
            Directory.CreateDirectory(screenshotDir);
        }

        // 1. OYNANIŞ EKRAN GÖRÜNTÜSÜ (Gameplay)
        using (Bitmap bmp = new Bitmap(width, height))
        using (System.Drawing.Graphics g = System.Drawing.Graphics.FromImage(bmp))
        {
            var engine = new GameEngine(width, height);
            engine.HandleFlap(); // Playing moduna geç

            // Boruları ve kuşu estetik bir konuma yerleştir
            engine.Bird.X = 85;
            engine.Bird.Y = 220;

            // Arka arkaya 2 boru çifti ekle
            var pipeField = typeof(GameEngine).GetField("_pipes", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var pipes = pipeField?.GetValue(engine) as List<PipePair>;
            if (pipes != null)
            {
                pipes.Clear();
                // 1. Boru (Kuş tam içinden geçmiş)
                var p1 = new PipePair(40, 160, PipePair.DefaultGap, engine.GroundY);
                p1.HasScored = true;
                pipes.Add(p1);

                // 2. Boru (Önünde yaklaşıyor)
                var p2 = new PipePair(230, 130, PipePair.DefaultGap, engine.GroundY);
                pipes.Add(p2);
            }

            engine.ScoreManager.AddScore(5); // Skor: 5

            engine.Draw(g);
            string gameplayPath = Path.Combine(screenshotDir, "gameplay.png");
            bmp.Save(gameplayPath, ImageFormat.Png);
            Console.WriteLine($"[BAŞARILI] Oynanış ekran görüntüsü kaydedildi: {gameplayPath}");
        }

        // 2. OYUN BİTTİ EKRAN GÖRÜNTÜSÜ (Game Over)
        using (Bitmap bmp = new Bitmap(width, height))
        using (System.Drawing.Graphics g = System.Drawing.Graphics.FromImage(bmp))
        {
            var engine = new GameEngine(width, height);
            engine.HandleFlap();

            // Yüksek skorları ve madalyayı ayarla
            engine.ScoreManager.AddScore(18); // Skor 18 (Gümüş Madalya)

            // Kuşu yere çarpmış konumlandır
            engine.Bird.X = 140;
            engine.Bird.Y = engine.GroundY - engine.Bird.Height;

            // Durumu Game Over yap
            var stateField = typeof(GameEngine).GetField("_state", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            stateField?.SetValue(engine, GameState.GameOver);

            engine.Draw(g);
            string gameOverPath = Path.Combine(screenshotDir, "gameover.png");
            bmp.Save(gameOverPath, ImageFormat.Png);
            Console.WriteLine($"[BAŞARILI] Oyun Bitti ekran görüntüsü kaydedildi: {gameOverPath}");
        }
    }
}
