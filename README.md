# Gece Postası

Kâğıt uçağı yer çekimine karşı havada tutup hareket eden kulelerin arasından geçirdiğiniz özgün bir Windows Forms oyunu.

## Teknolojiler

C#, .NET 10, WinForms ve GDI+.

## Kurulum ve çalıştırma

Windows'a .NET 10 SDK kur. Depo klasöründe aşağıdaki komutu çalıştır veya `FlappyBird.csproj` dosyasını .NET 10 destekli Visual Studio'da açıp F5'e bas.

```powershell
dotnet run --project FlappyBird.csproj
```

## Temel özellikler ve kullanım

Boşluk ile başla ve yüksel. Çarpışmadan sonra Enter ile yeni oyun aç. Geçilen her kule bir puan kazandırır ve oyun hızını artırır.

`Flight` hareketi, çarpışmayı ve skoru yönetir. `Gate` geçit geometrisini tutar. `MainForm` tuş olaylarını, zamanlayıcıyı ve çizimi yönetir.

## Ekran görüntüleri

![Başlangıç ekranı](docs/01.png)

![Oyun penceresinde uçuş](docs/ucus.jpg)

![Çarpışma sonrası oyun sonu](docs/02.png)

## Sınırlamalar ve geliştirme notları

Skor yeni oyunda sıfırlanır.

## Öğrenci

Mehmet Ali Kara · 260541126
