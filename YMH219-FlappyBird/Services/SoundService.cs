using System;
using System.Threading.Tasks;

namespace YMH219_FlappyBird.Services
{
    /// <summary>
    /// Arayüzü bloklamadan hafif ses efektleri üretir.
    /// </summary>
    public class SoundService
    {
        public bool IsEnabled { get; set; } = true;

        public void PlayJump()
        {
            PlayBeepAsync(660, 40);
        }

        public void PlayScore()
        {
            PlayBeepAsync(980, 65);
        }

        public void PlayGameOver()
        {
            PlayBeepAsync(240, 180);
        }

        private void PlayBeepAsync(int frequency, int durationMs)
        {
            if (!IsEnabled)
            {
                return;
            }

            Task.Run(() =>
            {
                try
                {
                    Console.Beep(frequency, durationMs);
                }
                catch
                {
                    // Ses aygıtı yoksa veya platform desteklemiyorsa sessizce devam et.
                }
            });
        }
    }
}
