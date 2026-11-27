using System.Drawing;
using System.Drawing.Drawing2D;
using FlappyBird.Core;

namespace FlappyBird.Entities;

/// <summary>
/// Tek bir boruyu (üst veya alt) temsil eden sınıf.
/// GameObject temel sınıfından kalıtım alır.
/// </summary>
public class Pipe : GameObject
{
    private readonly bool _isTopPipe;
    private const int CapHeight = 24;
    private const int CapOverhang = 3;

    public bool IsTopPipe => _isTopPipe;

    public Pipe(float x, float y, int width, int height, bool isTopPipe)
        : base(x, y, width, height)
    {
        _isTopPipe = isTopPipe;
    }

    /// <summary>
    /// Borunun hassas çarpışma sınırlarını hesaplar (başlık çıkıntısı dahil).
    /// </summary>
    public override Rectangle Bounds
    {
        get
        {
            // Ana gövde sınırları
            return new Rectangle((int)X, (int)Y, Width, Height);
        }
    }

    /// <summary>
    /// Boruyu ve şapkasını (collar) retro arcade stilinde çizer.
    /// </summary>
    public override void Draw(Graphics g)
    {
        if (Height <= 0 || Width <= 0) return;

        g.SmoothingMode = SmoothingMode.None; // Piksel/retro hissi için keskin kenarlar

        // Ana renkler
        Color pipeBodyDark = Color.FromArgb(46, 125, 50);
        Color pipeBodyMid = Color.FromArgb(102, 187, 106);
        Color pipeBodyLight = Color.FromArgb(165, 214, 167);
        Color pipeOutline = Color.FromArgb(27, 94, 32);

        Rectangle bodyRect;
        Rectangle capRect;

        if (_isTopPipe)
        {
            // Üst boru: Gövde yukarıda, şapka en altta
            int bodyH = Math.Max(0, Height - CapHeight);
            bodyRect = new Rectangle((int)X, (int)Y, Width, bodyH);
            capRect = new Rectangle((int)X - CapOverhang, (int)Y + bodyH, Width + (CapOverhang * 2), CapHeight);
        }
        else
        {
            // Alt boru: Şapka en üstte, gövde aşağıda
            capRect = new Rectangle((int)X - CapOverhang, (int)Y, Width + (CapOverhang * 2), CapHeight);
            int bodyH = Math.Max(0, Height - CapHeight);
            bodyRect = new Rectangle((int)X, (int)Y + CapHeight, Width, bodyH);
        }

        // Gövdeyi doldur
        if (bodyRect.Height > 0)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(
                new Rectangle(bodyRect.X, bodyRect.Y, bodyRect.Width, 10),
                pipeBodyLight,
                pipeBodyDark,
                LinearGradientMode.Horizontal))
            {
                ColorBlend blend = new ColorBlend(4);
                blend.Colors = new Color[] { pipeBodyDark, pipeBodyLight, pipeBodyMid, pipeBodyDark };
                blend.Positions = new float[] { 0f, 0.25f, 0.7f, 1.0f };
                brush.InterpolationColors = blend;
                g.FillRectangle(brush, bodyRect);
            }
            using (Pen pen = new Pen(pipeOutline, 2))
            {
                g.DrawRectangle(pen, bodyRect);
            }
        }

        // Şapkayı doldur
        using (LinearGradientBrush brush = new LinearGradientBrush(
            new Rectangle(capRect.X, capRect.Y, capRect.Width, 10),
            pipeBodyLight,
            pipeBodyDark,
            LinearGradientMode.Horizontal))
        {
            ColorBlend blend = new ColorBlend(4);
            blend.Colors = new Color[] { pipeBodyDark, pipeBodyLight, pipeBodyMid, pipeBodyDark };
            blend.Positions = new float[] { 0f, 0.25f, 0.7f, 1.0f };
            brush.InterpolationColors = blend;
            g.FillRectangle(brush, capRect);
        }
        using (Pen pen = new Pen(pipeOutline, 2))
        {
            g.DrawRectangle(pen, capRect);
        }

        // İç parlaklık çizgisi (Retro efekt)
        using (Pen highlightPen = new Pen(Color.FromArgb(120, 255, 255, 255), 2))
        {
            int hX = (int)X + 8;
            g.DrawLine(highlightPen, hX, (int)Y, hX, (int)Y + Height);
        }
    }
}
