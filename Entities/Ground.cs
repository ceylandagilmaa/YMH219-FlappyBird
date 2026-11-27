using System.Drawing;
using System.Drawing.Drawing2D;

namespace FlappyBird.Entities;

/// <summary>
/// Zemin nesnesi. GameObject'ten türetilmiştir.
/// Hareket hissi vermek için yatayda sürekli kayan (scrolling) retro çim ve toprak dokusu çizer.
/// </summary>
public class Ground : GameObject
{
    private float _scrollOffset;
    private const int GrassHeight = 14;

    public float ScrollOffset => _scrollOffset;

    public Ground(float x, float y, int width, int height)
        : base(x, y, width, height)
    {
    }

    /// <summary>
    /// Zemin dokusunun kaydırma ofsetini günceller.
    /// </summary>
    public void UpdateScroll(float deltaTime, float speed)
    {
        _scrollOffset += speed * deltaTime;
        // 24 piksellik desen periyodunda sıfırla (sonsuz döngü)
        if (_scrollOffset >= 24f)
        {
            _scrollOffset %= 24f;
        }
    }

    /// <summary>
    /// Zemini ve retro desenli çim/toprak dokusunu çizer.
    /// </summary>
    public override void Draw(Graphics g)
    {
        int gY = (int)Y;
        int gW = Width;
        int gH = Height;

        // Üst çim şeridi (Açık yeşil zemin)
        Rectangle grassRect = new Rectangle(0, gY, gW, GrassHeight);
        using (SolidBrush grassBrush = new SolidBrush(Color.FromArgb(115, 191, 46)))
        {
            g.FillRectangle(grassBrush, grassRect);
        }

        // Çim altındaki koyu yeşil çizgi
        using (Pen borderPen = new Pen(Color.FromArgb(85, 140, 32), 2))
        {
            g.DrawLine(borderPen, 0, gY + GrassHeight, gW, gY + GrassHeight);
        }

        // Toprak gövdesi (Açık kahverengi / kum sarısı)
        Rectangle dirtRect = new Rectangle(0, gY + GrassHeight, gW, gH - GrassHeight);
        using (SolidBrush dirtBrush = new SolidBrush(Color.FromArgb(222, 215, 150)))
        {
            g.FillRectangle(dirtBrush, dirtRect);
        }

        // Toprak üzerindeki retro verev çizgiler (hareket hissi için kayan çizgiler)
        using (Pen stripePen = new Pen(Color.FromArgb(190, 180, 110), 3))
        {
            int step = 20;
            for (int x = -40; x < gW + 40; x += step)
            {
                int drawX = (int)(x - _scrollOffset);
                g.DrawLine(stripePen, drawX, gY + GrassHeight + 2, drawX + 12, gY + gH);
            }
        }

        // En üst siyah sınır çizgisi
        using (Pen topPen = new Pen(Color.FromArgb(60, 40, 20), 2))
        {
            g.DrawLine(topPen, 0, gY, gW, gY);
        }
    }
}
