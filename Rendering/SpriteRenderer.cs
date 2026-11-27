using System.Drawing;
using System.Drawing.Drawing2D;
using FlappyBird.Core;

namespace FlappyBird.Rendering;

/// <summary>
/// Oyun içi arayüz (UI), retro arka plan, skor paneli ve madalyaların çiziminden sorumlu yardımcı sınıf.
/// </summary>
public static class SpriteRenderer
{
    private static readonly Font TitleFont = new Font("Impact", 34, FontStyle.Regular);
    private static readonly Font LargeScoreFont = new Font("Impact", 42, FontStyle.Regular);
    private static readonly Font SubScoreFont = new Font("Impact", 20, FontStyle.Regular);
    private static readonly Font UiFont = new Font("Segoe UI", 12, FontStyle.Bold);

    /// <summary>
    /// Gökyüzü degrade geçişini ve arka plandaki bulutları çizer.
    /// </summary>
    public static void DrawBackground(System.Drawing.Graphics g, int width, int groundY)
    {
        // Gökyüzü degradesi (Açık camgöbeği -> açık mavi)
        Rectangle skyRect = new Rectangle(0, 0, width, groundY);
        using (LinearGradientBrush skyBrush = new LinearGradientBrush(
            skyRect,
            Color.FromArgb(78, 192, 202),
            Color.FromArgb(179, 229, 252),
            LinearGradientMode.Vertical))
        {
            g.FillRectangle(skyBrush, skyRect);
        }

        // Arka plandaki uzak şehir/tepe silüeti
        DrawCitySkyline(g, width, groundY);

        // Dekoratif bulutlar
        DrawCloud(g, 40, 80, 70);
        DrawCloud(g, 190, 140, 85);
        DrawCloud(g, 310, 60, 65);
    }

    private static void DrawCitySkyline(System.Drawing.Graphics g, int width, int groundY)
    {
        int baseY = groundY - 60;
        using (SolidBrush hillBrush = new SolidBrush(Color.FromArgb(165, 214, 167)))
        {
            g.FillEllipse(hillBrush, -30, baseY + 10, 220, 110);
            g.FillEllipse(hillBrush, 140, baseY + 20, 260, 120);
            g.FillEllipse(hillBrush, 320, baseY + 5, 200, 100);
        }

        // Koyu tepe çizgisi
        using (Pen hillPen = new Pen(Color.FromArgb(129, 199, 132), 2))
        {
            g.DrawArc(hillPen, -30, baseY + 10, 220, 110, 180, 180);
            g.DrawArc(hillPen, 140, baseY + 20, 260, 120, 180, 180);
            g.DrawArc(hillPen, 320, baseY + 5, 200, 100, 180, 180);
        }
    }

    private static void DrawCloud(System.Drawing.Graphics g, int x, int y, int size)
    {
        using (SolidBrush cloudBrush = new SolidBrush(Color.FromArgb(210, 255, 255, 255)))
        {
            g.FillEllipse(cloudBrush, x, y, size, (int)(size * 0.6f));
            g.FillEllipse(cloudBrush, x + (size * 0.25f), y - (size * 0.25f), size * 0.7f, size * 0.7f);
            g.FillEllipse(cloudBrush, x + (size * 0.5f), y, size * 0.6f, (int)(size * 0.55f));
        }
    }

    /// <summary>
    /// Oyun sırasında ekranın üst ortasında büyük skor sayısını ve mevcut seviyeyi çizer.
    /// </summary>
    public static void DrawPlayingScore(System.Drawing.Graphics g, int score, int screenWidth, int level = 1)
    {
        string text = score.ToString();
        SizeF size = g.MeasureString(text, LargeScoreFont);
        float x = (screenWidth - size.Width) / 2f;
        float y = 45f;

        // Dış siyah gölge / kontur efekti
        for (int ox = -3; ox <= 3; ox++)
        {
            for (int oy = -3; oy <= 3; oy++)
            {
                if (ox == 0 && oy == 0) continue;
                using (SolidBrush shadow = new SolidBrush(Color.FromArgb(160, 0, 0, 0)))
                {
                    g.DrawString(text, LargeScoreFont, shadow, x + ox, y + oy);
                }
            }
        }

        // İç beyaz yazı
        using (SolidBrush whiteBrush = new SolidBrush(Color.White))
        {
            g.DrawString(text, LargeScoreFont, whiteBrush, x, y);
        }

        // Seviye Rozeti (İsteğe bağlı özellik)
        string levelText = $"SEVİYE {level}";
        using (SolidBrush lvlBg = new SolidBrush(Color.FromArgb(140, 0, 0, 0)))
        {
            g.FillRectangle(lvlBg, (screenWidth - 90) / 2, 18, 90, 22);
        }
        using (SolidBrush lvlText = new SolidBrush(Color.FromArgb(255, 235, 59)))
        {
            StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(levelText, UiFont, lvlText, new RectangleF((screenWidth - 90) / 2, 18, 90, 22), sf);
        }
    }

