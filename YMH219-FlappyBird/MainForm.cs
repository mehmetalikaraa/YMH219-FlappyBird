using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using YMH219_FlappyBird.Models;
using YMH219_FlappyBird.Services;

namespace YMH219_FlappyBird
{
    public partial class MainForm : Form
    {
        private readonly GameEngine _engine;
        private readonly SoundService _soundService;
        private bool _isInitializing = true;

        public MainForm()
        {
            InitializeComponent();

            var highScoreService = new HighScoreService();
            _soundService = new SoundService { IsEnabled = true };

            int playWidth = ClientSize.Width;
            int playHeight = ClientSize.Height - topPanel.Height;
            _engine = new GameEngine(playWidth, playHeight, groundHeight: 68, highScoreService, _soundService);
            _engine.StateChanged += UpdateHud;

            cmbDifficulty.DataSource = Enum.GetValues(typeof(DifficultyLevel));
            cmbDifficulty.SelectedItem = DifficultyLevel.Orta;
            _isInitializing = false;

            UpdateHud();
            gameTimer.Start();
        }

        /// <summary>
        /// Form üzerindeki buton veya ComboBox odaktayken bile Space/Yukarı tuşlarının
        /// her zaman oyun kontrolüne gitmesini sağlar.
        /// </summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Space || keyData == Keys.Up || keyData == Keys.W)
            {
                HandleJumpInput();
                return true;
            }

            if (keyData == Keys.R)
            {
                RestartGame();
                return true;
            }

            if (keyData == Keys.P)
            {
                _engine.TogglePause();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void MainForm_PreviewKeyDown(object? sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up)
            {
                e.IsInputKey = true;
            }
        }

