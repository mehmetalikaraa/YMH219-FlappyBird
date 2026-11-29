# YMH219 - Flappy Bird (Windows Forms)

Nesne Tabanlı Programlama (YMH 219) dersi kapsamında C# ve Windows Forms kullanılarak geliştirilen, zamanlayıcı (`Timer`) tabanlı oyun döngüsü, klavye olay yönetimi, çarpışma algılama ve katmanlı OOP mimarisi içeren masaüstü Flappy Bird oyunudur.

## Kullanılan Teknoloji ve Paketler

- **Dil:** C#
- **Platform:** .NET 8.0 (`net8.0-windows`) — Windows Forms
- **IDE:** Visual Studio 2022
- **Harici NuGet Paketi:** Yok (yalnızca standart .NET ve `System.Drawing` / `System.Windows.Forms` kütüphaneleri kullanılmıştır)

## Kurulum ve Çalıştırma Adımları

1. Depoyu klonlayın veya ZIP dosyasını açın:
   ```bash
   git clone https://github.com/<kullanici-adiniz>/YMH219-FlappyBird.git
   ```
2. `YMH219-FlappyBird.sln` dosyasını **Visual Studio 2022** ile açın.
3. *(İsteğe bağlı)* Farklı bir .NET sürümü (ör. `.NET 6.0`) kullanıyorsanız `YMH219-FlappyBird.csproj` dosyasındaki `<TargetFramework>` değerini kendi sürümünüze göre güncelleyin.
4. **F5** (Start Debugging) veya **Ctrl + F5** ile uygulamayı başlatın.

## Uygulamanın Temel Özellikleri

- **OOP Sınıf Mimarisi:**
  - `Bird`: Konum, yer çekimi, zıplama kuvveti, dikey hız ve çarpışma sınırları (`Bounds`).
  - `PipePair`: Üst ve alt boru çiftleri, rastgele boşluk üretimi, sola hareket ve ekran dışına çıkınca yeniden konumlandırma.
  - `GameEngine`: Oyun durumu (`Ready`, `Playing`, `Paused`, `GameOver`), skor, seviye, hız ölçeklemesi ve çarpışma kontrolü.
  - `HighScoreService`: En yüksek skoru yerel `highscore.txt` dosyasında güvenli (`try-catch`) biçimde saklama.
  - `SoundService`: Arayüzü kilitlemeden zıplama, skor ve Game Over ses efektleri üretme.
  - `GameCanvas`: Titreşimsiz (`DoubleBuffered`) 2D GDI+ çizim paneli.
- **Kontroller:** `Space`, `Yukarı Ok`, `W` veya `Sol Fare Tıkı` ile zıplama; `P` ile duraklatma; `R` veya **Yeni Oyun** butonu ile yeniden başlatma.
- **İsteğe Bağlı Geliştirmeler:**
  - En yüksek skoru dosyada kalıcı olarak saklama.
  - Her 5 puanda bir seviye ve engel hızının kademeli artması.
  - 3 farklı zorluk seviyesi (`Kolay`, `Orta`, `Zor`) ve açılıp kapatılabilen ses efektleri.

## Ekran Görüntüleri

> **Teslim öncesi not:** Oyunu Visual Studio'da çalıştırıp biri oyun içinden, biri de Game Over ekranından olmak üzere 2 ekran görüntüsü alın ve `docs/screenshots/` klasörüne `gameplay.png` ve `gameover.png` adlarıyla kaydedip commit atın.

![Oyun İçi Ekran Görüntüsü]![alt text](<Ekran görüntüsü 2026-11-29 034724-1.png>)
![Game Over Ekran Görüntüsü]![alt text](<Ekran görüntüsü 2026-11-29 034747-1.png>)

## Bilinen Sınırlamalar / Geliştirme Notları

- Uygulama Windows Forms tabanlı olduğu için yalnızca Windows işletim sisteminde çalışır.
- Ses efektleri harici `.wav` dosyası gerektirmemesi için `Console.Beep` üzerinden asenkron üretilir; sistem sesi kapalıysa sessiz devam eder.
- İleride özel görsel sprite'lar ve liderlik tablosu eklenerek geliştirilebilir.

## Öğrenci Bilgileri

- **Ad Soyad: Mehmet Ali Kara
- **Öğrenci Numarası: 260541126
