using System;
using System.IO;

namespace YMH219_FlappyBird.Services
{
    /// <summary>
    /// En yüksek skoru yerel bir metin dosyasında güvenli şekilde okur ve saklar.
    /// </summary>
    public class HighScoreService
    {
        private readonly string _filePath;

        public HighScoreService(string? customFilePath = null)
        {
            _filePath = string.IsNullOrWhiteSpace(customFilePath)
                ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "highscore.txt")
                : customFilePath;
        }

        public int LoadHighScore()
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    return 0;
                }

                string content = File.ReadAllText(_filePath).Trim();
                return int.TryParse(content, out int value) && value >= 0 ? value : 0;
            }
            catch
            {
                // Dosya okuma hatası uygulamanın çalışmasını engellememelidir.
                return 0;
            }
        }

        public bool SaveHighScore(int score)
        {
            if (score < 0)
            {
                return false;
            }

            try
            {
                File.WriteAllText(_filePath, score.ToString());
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
