using System.Text.Json;

namespace FlappyBird.Core;

public enum MedalType
{
    None,
    Bronze,
    Silver,
    Gold,
    Platinum
}

/// <summary>
/// Skor yönetimi ve yüksek skorun kalıcı olarak JSON dosyasında saklanmasından sorumlu sınıf.
/// Kapsülleme (Encapsulation) ve Olay Tabanlı Programlama (Events / Observer) ilkelerini gösterir.
/// </summary>
public class ScoreManager
{
    private int _currentScore;
    private int _highScore;
    private readonly string _saveFilePath;

    public int CurrentScore => _currentScore;
    public int HighScore => _highScore;

    public event Action<int>? OnScoreChanged;
    public event Action<int>? OnNewHighScore;

    public ScoreManager(string? saveFilePath = null)
    {
        _saveFilePath = saveFilePath ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "highscore.json");
        LoadHighScore();
    }

    /// <summary>
    /// Skora puan ekler ve gerekirse en yüksek skoru günceller.
    /// </summary>
    public void AddScore(int amount = 1)
    {
        _currentScore += amount;
        OnScoreChanged?.Invoke(_currentScore);

        if (_currentScore > _highScore)
        {
            _highScore = _currentScore;
            OnNewHighScore?.Invoke(_highScore);
            SaveHighScore();
        }
    }

    /// <summary>
    /// Yeni oyun başladığında mevcut skoru sıfırlar.
    /// </summary>
    public void ResetCurrentScore()
    {
        _currentScore = 0;
        OnScoreChanged?.Invoke(_currentScore);
    }

    /// <summary>
    /// Mevcut skora göre hak kazanılan madalyayı döndürür.
    /// </summary>
    public MedalType GetCurrentMedal()
    {
        if (_currentScore >= 40) return MedalType.Platinum;
        if (_currentScore >= 30) return MedalType.Gold;
        if (_currentScore >= 20) return MedalType.Silver;
        if (_currentScore >= 10) return MedalType.Bronze;
        return MedalType.None;
    }

    /// <summary>
    /// En yüksek skoru JSON dosyasından okur.
    /// </summary>
    public void LoadHighScore()
    {
        try
        {
            if (File.Exists(_saveFilePath))
            {
                string json = File.ReadAllText(_saveFilePath);
                var data = JsonSerializer.Deserialize<ScoreData>(json);
                if (data != null)
                {
                    _highScore = data.HighScore;
                }
            }
        }
        catch
        {
            // Okuma hatası durumunda skoru 0 kabul et
            _highScore = 0;
        }
    }

    /// <summary>
    /// En yüksek skoru JSON dosyasına kaydeder.
    /// </summary>
    public void SaveHighScore()
    {
        try
        {
            var data = new ScoreData { HighScore = _highScore, LastUpdated = DateTime.Now };
            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_saveFilePath, json);
        }
        catch
        {
            // Dosyaya yazma hatası oyunu durdurmamalıdır
        }
    }

    private class ScoreData
    {
        public int HighScore { get; set; }
        public DateTime LastUpdated { get; set; }
    }
}
