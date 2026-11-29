using System;
using System.Collections.Generic;
using System.Linq;
using YMH219_FlappyBird.Models;
using YMH219_FlappyBird.Services;

namespace YMH219_FlappyBird.Models
{
    /// <summary>
    /// Oyun döngüsü, engel yönetimi, zorluk ölçeklemesi, çarpışma kontrolü ve skor yönetimini kapsüller.
    /// </summary>
    public class GameEngine
    {
        private readonly Random _rng = new Random();
        private readonly HighScoreService _highScoreService;
        private readonly SoundService _soundService;

        public int CanvasWidth { get; }
        public int CanvasHeight { get; }
        public int GroundHeight { get; }
        public int PlayAreaHeight => CanvasHeight - GroundHeight;

        public Bird Bird { get; }
        public List<PipePair> Pipes { get; } = new List<PipePair>();

        public GameStatus Status { get; private set; } = GameStatus.Ready;
        public DifficultyLevel Difficulty { get; private set; } = DifficultyLevel.Orta;

        public int Score { get; private set; }
        public int HighScore { get; private set; }
        public int Level => (Score / 5) + 1;
        public float BasePipeSpeed { get; private set; }
        public float CurrentPipeSpeed { get; private set; }
        public float GroundOffset { get; private set; }

        private int _pipeGapHeight;
        private int _pipeSpacing;
        private const int PipeWidth = 68;
        private const int PipeCount = 3;

        public event Action? StateChanged;

        public GameEngine(
            int canvasWidth,
            int canvasHeight,
            int groundHeight,
            HighScoreService highScoreService,
            SoundService soundService)
        {
            CanvasWidth = canvasWidth;
            CanvasHeight = canvasHeight;
            GroundHeight = groundHeight;
            _highScoreService = highScoreService;
            _soundService = soundService;

            Bird = new Bird(130, PlayAreaHeight / 2f - 14);
            HighScore = _highScoreService.LoadHighScore();

            ApplyDifficultySettings(DifficultyLevel.Orta);
            ResetGame();
        }

        public void SetDifficulty(DifficultyLevel difficulty)
        {
            Difficulty = difficulty;
            ApplyDifficultySettings(difficulty);
            ResetGame();
        }

        private void ApplyDifficultySettings(DifficultyLevel difficulty)
        {
            switch (difficulty)
            {
                case DifficultyLevel.Kolay:
                    BasePipeSpeed = 3.2f;
                    _pipeGapHeight = 165;
                    _pipeSpacing = 275;
                    Bird.Gravity = 0.46f;
                    Bird.JumpStrength = -7.8f;
                    break;

                case DifficultyLevel.Zor:
                    BasePipeSpeed = 4.6f;
                    _pipeGapHeight = 128;
                    _pipeSpacing = 235;
                    Bird.Gravity = 0.58f;
                    Bird.JumpStrength = -8.6f;
                    break;

                case DifficultyLevel.Orta:
                default:
                    BasePipeSpeed = 3.8f;
                    _pipeGapHeight = 148;
                    _pipeSpacing = 255;
                    Bird.Gravity = 0.52f;
                    Bird.JumpStrength = -8.2f;
                    break;
            }

            CurrentPipeSpeed = BasePipeSpeed;
        }

        public void ResetGame()
        {
            Score = 0;
            CurrentPipeSpeed = BasePipeSpeed;
            GroundOffset = 0f;
            Status = GameStatus.Ready;

            Bird.Reset(130, PlayAreaHeight / 2f - Bird.Height / 2f);

            Pipes.Clear();
            float firstPipeX = CanvasWidth + 120;
            for (int i = 0; i < PipeCount; i++)
            {
                Pipes.Add(new PipePair(
                    firstPipeX + (i * _pipeSpacing),
                    PipeWidth,
                    _pipeGapHeight,
                    PlayAreaHeight,
                    _rng));
            }

            StateChanged?.Invoke();
        }

        public void Flap()
        {
            if (Status == GameStatus.Ready)
            {
                Status = GameStatus.Playing;
                Bird.Jump();
                _soundService.PlayJump();
                StateChanged?.Invoke();
                return;
            }

            if (Status == GameStatus.Playing)
            {
                Bird.Jump();
                _soundService.PlayJump();
            }
        }

        public void TogglePause()
        {
            if (Status == GameStatus.Playing)
            {
                Status = GameStatus.Paused;
                StateChanged?.Invoke();
            }
            else if (Status == GameStatus.Paused)
            {
                Status = GameStatus.Playing;
                StateChanged?.Invoke();
            }
        }

        public void UpdateFrame()
        {
            if (Status != GameStatus.Playing)
            {
                return;
            }

            Bird.ApplyPhysics();
            Bird.ClampToCeiling(0);

            GroundOffset = (GroundOffset + CurrentPipeSpeed) % 36f;

            // Zemin çarpışma kontrolü
            if (Bird.Bounds.Bottom >= PlayAreaHeight)
            {
                TriggerGameOver();
                return;
            }

            float rightmostX = Pipes.Max(p => p.X);

            foreach (PipePair pipe in Pipes)
            {
                pipe.MoveLeft(CurrentPipeSpeed);

                // Engel çarpışma kontrolü
                if (Bird.Bounds.IntersectsWith(pipe.TopBounds) ||
                    Bird.Bounds.IntersectsWith(pipe.BottomBounds))
                {
                    TriggerGameOver();
                    return;
                }

                // Skor kontrolü
                if (!pipe.Passed && pipe.X + pipe.Width < Bird.X)
                {
                    pipe.Passed = true;
                    IncrementScore();
                }

                // Ekran dışına çıkan engeli en sağa yeniden konumlandır
                if (pipe.IsOffScreen())
                {
                    float nextX = rightmostX + _pipeSpacing;
                    pipe.Reposition(nextX, _pipeGapHeight, _rng);
                    rightmostX = nextX;
                }
            }
        }

        private void IncrementScore()
        {
            Score++;

            // Her 5 puanda kademeli hız artışı (üst sınır ile kontrollü)
            float speedBonus = (Level - 1) * 0.35f;
            CurrentPipeSpeed = Math.Min(BasePipeSpeed + speedBonus, BasePipeSpeed + 3.2f);

            if (Score > HighScore)
            {
                HighScore = Score;
                _highScoreService.SaveHighScore(HighScore);
            }

            _soundService.PlayScore();
            StateChanged?.Invoke();
        }

        private void TriggerGameOver()
        {
            Status = GameStatus.GameOver;
            _soundService.PlayGameOver();
            StateChanged?.Invoke();
        }
    }
}