    /// <summary>
    /// Başlangıç ekranındaki "Hazır mısın?" ve yönlendirmeleri çizer.
    /// </summary>
    public static void DrawReadyScreen(System.Drawing.Graphics g, int width, int height)
    {
        string title = "FLAPPY BIRD";
        SizeF titleSize = g.MeasureString(title, TitleFont);
        float tx = (width - titleSize.Width) / 2f;
        float ty = 140f;

        // Başlık gölgesi
        using (SolidBrush shadow = new SolidBrush(Color.FromArgb(60, 40, 20)))
        {
            g.DrawString(title, TitleFont, shadow, tx + 3, ty + 3);
        }
        using (LinearGradientBrush titleBrush = new LinearGradientBrush(
            new RectangleF(tx, ty, titleSize.Width, titleSize.Height),
            Color.FromArgb(255, 179, 0),
            Color.FromArgb(255, 235, 59),
            LinearGradientMode.Vertical))
        {
            g.DrawString(title, TitleFont, titleBrush, tx, ty);
        }

        // Başlama talimatı kutusu
        int panelW = 240;
        int panelH = 110;
        int px = (width - panelW) / 2;
        int py = 310;

        using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(200, 255, 255, 255)))
        {
            g.FillRectangle(bgBrush, px, py, panelW, panelH);
        }
        using (Pen borderPen = new Pen(Color.FromArgb(70, 70, 70), 2))
        {
            g.DrawRectangle(borderPen, px, py, panelW, panelH);
        }

        using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(40, 40, 40)))
        {
            StringFormat sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            string instruct = "Zıplamak için SPACE veya Tıkla\n\n[P] Duraklat  |  [R] Yeniden";
            g.DrawString(instruct, UiFont, textBrush, new RectangleF(px, py, panelW, panelH), sf);
        }
    }

    /// <summary>
    /// Oyun bittiğinde skor, en iyi skor ve madalyayı gösteren paneli çizer.
    /// </summary>
    public static void DrawGameOverPanel(System.Drawing.Graphics g, int currentScore, int highScore, MedalType medal, int width, int height)
    {
        // Yarı saydam karar efekti
        using (SolidBrush dimBrush = new SolidBrush(Color.FromArgb(100, 0, 0, 0)))
        {
            g.FillRectangle(dimBrush, 0, 0, width, height);
        }

        // Game Over Başlığı
        string title = "GAME OVER";
        SizeF tSize = g.MeasureString(title, TitleFont);
        float tx = (width - tSize.Width) / 2f;
        float ty = 120f;

        using (SolidBrush shadow = new SolidBrush(Color.FromArgb(120, 20, 20)))
        {
            g.DrawString(title, TitleFont, shadow, tx + 3, ty + 3);
        }
        using (LinearGradientBrush tBrush = new LinearGradientBrush(
            new RectangleF(tx, ty, tSize.Width, tSize.Height),
            Color.FromArgb(229, 57, 53),
            Color.FromArgb(255, 112, 67),
            LinearGradientMode.Vertical))
        {
            g.DrawString(title, TitleFont, tBrush, tx, ty);
        }

        // Skor Tablosu Paneli
        int cardW = 280;
        int cardH = 170;
        int cx = (width - cardW) / 2;
        int cy = 195;

        // Kart arka planı
        Rectangle cardRect = new Rectangle(cx, cy, cardW, cardH);
        using (LinearGradientBrush cardBrush = new LinearGradientBrush(
            cardRect,
            Color.FromArgb(238, 230, 195),
            Color.FromArgb(215, 200, 160),
            LinearGradientMode.Vertical))
        {
            g.FillRectangle(cardBrush, cardRect);
        }
        using (Pen cardBorder = new Pen(Color.FromArgb(85, 60, 30), 4))
        {
            g.DrawRectangle(cardBorder, cardRect);
        }

        // Madalya alanı
        int medalBoxX = cx + 22;
        int medalBoxY = cy + 45;
        int medalBoxSize = 56;
        Rectangle medalBox = new Rectangle(medalBoxX, medalBoxY, medalBoxSize, medalBoxSize);
        using (SolidBrush mbBrush = new SolidBrush(Color.FromArgb(180, 165, 130)))
        {
            g.FillRectangle(mbBrush, medalBox);
        }
        using (Pen mbPen = new Pen(Color.FromArgb(90, 70, 40), 2))
        {
            g.DrawRectangle(mbPen, medalBox);
        }

        // Madalya çizimi
        DrawMedal(g, medalBoxX + (medalBoxSize / 2), medalBoxY + (medalBoxSize / 2), medal);

        // Skor Yazıları
        using (SolidBrush labelBrush = new SolidBrush(Color.FromArgb(198, 80, 30)))
        {
            g.DrawString("MEDAL", UiFont, labelBrush, medalBoxX + 3, cy + 20);
            g.DrawString("SCORE", UiFont, labelBrush, cx + 140, cy + 22);
            g.DrawString("BEST", UiFont, labelBrush, cx + 140, cy + 85);
        }

        using (SolidBrush scoreValBrush = new SolidBrush(Color.FromArgb(40, 40, 40)))
        {
            g.DrawString(currentScore.ToString(), SubScoreFont, scoreValBrush, cx + 160, cy + 46);
            g.DrawString(highScore.ToString(), SubScoreFont, scoreValBrush, cx + 160, cy + 109);
        }

        // Yeniden Başlama Butonu / Yönergesi
        int btnW = 200;
        int btnH = 46;
        int bx = (width - btnW) / 2;
        int by = cy + cardH + 25;

        Rectangle btnRect = new Rectangle(bx, by, btnW, btnH);
        using (LinearGradientBrush btnBrush = new LinearGradientBrush(
            btnRect,
            Color.FromArgb(255, 167, 38),
            Color.FromArgb(239, 108, 0),
            LinearGradientMode.Vertical))
        {
            g.FillRectangle(btnBrush, btnRect);
        }
        using (Pen btnPen = new Pen(Color.White, 2.5f))
        {
            g.DrawRectangle(btnPen, btnRect);
        }

        using (SolidBrush btnTextBrush = new SolidBrush(Color.White))
        {
            StringFormat sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            g.DrawString("TEKRAR OYNA [SPACE / R]", UiFont, btnTextBrush, btnRect, sf);
        }
    }

    private static void DrawMedal(System.Drawing.Graphics g, int centerX, int centerY, MedalType medal)
    {
        if (medal == MedalType.None) return;

        Color mainColor;
        Color rimColor;
        Color lightColor;

        switch (medal)
        {
            case MedalType.Bronze:
                mainColor = Color.FromArgb(205, 127, 50);
                rimColor = Color.FromArgb(140, 80, 30);
                lightColor = Color.FromArgb(235, 165, 95);
                break;
            case MedalType.Silver:
                mainColor = Color.FromArgb(192, 192, 192);
                rimColor = Color.FromArgb(120, 120, 120);
                lightColor = Color.FromArgb(235, 235, 235);
                break;
            case MedalType.Gold:
                mainColor = Color.FromArgb(255, 215, 0);
                rimColor = Color.FromArgb(200, 150, 0);
                lightColor = Color.FromArgb(255, 245, 160);
                break;
            case MedalType.Platinum:
            default:
                mainColor = Color.FromArgb(178, 235, 242);
                rimColor = Color.FromArgb(77, 208, 225);
                lightColor = Color.FromArgb(224, 247, 250);
                break;
        }

        int radius = 20;
        Rectangle rect = new Rectangle(centerX - radius, centerY - radius, radius * 2, radius * 2);

        using (LinearGradientBrush mBrush = new LinearGradientBrush(rect, lightColor, mainColor, LinearGradientMode.ForwardDiagonal))
        {
            g.FillEllipse(mBrush, rect);
        }
        using (Pen rPen = new Pen(rimColor, 3))
        {
            g.DrawEllipse(rPen, rect);
        }
        // Parlama yıldızı
        using (SolidBrush starBrush = new SolidBrush(Color.White))
        {
            g.FillEllipse(starBrush, centerX - 4, centerY - 4, 8, 8);
        }
    }

    /// <summary>
    /// Oyun duraklatıldığında gösterilen ekran paneli.
    /// </summary>
    public static void DrawPauseScreen(System.Drawing.Graphics g, int width, int height)
    {
        using (SolidBrush dimBrush = new SolidBrush(Color.FromArgb(130, 0, 0, 0)))
        {
            g.FillRectangle(dimBrush, 0, 0, width, height);
        }

        string text = "DURAKLATILDI";
        SizeF size = g.MeasureString(text, TitleFont);
        float x = (width - size.Width) / 2f;
        float y = (height - size.Height) / 2f - 20;

        using (SolidBrush shadow = new SolidBrush(Color.Black))
        {
            g.DrawString(text, TitleFont, shadow, x + 3, y + 3);
        }
        using (SolidBrush whiteBrush = new SolidBrush(Color.White))
        {
            g.DrawString(text, TitleFont, whiteBrush, x, y);
        }

        string resume = "Devam etmek için [P] veya [SPACE]'e basınız";
        SizeF rSize = g.MeasureString(resume, UiFont);
        float rx = (width - rSize.Width) / 2f;
        float ry = y + size.Height + 15;

        using (SolidBrush rBrush = new SolidBrush(Color.FromArgb(230, 230, 230)))
        {
            g.DrawString(resume, UiFont, rBrush, rx, ry);
        }
    }
}
