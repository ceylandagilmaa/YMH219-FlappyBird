using System.Media;

namespace FlappyBird.Core;

/// <summary>
/// Oyun içi ses efektlerini (Zıplama, Puan, Çarpma, Oyun Sonu) yöneten sınıf.
/// Arka planda çalışarak UI akışını dondurmaz.
/// </summary>
public class SoundManager
{
    private bool _isMuted = false;

    public bool IsMuted
    {
        get => _isMuted;
        set => _isMuted = value;
    }

    public void ToggleMute()
    {
        _isMuted = !_isMuted;
    }

    /// <summary>
    /// Kuş kanat çırptığında kısa ses efekti çalar.
    /// </summary>
    public void PlayFlap()
    {
        if (_isMuted) return;
        PlayAsync(() =>
        {
            try
            {
                Console.Beep(880, 45); // A5 notası
            }
            catch
            {
                SystemSounds.Asterisk.Play();
            }
        });
    }

    /// <summary>
    /// Borudan geçip puan kazanıldığında sevinç sesi çalar.
    /// </summary>
    public void PlayScore()
    {
        if (_isMuted) return;
        PlayAsync(() =>
        {
            try
            {
                Console.Beep(1046, 50); // C6
                Console.Beep(1318, 70); // E6
            }
            catch
            {
                SystemSounds.Beep.Play();
            }
        });
    }

    /// <summary>
    /// Kuş bir boruya çarptığında çalar.
    /// </summary>
    public void PlayHit()
    {
        if (_isMuted) return;
        PlayAsync(() =>
        {
            try
            {
                Console.Beep(440, 80);
                Console.Beep(220, 120);
            }
            catch
            {
                SystemSounds.Hand.Play();
            }
        });
    }

    private void PlayAsync(Action action)
    {
        ThreadPool.QueueUserWorkItem(_ =>
        {
            try
            {
                action();
            }
            catch
            {
                // Ses aygıtı bulunamayan ortamlarda sessizce devam et
            }
        });
    }
}
