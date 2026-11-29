using System;
using System.Drawing;

namespace YMH219_FlappyBird.Models
{
    /// <summary>
    /// Üst ve alt borudan oluşan tek bir engel çiftini temsil eder.
    /// </summary>
    public class PipePair
    {
        public float X { get; private set; }
        public int Width { get; }
        public int GapY { get; private set; }
        public int GapHeight { get; private set; }
        public bool Passed { get; set; }

        private readonly int _playAreaHeight;

        public RectangleF TopBounds => new RectangleF(X, 0, Width, GapY);

        public RectangleF BottomBounds => new RectangleF(
            X,
            GapY + GapHeight,
            Width,
            Math.Max(0, _playAreaHeight - (GapY + GapHeight)));

        public PipePair(float startX, int width, int gapHeight, int playAreaHeight, Random rng)
        {
            X = startX;
            Width = width;
            GapHeight = gapHeight;
            _playAreaHeight = playAreaHeight;
            RandomizeGap(rng);
        }

        public void MoveLeft(float speed)
        {
            X -= speed;
        }

        public bool IsOffScreen()
        {
            return X + Width < 0;
        }

        public void Reposition(float newX, int gapHeight, Random rng)
        {
            X = newX;
            GapHeight = gapHeight;
            Passed = false;
            RandomizeGap(rng);
        }

        private void RandomizeGap(Random rng)
        {
            const int margin = 65;
            int minGapY = margin;
            int maxGapY = Math.Max(minGapY + 10, _playAreaHeight - GapHeight - margin);
            GapY = rng.Next(minGapY, maxGapY);
        }
    }
}
