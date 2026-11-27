using System.Drawing;
using FlappyBird.Entities;
using FlappyBird.Rendering;

namespace FlappyBird.Core;

/// <summary>
/// Oyunun ana motoru ve orkestratörü.
/// Fizik döngüsü, çarpışma algılama, boru üretimi ve oyun durum geçişlerini yönetir.
/// </summary>
public class GameEngine
{
    private readonly int _screenWidth;
    private readonly int _screenHeight;
    private readonly int _groundY;

    private readonly Bird _bird;
    private readonly Ground _ground;
    private readonly List<PipePair> _pipes;
    private readonly ScoreManager _scoreManager;
    private readonly SoundManager _soundManager;
    private readonly Random _random;

    private GameState _state;
    private float _pipeSpawnTimer;
    private float _bobTimer;

    private const float PipeSpawnInterval = 1.65f; // Saniye cinsinden yeni boru çıkma sıklığı
    private const float BaseSpeed = 165f;          // Piksel/saniye cinsinden taban hız

    /// <summary>
    /// Seviye ilerledikçe hızı dinamik artıran özellik (İsteğe bağlı föy geliştirmesi).
    /// </summary>
    public int CurrentLevel => (_scoreManager.CurrentScore / 5) + 1;
    public float CurrentSpeed => Math.Min(270f, BaseSpeed + ((CurrentLevel - 1) * 14f));

    public int ScreenWidth => _screenWidth;
    public int ScreenHeight => _screenHeight;
    public int GroundY => _groundY;

    public Bird Bird => _bird;
    public Ground Ground => _ground;
    public IReadOnlyList<PipePair> Pipes => _pipes;
    public ScoreManager ScoreManager => _scoreManager;
    public SoundManager SoundManager => _soundManager;
    public GameState State => _state;

    public event Action<GameState>? OnStateChanged;
    public event Action? OnGameOver;

    public GameEngine(int screenWidth, int screenHeight)
    {
        _screenWidth = screenWidth;
        _screenHeight = screenHeight;
        _groundY = screenHeight - 110;

        _random = new Random();
        _bird = new Bird(65f, _screenHeight / 2.3f);
        _ground = new Ground(0, _groundY, screenWidth, 110);
        _pipes = new List<PipePair>();
        _scoreManager = new ScoreManager();
        _soundManager = new SoundManager();

        _state = GameState.Ready;
    }

    /// <summary>
    /// Oyuncunun zıplama aksiyonunu işler.
    /// </summary>
    public void HandleFlap()
    {
        switch (_state)
        {
            case GameState.Ready:
                _state = GameState.Playing;
                OnStateChanged?.Invoke(_state);
                _bird.Flap();
                _soundManager.PlayFlap();
                break;

            case GameState.Playing:
                _bird.Flap();
                _soundManager.PlayFlap();
                break;

            case GameState.GameOver:
                Restart();
                break;
        }
    }

    /// <summary>
    /// Oyunu duraklatır veya devam ettirir.
    /// </summary>
    public void TogglePause()
    {
        if (_state == GameState.Playing)
        {
            _state = GameState.Paused;
            OnStateChanged?.Invoke(_state);
        }
        else if (_state == GameState.Paused)
        {
            _state = GameState.Playing;
            OnStateChanged?.Invoke(_state);
        }
    }

    /// <summary>
    /// Oyunu başlangıç durumuna sıfırlar.
    /// </summary>
    public void Restart()
    {
        _bird.Reset();
        _pipes.Clear();
        _scoreManager.ResetCurrentScore();
        _pipeSpawnTimer = 0.5f; // İlk boru biraz hızlı gelsin
        _bobTimer = 0f;
        _state = GameState.Ready;
        OnStateChanged?.Invoke(_state);
    }

    /// <summary>
    /// Oyun dünyasının fizik ve mantığını günceller (Game Loop).
    /// </summary>
    public void Update(float deltaTime)
    {
        // Delta time sınırlaması (pencere taşındığında oluşan büyük atlamaları engeller)
        if (deltaTime > 0.05f) deltaTime = 0.05f;

        switch (_state)
        {
            case GameState.Ready:
                UpdateReadyState(deltaTime);
                break;

            case GameState.Playing:
                UpdatePlayingState(deltaTime);
                break;

            case GameState.GameOver:
                UpdateGameOverState(deltaTime);
                break;

            case GameState.Paused:
                // Duraklatıldığında mantık güncellenmez
                break;
        }
    }

