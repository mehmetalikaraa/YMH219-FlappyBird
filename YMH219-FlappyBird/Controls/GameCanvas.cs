using System.Windows.Forms;

namespace YMH219_FlappyBird.Controls
{
    /// <summary>
    /// Titreşimsiz (flicker-free) 2D çizim için DoubleBuffered etkin özel Panel kontrolü.
    /// </summary>
    public class GameCanvas : Panel
    {
        public GameCanvas()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer,
                true);
        }
    }
}
