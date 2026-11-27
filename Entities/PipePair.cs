using System.Drawing;
using FlappyBird.Core;

namespace FlappyBird.Entities;

/// <summary>
/// Aralarında boşluk (gap) olan bir çift boruyu (üst ve alt) kapsülleyen sınıf.
/// Nesne yönelimli tasarımda kompozisyon (Composition) prensibini gösterir.
/// </summary>
public class PipePair
{
    private readonly Pipe _topPipe;
    private readonly Pipe _bottomPipe;
    private float _x;
    private bool _hasScored;

    public const int PipeWidth = 62;
    public const int DefaultGap = 135;

    public float X => _x;
    public Pipe TopPipe => _topPipe;
    public Pipe BottomPipe => _bottomPipe;

    /// <summary>
    /// Oyuncu kuşu bu boru çiftinin arasından geçirdiğinde true olur (puan verildiğini işaretler).
    /// </summary>
    public bool HasScored
    {
        get => _hasScored;
        set => _hasScored = value;
    }

    /// <summary>
    /// Borunun ekranın solundan çıkıp çıkmadığını belirtir.
    /// </summary>
    public bool IsOffScreen => _x + PipeWidth < -10;

    public PipePair(float x, int gapTopY, int gapHeight, int groundY)
    {
        _x = x;
        _hasScored = false;

        // Üst boru (ekranın tepesinden boşluğun başlangıcına kadar)
        int topHeight = gapTopY;
        _topPipe = new Pipe(x, 0, PipeWidth, topHeight, isTopPipe: true);

        // Alt boru (boşluğun bitişinden zemine kadar)
        int bottomY = gapTopY + gapHeight;
        int bottomHeight = Math.Max(0, groundY - bottomY);
        _bottomPipe = new Pipe(x, bottomY, PipeWidth, bottomHeight, isTopPipe: false);
    }

    /// <summary>
    /// Boru çiftini yatayda sola doğru kaydırır.
    /// </summary>
    public void Update(float deltaTime, float speed)
    {
        _x -= speed * deltaTime;
        _topPipe.X = _x;
        _bottomPipe.X = _x;
    }

    /// <summary>
    /// Üst ve alt boruları çizer.
    /// </summary>
    public void Draw(Graphics g)
    {
        _topPipe.Draw(g);
        _bottomPipe.Draw(g);
    }

    /// <summary>
    /// Kuşun bu borulardan herhangi birine çarpıp çarpmadığını test eder.
    /// </summary>
    public bool CheckCollision(ICollidable bird)
    {
        return _topPipe.CheckCollision(bird) || _bottomPipe.CheckCollision(bird);
    }
}