        private void MainForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up || e.KeyCode == Keys.W)
            {
                HandleJumpInput();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.R)
            {
                RestartGame();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.P)
            {
                _engine.TogglePause();
                e.Handled = true;
            }
        }

        private void GameCanvas_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                HandleJumpInput();
            }
        }

        private void HandleJumpInput()
        {
            ActiveControl = null;

            if (_engine.Status == GameStatus.GameOver)
            {
                RestartGame();
                return;
            }

            if (_engine.Status == GameStatus.Paused)
            {
                _engine.TogglePause();
                return;
            }

            _engine.Flap();
            gameCanvas.Invalidate();
        }

        private void RestartGame()
        {
            ActiveControl = null;
            _engine.ResetGame();
            gameCanvas.Invalidate();
        }

        private void GameTimer_Tick(object? sender, EventArgs e)
        {
            _engine.UpdateFrame();
            gameCanvas.Invalidate();
        }

        private void UpdateHud()
        {
            lblScore.Text = $"Skor: {_engine.Score}";
            lblHighScore.Text = $"En Yüksek: {_engine.HighScore}";
            lblLevel.Text = $"Seviye: {_engine.Level} | Hız: {_engine.CurrentPipeSpeed:0.0}";
            btnPause.Text = _engine.Status == GameStatus.Paused ? "Devam Et" : "Duraklat";
            btnPause.Enabled = _engine.Status == GameStatus.Playing || _engine.Status == GameStatus.Paused;
        }

        private void CmbDifficulty_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isInitializing)
            {
                return;
            }

            if (cmbDifficulty.SelectedItem is DifficultyLevel selected)
            {
                _engine.SetDifficulty(selected);
                ActiveControl = null;
                gameCanvas.Invalidate();
            }
        }

        private void ChkSound_CheckedChanged(object? sender, EventArgs e)
        {
            _soundService.IsEnabled = chkSound.Checked;
            ActiveControl = null;
        }

        private void BtnPause_Click(object? sender, EventArgs e)
        {
            _engine.TogglePause();
            ActiveControl = null;
            gameCanvas.Invalidate();
        }

        private void BtnRestart_Click(object? sender, EventArgs e)
        {
            RestartGame();
        }

        private void GameCanvas_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            DrawBackground(g);
            DrawPipes(g);
            DrawGround(g);
            DrawBird(g);
            DrawOverlayIfNeeded(g);
        }

        private void DrawBackground(Graphics g)
        {
            Rectangle skyRect = new Rectangle(0, 0, _engine.CanvasWidth, _engine.PlayAreaHeight);
            using (var skyBrush = new LinearGradientBrush(
                skyRect,
                Color.FromArgb(100, 181, 246),
                Color.FromArgb(207, 238, 255),
                LinearGradientMode.Vertical))
            {
                g.FillRectangle(skyBrush, skyRect);
            }

            // Dekoratif bulutlar
            using (var cloudBrush = new SolidBrush(Color.FromArgb(215, 255, 255, 255)))
            {
                DrawCloud(g, cloudBrush, 90, 58, 1.0f);
                DrawCloud(g, cloudBrush, 350, 92, 0.85f);
                DrawCloud(g, cloudBrush, 610, 52, 1.1f);
            }
        }

        private static void DrawCloud(Graphics g, Brush brush, float x, float y, float scale)
        {
            g.FillEllipse(brush, x, y, 54 * scale, 30 * scale);
            g.FillEllipse(brush, x + 22 * scale, y - 12 * scale, 48 * scale, 36 * scale);
            g.FillEllipse(brush, x + 46 * scale, y, 44 * scale, 28 * scale);
        }

        private void DrawPipes(Graphics g)
        {
            using (var pipeBrush = new SolidBrush(Color.FromArgb(56, 168, 72)))
            using (var highlightBrush = new SolidBrush(Color.FromArgb(98, 206, 112)))
            using (var capBrush = new SolidBrush(Color.FromArgb(46, 148, 60)))
            using (var borderPen = new Pen(Color.FromArgb(28, 94, 38), 2f))
            {
                foreach (PipePair pipe in _engine.Pipes)
                {
                    RectangleF top = pipe.TopBounds;
                    RectangleF bottom = pipe.BottomBounds;

                    // Üst boru gövdesi
                    g.FillRectangle(pipeBrush, top);
                    g.FillRectangle(highlightBrush, top.X + 7, top.Y, 10, top.Height);
                    g.DrawRectangle(borderPen, top.X, top.Y, top.Width, top.Height);

                    // Üst boru başlığı
                    RectangleF topCap = new RectangleF(top.X - 5, Math.Max(0, top.Bottom - 22), top.Width + 10, 22);
                    g.FillRectangle(capBrush, topCap);
                    g.DrawRectangle(borderPen, topCap.X, topCap.Y, topCap.Width, topCap.Height);

                    // Alt boru gövdesi
                    g.FillRectangle(pipeBrush, bottom);
                    g.FillRectangle(highlightBrush, bottom.X + 7, bottom.Y, 10, bottom.Height);
                    g.DrawRectangle(borderPen, bottom.X, bottom.Y, bottom.Width, bottom.Height);

                    // Alt boru başlığı
                    RectangleF bottomCap = new RectangleF(bottom.X - 5, bottom.Y, bottom.Width + 10, 22);
                    g.FillRectangle(capBrush, bottomCap);
                    g.DrawRectangle(borderPen, bottomCap.X, bottomCap.Y, bottomCap.Width, bottomCap.Height);
                }
            }
        }

        private void DrawGround(Graphics g)
        {
            int groundY = _engine.PlayAreaHeight;

            using (var dirtBrush = new SolidBrush(Color.FromArgb(222, 198, 134)))
            using (var grassBrush = new SolidBrush(Color.FromArgb(104, 184, 62)))
            using (var stripeBrush = new SolidBrush(Color.FromArgb(84, 156, 48)))
            using (var linePen = new Pen(Color.FromArgb(62, 118, 34), 2f))
            {
                g.FillRectangle(dirtBrush, 0, groundY, _engine.CanvasWidth, _engine.GroundHeight);
                g.FillRectangle(grassBrush, 0, groundY, _engine.CanvasWidth, 18);

                for (float x = -_engine.GroundOffset; x < _engine.CanvasWidth + 36; x += 36)
                {
                    PointF[] stripe =
                    {
                        new PointF(x, groundY),
                        new PointF(x + 16, groundY),
                        new PointF(x + 8, groundY + 18),
                        new PointF(x - 8, groundY + 18)
                    };
                    g.FillPolygon(stripeBrush, stripe);
                }

                g.DrawLine(linePen, 0, groundY, _engine.CanvasWidth, groundY);
                g.DrawLine(linePen, 0, groundY + 18, _engine.CanvasWidth, groundY + 18);
            }
        }

        private void DrawBird(Graphics g)
        {
            Bird bird = _engine.Bird;
            float cx = bird.X + bird.Width / 2f;
            float cy = bird.Y + bird.Height / 2f;
            float angle = Math.Clamp(bird.Velocity * 4.2f, -28f, 65f);

            GraphicsState state = g.Save();
            g.TranslateTransform(cx, cy);
            g.RotateTransform(angle);

            RectangleF bodyRect = new RectangleF(-bird.Width / 2f, -bird.Height / 2f, bird.Width, bird.Height);

            using (var bodyBrush = new SolidBrush(Color.FromArgb(255, 202, 40)))
            using (var bellyBrush = new SolidBrush(Color.FromArgb(255, 236, 153)))
            using (var wingBrush = new SolidBrush(Color.FromArgb(245, 166, 35)))
            using (var beakBrush = new SolidBrush(Color.FromArgb(239, 83, 45)))
            using (var outlinePen = new Pen(Color.FromArgb(92, 58, 12), 2f))
            {
                // Gövde
                g.FillEllipse(bodyBrush, bodyRect);
                g.FillEllipse(bellyBrush, -8, 1, 18, 10);
                g.DrawEllipse(outlinePen, bodyRect);

                // Kanat (yukarı/aşağı animasyonlu)
                float wingY = bird.WingUp ? -4f : 2f;
                RectangleF wingRect = new RectangleF(-12, wingY, 16, 10);
                g.FillEllipse(wingBrush, wingRect);
                g.DrawEllipse(outlinePen, wingRect);

                // Göz
                g.FillEllipse(Brushes.White, 5, -9, 10, 10);
                g.DrawEllipse(outlinePen, 5, -9, 10, 10);
                g.FillEllipse(Brushes.Black, 9, -6, 4, 4);

                // Gaga
                PointF[] beak =
                {
                    new PointF(bird.Width / 2f - 2, -2),
                    new PointF(bird.Width / 2f + 10, 2),
                    new PointF(bird.Width / 2f - 2, 6)
                };
                g.FillPolygon(beakBrush, beak);
                g.DrawPolygon(outlinePen, beak);
            }

            g.Restore(state);
        }

        private void DrawOverlayIfNeeded(Graphics g)
        {
            if (_engine.Status == GameStatus.Playing)
            {
                return;
            }

            using (var dimBrush = new SolidBrush(Color.FromArgb(120, 15, 23, 35)))
            using (var cardBrush = new SolidBrush(Color.FromArgb(242, 255, 255, 255)))
            using (var cardBorder = new Pen(Color.FromArgb(30, 41, 59), 2f))
            using (var titleFont = new Font("Segoe UI", 22F, FontStyle.Bold))
            using (var subtitleFont = new Font("Segoe UI", 11F, FontStyle.Regular))
            using (var accentFont = new Font("Segoe UI", 12F, FontStyle.Bold))
            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.FillRectangle(dimBrush, 0, 0, _engine.CanvasWidth, _engine.CanvasHeight);

                RectangleF card = new RectangleF(
                    (_engine.CanvasWidth - 380) / 2f,
                    (_engine.PlayAreaHeight - 190) / 2f,
                    380,
                    190);

                g.FillRectangle(cardBrush, card);
                g.DrawRectangle(cardBorder, card.X, card.Y, card.Width, card.Height);

                if (_engine.Status == GameStatus.Ready)
                {
                    g.DrawString("FLAPPY BIRD", titleFont, Brushes.DarkSlateBlue, new RectangleF(card.X, card.Y + 20, card.Width, 45), sf);
                    g.DrawString("Başlamak için SPACE, Yukarı Ok veya Sol Tık", subtitleFont, Brushes.DimGray, new RectangleF(card.X, card.Y + 78, card.Width, 35), sf);
                    g.DrawString("P: Duraklat   |   R: Yeniden Başlat", accentFont, Brushes.Teal, new RectangleF(card.X, card.Y + 125, card.Width, 35), sf);
                }
                else if (_engine.Status == GameStatus.Paused)
                {
                    g.DrawString("DURAKLATILDI", titleFont, Brushes.DarkOrange, new RectangleF(card.X, card.Y + 35, card.Width, 45), sf);
                    g.DrawString("Devam etmek için SPACE veya P tuşuna basın", subtitleFont, Brushes.DimGray, new RectangleF(card.X, card.Y + 100, card.Width, 40), sf);
                }
                else if (_engine.Status == GameStatus.GameOver)
                {
                    g.DrawString("GAME OVER", titleFont, Brushes.Crimson, new RectangleF(card.X, card.Y + 18, card.Width, 45), sf);
                    g.DrawString($"Skor: {_engine.Score}   |   En Yüksek: {_engine.HighScore}", accentFont, Brushes.Black, new RectangleF(card.X, card.Y + 75, card.Width, 35), sf);
                    g.DrawString("Yeniden başlamak için SPACE, R veya 'Yeni Oyun'", subtitleFont, Brushes.DimGray, new RectangleF(card.X, card.Y + 122, card.Width, 40), sf);
                }
            }
        }
    }
}
