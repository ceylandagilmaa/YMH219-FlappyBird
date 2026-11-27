using System.Drawing;
using System.Drawing.Drawing2D;
using FlappyBird.Core;

namespace FlappyBird.Entities;

/// <summary>
/// Oyuncunun kontrol ettiği Kuş sınıfı.
/// GameObject temel sınıfından kalıtım alır ve fizik (yerçekimi, zıplama) ile kanat animasyonunu yönetir.
/// </summary>
public class Bird : GameObject
{
    private float _velocityY;
    private float _rotationAngle;
    private float _animationTime;
    private readonly float _gravity = 980f;        // Yerçekimi ivmesi (px/sn^2)
    private readonly float _jumpStrength = -340f;   // Zıplama gücü (yukarı doğru negatif hız)
    private readonly float _maxFallSpeed = 550f;    // Maksimum düşme hızı terminal sınırı
    private readonly float _startX;
    private readonly float _startY;

    public float VelocityY => _velocityY;
    public float RotationAngle => _rotationAngle;

    /// <summary>
    /// Oyuncuya adil hissettiren daraltılmış çarpışma kutusu (Hitbox).
    /// </summary>
    public override Rectangle Bounds
    {
        get
        {
            // Görsel boyuttan 6 piksel daha küçük iç kutu (daha iyi oyun deneyimi)
            int insetX = 5;
            int insetY = 5;
            return new Rectangle(
                (int)X + insetX,
                (int)Y + insetY,
                Math.Max(1, Width - (insetX * 2)),
                Math.Max(1, Height - (insetY * 2))
            );
        }
    }

    public Bird(float startX, float startY) 
        : base(startX, startY, 34, 24)
    {
        _startX = startX;
        _startY = startY;
        Reset();
    }

    /// <summary>
    /// Kuşun pozisyonunu ve fizik değerlerini başlangıç durumuna döndürür.
    /// </summary>
    public void Reset()
    {
        X = _startX;
        Y = _startY;
        _velocityY = 0;
        _rotationAngle = 0;
        _animationTime = 0;
        IsActive = true;
    }

    /// <summary>
    /// Oyuncu tuşa bastığında kuşu zıplatır (yukarı impuls verir).
    /// </summary>
    public void Flap()
    {
        _velocityY = _jumpStrength;
    }

    /// <summary>
    /// Kuşun fizik simülasyonunu ve animasyonunu günceller.
    /// </summary>
    public override void Update(float deltaTime)
    {
        if (!IsActive) return;

        // Yerçekimi etkisi
        _velocityY += _gravity * deltaTime;
        if (_velocityY > _maxFallSpeed)
        {
            _velocityY = _maxFallSpeed;
        }

        // Pozisyonu güncelle
        Y += _velocityY * deltaTime;

        // Dönüş açısını hıza göre hesapla (yukarı bakarken -25 derece, düşerken 70 dereceye kadar döner)
        if (_velocityY < 0)
        {
            // Zıplarken burnu hızla yukarı diker
            _rotationAngle = Math.Max(-28f, _rotationAngle - (400f * deltaTime));
        }
        else
        {
            // Düşerken burnu kademeli olarak aşağı eğer
            _rotationAngle = Math.Min(75f, _rotationAngle + (280f * deltaTime));
        }

        // Kanat çırpma animasyonu zamanlayıcısı
        _animationTime += deltaTime * 12f;
    }

    /// <summary>
    /// Kuşun retro arcade tarzındaki görselini GDI+ ile çizer.
    /// Açıya göre döndürülmüş matris kullanır.
    /// </summary>
    public override void Draw(Graphics g)
    {
        // Önceki grafik dönüşüm matrisini sakla
        GraphicsState state = g.Save();

        // Kuşun merkez noktasına göre dönme matrisi oluştur
        float centerX = X + Width / 2f;
        float centerY = Y + Height / 2f;
        g.TranslateTransform(centerX, centerY);
        g.RotateTransform(_rotationAngle);
        g.TranslateTransform(-centerX, -centerY);

        // Çizim kalitesi
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Kuş gövdesi (Sarı / Altın tonu)
        Rectangle bodyRect = new Rectangle((int)X, (int)Y, Width - 6, Height);
        using (LinearGradientBrush bodyBrush = new LinearGradientBrush(
            bodyRect,
            Color.FromArgb(255, 235, 59),
            Color.FromArgb(251, 192, 45),
            LinearGradientMode.Vertical))
        {
            g.FillEllipse(bodyBrush, bodyRect);
        }

        using (Pen outlinePen = new Pen(Color.FromArgb(60, 40, 20), 2))
        {
            g.DrawEllipse(outlinePen, bodyRect);
        }

        // Karın aydınlatması (Açık krem)
        Rectangle bellyRect = new Rectangle((int)X + 4, (int)Y + Height / 2 - 2, (Width - 6) / 2, Height / 2);
        using (SolidBrush bellyBrush = new SolidBrush(Color.FromArgb(255, 249, 196)))
        {
            g.FillEllipse(bellyBrush, bellyRect);
        }

        // Göz (Büyük beyaz daire + siyah gözbebeği)
        int eyeSize = 10;
        int eyeX = (int)X + Width - 16;
        int eyeY = (int)Y + 2;
        using (SolidBrush whiteBrush = new SolidBrush(Color.White))
        {
            g.FillEllipse(whiteBrush, eyeX, eyeY, eyeSize, eyeSize);
        }
        using (Pen eyePen = new Pen(Color.FromArgb(40, 40, 40), 1.5f))
        {
            g.DrawEllipse(eyePen, eyeX, eyeY, eyeSize, eyeSize);
        }
        // Gözbebeği
        using (SolidBrush pupilBrush = new SolidBrush(Color.Black))
        {
            g.FillEllipse(pupilBrush, eyeX + 4, eyeY + 2, 4, 5);
        }
        // Göz parıltısı
        using (SolidBrush glintBrush = new SolidBrush(Color.White))
        {
            g.FillEllipse(glintBrush, eyeX + 4, eyeY + 2, 1.5f, 1.5f);
        }

        // Gaga (Turuncu / Kırmızımsı)
        Point[] beakPoints = new Point[]
        {
            new Point((int)X + Width - 10, (int)Y + 8),
            new Point((int)X + Width + 5, (int)Y + 12),
            new Point((int)X + Width - 8, (int)Y + 16)
        };
        using (SolidBrush beakBrush = new SolidBrush(Color.FromArgb(244, 81, 30)))
        {
            g.FillPolygon(beakBrush, beakPoints);
        }
        using (Pen beakPen = new Pen(Color.FromArgb(191, 54, 12), 1.5f))
        {
            g.DrawPolygon(beakPen, beakPoints);
            // Dudak çizgisi
            g.DrawLine(beakPen, (int)X + Width - 8, (int)Y + 12, (int)X + Width + 3, (int)Y + 12);
        }

        // Kanat ve Kanat Hareketi (Sinüs dalgası ile çırpma animasyonu)
        float wingCycle = (float)Math.Sin(_animationTime);
        int wingYOffset = (int)(wingCycle * 4f);
        Rectangle wingRect = new Rectangle((int)X + 4, (int)Y + 7 + wingYOffset, 14, 10);
        using (SolidBrush wingBrush = new SolidBrush(Color.White))
        {
            g.FillEllipse(wingBrush, wingRect);
        }
        using (Pen wingPen = new Pen(Color.FromArgb(120, 100, 40), 1.5f))
        {
            g.DrawEllipse(wingPen, wingRect);
        }

        // Grafik matrisini eski haline getir
        g.Restore(state);
    }
}
