using System;
using System.Drawing;

namespace YMH219_FlappyBird.Models
{
    /// <summary>
    /// Oyuncunun kontrol ettiği kuş nesnesi. Konum, dikey hız, yer çekimi ve çarpışma kutusunu yönetir.
    /// </summary>
    public class Bird
    {
        public float X { get; private set; }
        public float Y { get; private set; }
        public int Width { get; }
        public int Height { get; }

        public float Velocity { get; private set; }
        public float Gravity { get; set; }
        public float JumpStrength { get; set; }
        public float MaxFallSpeed { get; set; } = 11.5f;

        private int _wingFrameCounter;
        public bool WingUp => (_wingFrameCounter / 6) % 2 == 0;

        public RectangleF Bounds => new RectangleF(X + 4, Y + 4, Width - 8, Height - 8);

        public Bird(float startX, float startY, int width = 38, int height = 28)
        {
            X = startX;
            Y = startY;
            Width = width;
            Height = height;
            Gravity = 0.52f;
            JumpStrength = -8.2f;
            Velocity = 0f;
        }

        public void Jump()
        {
            Velocity = JumpStrength;
            _wingFrameCounter = 0;
        }

        public void ApplyPhysics()
        {
            Velocity = Math.Min(Velocity + Gravity, MaxFallSpeed);
            Y += Velocity;
            _wingFrameCounter++;
        }

        public void ClampToCeiling(float minY)
        {
            if (Y < minY)
            {
                Y = minY;
                if (Velocity < 0)
                {
                    Velocity = 0;
                }
            }
        }

        public void Reset(float startX, float startY)
        {
            X = startX;
            Y = startY;
            Velocity = 0f;
            _wingFrameCounter = 0;
        }
    }
}
