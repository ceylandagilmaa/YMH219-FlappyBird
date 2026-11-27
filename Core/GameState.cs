namespace FlappyBird.Core;

/// <summary>
/// Oyunun anlık durumunu belirten numaralandırma (State Pattern / FSM temeli).
/// </summary>
public enum GameState
{
    /// <summary>
    /// Oyun başlamaya hazır, oyuncunun tuşa basmasını bekliyor.
    /// </summary>
    Ready,

    /// <summary>
    /// Kuş uçuyor, engeller hareket ediyor, oyun aktif.
    /// </summary>
    Playing,

    /// <summary>
    /// Oyun duraklatıldı.
    /// </summary>
    Paused,

    /// <summary>
    /// Kuş bir engele veya zemine çarptı, oyun bitti.
    /// </summary>
    GameOver
}
