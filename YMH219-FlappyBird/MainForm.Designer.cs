using System.Drawing;
using System.Windows.Forms;
using YMH219_FlappyBird.Controls;

namespace YMH219_FlappyBird
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer? components = null;
        private Panel topPanel = null!;
        private Label lblScore = null!;
        private Label lblHighScore = null!;
        private Label lblLevel = null!;
        private Label lblDifficulty = null!;
        private ComboBox cmbDifficulty = null!;
        private CheckBox chkSound = null!;
        private Button btnPause = null!;
        private Button btnRestart = null!;
        private GameCanvas gameCanvas = null!;
        private System.Windows.Forms.Timer gameTimer = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            topPanel = new Panel();
            lblScore = new Label();
            lblHighScore = new Label();
            lblLevel = new Label();
            lblDifficulty = new Label();
            cmbDifficulty = new ComboBox();
            chkSound = new CheckBox();
            btnPause = new Button();
            btnRestart = new Button();
            gameCanvas = new GameCanvas();
            gameTimer = new System.Windows.Forms.Timer(components);

            topPanel.SuspendLayout();
            SuspendLayout();

            // topPanel
            topPanel.BackColor = Color.FromArgb(24, 34, 48);
            topPanel.Dock = DockStyle.Top;
            topPanel.Height = 56;
            topPanel.Padding = new Padding(12, 8, 12, 8);
            topPanel.Controls.Add(lblScore);
            topPanel.Controls.Add(lblHighScore);
            topPanel.Controls.Add(lblLevel);
            topPanel.Controls.Add(lblDifficulty);
            topPanel.Controls.Add(cmbDifficulty);
            topPanel.Controls.Add(chkSound);
            topPanel.Controls.Add(btnPause);
            topPanel.Controls.Add(btnRestart);

            // lblScore
            lblScore.AutoSize = true;
            lblScore.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblScore.ForeColor = Color.White;
            lblScore.Location = new Point(14, 17);
            lblScore.Text = "Skor: 0";

            // lblHighScore
            lblHighScore.AutoSize = true;
            lblHighScore.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblHighScore.ForeColor = Color.FromArgb(255, 213, 79);
            lblHighScore.Location = new Point(108, 18);
            lblHighScore.Text = "En Yüksek: 0";

            // lblLevel
            lblLevel.AutoSize = true;
            lblLevel.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblLevel.ForeColor = Color.FromArgb(176, 196, 222);
            lblLevel.Location = new Point(236, 19);
            lblLevel.Text = "Seviye: 1 | Hız: 3.8";

            // lblDifficulty
            lblDifficulty.AutoSize = true;
            lblDifficulty.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblDifficulty.ForeColor = Color.White;
            lblDifficulty.Location = new Point(392, 19);
            lblDifficulty.Text = "Zorluk:";

            // cmbDifficulty
            cmbDifficulty.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDifficulty.Font = new Font("Segoe UI", 9F);
            cmbDifficulty.Location = new Point(442, 15);
            cmbDifficulty.Size = new Size(76, 25);
            cmbDifficulty.TabStop = false;
            cmbDifficulty.SelectedIndexChanged += CmbDifficulty_SelectedIndexChanged;

            // chkSound
            chkSound.AutoSize = true;
            chkSound.Checked = true;
            chkSound.Font = new Font("Segoe UI", 9F);
            chkSound.ForeColor = Color.White;
            chkSound.Location = new Point(528, 18);
            chkSound.TabStop = false;
            chkSound.Text = "Ses";
            chkSound.CheckedChanged += ChkSound_CheckedChanged;

            // btnPause
            btnPause.BackColor = Color.FromArgb(52, 73, 94);
            btnPause.FlatStyle = FlatStyle.Flat;
            btnPause.FlatAppearance.BorderSize = 0;
            btnPause.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPause.ForeColor = Color.White;
            btnPause.Location = new Point(584, 13);
            btnPause.Size = new Size(88, 30);
            btnPause.TabStop = false;
            btnPause.Text = "Duraklat";
            btnPause.Click += BtnPause_Click;

            // btnRestart
            btnRestart.BackColor = Color.FromArgb(46, 160, 67);
            btnRestart.FlatStyle = FlatStyle.Flat;
            btnRestart.FlatAppearance.BorderSize = 0;
            btnRestart.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRestart.ForeColor = Color.White;
            btnRestart.Location = new Point(680, 13);
            btnRestart.Size = new Size(104, 30);
            btnRestart.TabStop = false;
            btnRestart.Text = "Yeni Oyun";
            btnRestart.Click += BtnRestart_Click;

            // gameCanvas
            gameCanvas.Dock = DockStyle.Fill;
            gameCanvas.BackColor = Color.FromArgb(135, 206, 235);
            gameCanvas.Paint += GameCanvas_Paint;
            gameCanvas.MouseDown += GameCanvas_MouseDown;

            // gameTimer (yaklaşık 60 FPS)
            gameTimer.Interval = 16;
            gameTimer.Tick += GameTimer_Tick;

            // MainForm
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 560);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 - Flappy Bird";
            Controls.Add(gameCanvas);
            Controls.Add(topPanel);
            KeyDown += MainForm_KeyDown;
            PreviewKeyDown += MainForm_PreviewKeyDown;

            topPanel.ResumeLayout(false);
            topPanel.PerformLayout();
            ResumeLayout(false);
        }
    }
}
