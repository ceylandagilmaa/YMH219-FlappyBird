using System.Drawing;

namespace FlappyBird.Core;

/// <summary>
/// Çarpışma algılama yeteneğine sahip nesneler için soyut arayüz (Interface/Abstraction).
/// </summary>
public interface ICollidable
{
    /// <summary>
    /// Nesnenin dünya koordinatlarındaki sınır dikdörtgeni.
    /// </summary>
    Rectangle Bounds { get; }

    /// <summary>
    /// Belirtilen diğer nesneyle çarpışma olup olmadığını test eder.
    /// </summary>
    bool CheckCollision(ICollidable other);
}