    private void UpdateReadyState(float deltaTime)
    {
        // Zemin kaymaya devam eder
        _ground.UpdateScroll(deltaTime, BaseSpeed);

        // Kuş tatlı bir sinüs dalgasıyla havada asılı salınır
        _bobTimer += deltaTime * 5f;
        _bird.Y = (_screenHeight / 2.3f) + ((float)Math.Sin(_bobTimer) * 8f);
    }

    private void UpdatePlayingState(float deltaTime)
    {
        float currentSpeed = CurrentSpeed;

        // Kuş fiziğini güncelle
        _bird.Update(deltaTime);

        // Zemin animasyonunu güncelle
        _ground.UpdateScroll(deltaTime, currentSpeed);

        // Tavan çarpışma kontrolü
        if (_bird.Y < 0)
        {
            _bird.Y = 0;
        }

        // Zemin çarpışma kontrolü
        if (_bird.Bounds.Bottom >= _groundY)
        {
            _bird.Y = _groundY - _bird.Height;
            TriggerGameOver();
            return;
        }

        // Boru oluşturma zamanlayıcısı
        _pipeSpawnTimer += deltaTime;
        if (_pipeSpawnTimer >= PipeSpawnInterval)
        {
            _pipeSpawnTimer = 0;
            SpawnPipe();
        }

        // Boruları güncelle ve çarpışmaları test et
        for (int i = _pipes.Count - 1; i >= 0; i--)
        {
            var pair = _pipes[i];
            pair.Update(deltaTime, currentSpeed);

            // Kuş borunun ortasını geçtiğinde skor kazan
            if (!pair.HasScored && _bird.X > pair.X + (PipePair.PipeWidth / 2f))
            {
                pair.HasScored = true;
                _scoreManager.AddScore(1);
                _soundManager.PlayScore();
            }

            // Çarpışma kontrolü
            if (pair.CheckCollision(_bird))
            {
                TriggerGameOver();
                return;
            }

            // Ekrandan çıkan boruları temizle (Bellek yönetimi)
            if (pair.IsOffScreen)
            {
                _pipes.RemoveAt(i);
            }
        }
    }

    private void UpdateGameOverState(float deltaTime)
    {
        // Kuş yere düşene kadar yerçekimi uygula
        if (_bird.Bounds.Bottom < _groundY)
        {
            _bird.Update(deltaTime);
            if (_bird.Bounds.Bottom >= _groundY)
            {
                _bird.Y = _groundY - _bird.Height;
            }
        }
    }

    private void SpawnPipe()
    {
        // Boşluğun dikeydeki konumu (min 80px, max zemin - 220px)
        int minGapY = 80;
        int maxGapY = Math.Max(minGapY + 20, _groundY - PipePair.DefaultGap - 70);
        int gapTopY = _random.Next(minGapY, maxGapY);

        _pipes.Add(new PipePair(_screenWidth + 10, gapTopY, PipePair.DefaultGap, _groundY));
    }

    private void TriggerGameOver()
    {
        _state = GameState.GameOver;
        _soundManager.PlayHit();
        OnStateChanged?.Invoke(_state);
        OnGameOver?.Invoke();
    }

    /// <summary>
    /// Tüm oyun sahnesini ekrana çizer.
    /// </summary>
    public void Draw(System.Drawing.Graphics g)
    {
        // 1. Arka plan
        SpriteRenderer.DrawBackground(g, _screenWidth, _groundY);

        // 2. Borular
        foreach (var pipe in _pipes)
        {
            pipe.Draw(g);
        }

        // 3. Zemin (Boruların üstüne çizilir)
        _ground.Draw(g);

        // 4. Kuş
        _bird.Draw(g);

        // 5. Duruma göre arayüz katmanı
        switch (_state)
        {
            case GameState.Ready:
                SpriteRenderer.DrawReadyScreen(g, _screenWidth, _screenHeight);
                break;

            case GameState.Playing:
                SpriteRenderer.DrawPlayingScore(g, _scoreManager.CurrentScore, _screenWidth, CurrentLevel);
                break;

            case GameState.Paused:
                SpriteRenderer.DrawPlayingScore(g, _scoreManager.CurrentScore, _screenWidth, CurrentLevel);
                SpriteRenderer.DrawPauseScreen(g, _screenWidth, _screenHeight);
                break;

            case GameState.GameOver:
                SpriteRenderer.DrawGameOverPanel(
                    g,
                    _scoreManager.CurrentScore,
                    _scoreManager.HighScore,
                    _scoreManager.GetCurrentMedal(),
                    _screenWidth,
                    _screenHeight
                );
                break;
        }
    }
}
