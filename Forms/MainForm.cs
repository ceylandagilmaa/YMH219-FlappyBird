using System.Diagnostics;
using FlappyBird.Core;

namespace FlappyBird.Forms;

/// <summary>
/// Oyunun ana penceresi (Windows Forms).
/// Çift arabellekleme (Double Buffering) ile titreşimsiz 60 FPS çizim ve kullanıcı girişlerini yönetir.
/// </summary>
public class MainForm : Form
{
    private const int GameWidth = 380;
    private const int GameHeight = 580;

    private readonly GameEngine _engine;
    private readonly System.Windows.Forms.Timer _gameLoopTimer;
    private readonly Stopwatch _stopwatch;
    private long _lastTimeMs;

    public MainForm()
    {
        // Pencere Temel Ayarları
        Text = "Flappy Bird - Nesne Tabanlı Programlama Ödevi";
        ClientSize = new Size(GameWidth, GameHeight);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.Black;

        // Titreşimi önlemek için Çift Arabellekleme (Double Buffering)
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint |
            ControlStyles.OptimizedDoubleBuffer,
            true);
        DoubleBuffered = true;

        // Oyun Motorunu Başlat
        _engine = new GameEngine(GameWidth, GameHeight);

        // Olay dinleyicileri
        _engine.OnStateChanged += state => Invalidate();

        // Klavye ve Fare Olayları
        KeyDown += MainForm_KeyDown;
        MouseDown += MainForm_MouseDown;

        // Yüksek Çözünürlüklü Zamanlayıcı
        _stopwatch = Stopwatch.StartNew();
        _lastTimeMs = _stopwatch.ElapsedMilliseconds;

        // 60 FPS Oyun Döngüsü (~16 milisaniye)
        _gameLoopTimer = new System.Windows.Forms.Timer();
        _gameLoopTimer.Interval = 16;
        _gameLoopTimer.Tick += GameLoopTimer_Tick;
        _gameLoopTimer.Start();
    }

    private void GameLoopTimer_Tick(object? sender, EventArgs e)
    {
        long currentTimeMs = _stopwatch.ElapsedMilliseconds;
        float deltaTime = (currentTimeMs - _lastTimeMs) / 1000f;
        _lastTimeMs = currentTimeMs;

        // Fizik ve Mantık Güncellemesi
        _engine.Update(deltaTime);

        // Ekranı yeniden çizdir
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        // Tüm çizim motor tarafından yönetilir
        _engine.Draw(e.Graphics);
    }

    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.Space:
            case Keys.Up:
                _engine.HandleFlap();
                e.Handled = true;
                break;

            case Keys.P:
                _engine.TogglePause();
                e.Handled = true;
                break;

            case Keys.R:
                _engine.Restart();
                e.Handled = true;
                break;

            case Keys.M:
                _engine.SoundManager.ToggleMute();
                e.Handled = true;
                break;

            case Keys.Escape:
                Close();
                break;
        }
    }

    private void MainForm_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            _engine.HandleFlap();
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _gameLoopTimer.Stop();
            _gameLoopTimer.Dispose();
        }
        base.Dispose(disposing);
    }
}
