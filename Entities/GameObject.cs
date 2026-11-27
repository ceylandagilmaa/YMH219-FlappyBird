using System.Drawing;
using FlappyBird.Core;

namespace FlappyBird.Entities;

/// <summary>
/// Oyun dünyasındaki tüm varlıkların (Kuş, Boru, Zemin vb.) türetildiği soyut temel sınıf.
/// Kalıtım (Inheritance), Soyutlama (Abstraction) ve Kapsülleme (Encapsulation) ilkelerini uygular.
/// </summary>
public abstract class GameObject : ICollidable
{
    private float _x;
    private float _y;
    private int _width;
    private int _height;
    private bool _isActive = true;

    /// <summary>
    /// Nesnenin X koordinatı.
    /// </summary>
    public float X
    {
        get => _x;
        set => _x = value;
    }

    /// <summary>
    /// Nesnenin Y koordinatı.
    /// </summary>
    public float Y
    {
        get => _y;
        set => _y = value;
    }

    /// <summary>
    /// Nesnenin piksel cinsinden genişliği.
    /// </summary>
    public int Width
    {
        get => _width;
        set => _width = Math.Max(0, value);
    }

    /// <summary>
    /// Nesnenin piksel cinsinden yüksekliği.
    /// </summary>
    public int Height
    {
        get => _height;
        set => _height = Math.Max(0, value);
    }

    /// <summary>
    /// Nesnenin aktiflik durumu.
    /// </summary>
    public bool IsActive
    {
        get => _isActive;
        set => _isActive = value;
    }

    /// <summary>
    /// Çarpışma hesaplamalarında kullanılan dikdörtgen sınır (ICollidable).
    /// </summary>
    public virtual Rectangle Bounds => new Rectangle((int)_x, (int)_y, _width, _height);

    protected GameObject(float x, float y, int width, int height)
    {
        _x = x;
        _y = y;
        _width = width;
        _height = height;
    }

    /// <summary>
    /// Nesnenin fizik ve mantık durumunu günceller.
    /// Çok biçimlilik (Polymorphism) ile alt sınıflar tarafından ezilebilir (override).
    /// </summary>
    /// <param name="deltaTime">İki kare arasında geçen süre (saniye cinsinden).</param>
    public virtual void Update(float deltaTime)
    {
    }

    /// <summary>
    /// Nesneyi ekrana çizen soyut metot. Her alt sınıf kendi çizim mantığını uygulamak zorundadır.
    /// </summary>
    /// <param name="g">GDI+ çizim yüzeyi.</param>
    public abstract void Draw(Graphics g);

    /// <summary>
    /// Diğer çarpışabilir nesneyle kesişim kontrolü yapar.
    /// </summary>
    public virtual bool CheckCollision(ICollidable other)
    {
        if (!IsActive) return false;
        return Bounds.IntersectsWith(other.Bounds);
    }
}
