# Chatbot — Lumen

Nesne Tabanlı Programlama dersi için hazırlanmış, kullanıcıyla konuşma geçmişini koruyarak sohbet eden modern bir C# Windows Forms uygulamasıdır.

## Kullanılan teknoloji

- C# / .NET 8 Windows Forms
- `HttpClient`, `async/await` ve `System.Text.Json`
- Web backend sağlayıcısı: Gemini API (Render üzerinde)
- Masaüstü uygulaması ve web sitesi: Render üzerindeki Gemini backend'i
- Harici NuGet paketi yoktur; uygulama .NET'in yerleşik kütüphanelerini kullanır.

## Kurulum ve çalıştırma

1. .NET 8 SDK ve Windows üzerinde Visual Studio 2022 kurulmalıdır.
2. İnternet bağlantısı bulunmalıdır; masaüstü uygulaması varsayılan olarak Render backend'ine bağlanır.
3. Proje Visual Studio ile açılıp `F5` ile çalıştırılmalıdır.

Uygulama varsayılan olarak `https://lumen-chatbot-api.onrender.com/api/chat` adresindeki Gemini backend'ine bağlanır. API anahtarı yalnızca Render ortamında saklanır ve kaynak koda yazılmaz. Farklı bir backend kullanmak için `LUMEN_API_ENDPOINT` ortam değişkeni tanımlanabilir.

## Temel özellikler

- Kullanıcı mesajı gönderme ve model yanıtını gösterme
- Sistem talimatı dahil konuşma geçmişini bağlam olarak koruma
- Async HTTP/JSON iletişimi
- Bağlantı, timeout ve boş yanıt hatalarında çökmeden anlaşılır geri bildirim
- Yeni sohbet / geçmişi temizleme
- ChatGPT ve Claude çizgisinde, sıcak nötr paletli, sade ve karizmatik masaüstü arayüzü

## Ekran görüntüleri

![Lumen ana sohbet ekranı](screenshots/lumen-main.jpg)

![Lumen konuşma yanıtı](screenshots/lumen-response.jpg)

Bu görseller GitHub Pages üzerindeki güncel responsive arayüzden alınmıştır. [Canlı demoyu açın](https://sefakozan.github.io/YMH219-Chatbot/).

## Web demosu ve gerçek AI backend

GitHub Pages frontend'i, Render üzerinde çalışan Node.js backend'ine bağlanır. Backend, Gemini API anahtarını güvenli ortam değişkeninde tutar; anahtar kaynak koda veya GitHub'a yazılmaz.

Render kurulumu için kökteki `render.yaml` dosyasını kullanın:

1. [Render Blueprint oluşturma ekranını](https://dashboard.render.com/blueprint/new?repo=https://github.com/sefakozan/YMH219-Chatbot) açın.
2. `GEMINI_API_KEY` alanına Google AI Studio'dan oluşturduğunuz anahtarı yalnızca Render Dashboard'da girin.
3. Deploy tamamlandıktan sonra frontend, `https://lumen-chatbot-api.onrender.com` adresindeki backend'e gerçek istek gönderir.

Yerel backend'i çalıştırmak için:

```bash
node backend/server.js
```

Ardından `http://localhost:8787` adresini açın. `backend/.env.example` dosyasını `.env` olarak kopyalayıp Gemini anahtarını ekleyebilirsiniz.

## Bilinen sınırlamalar / geliştirme notları

- WinForms hedefi Windows'a özeldir; bu makinede .NET SDK bulunmadığı için derleme çalıştırılamadı.
- Render Free servisleri boşta kaldığında uykuya geçebilir; ilk istekten önce kısa bir soğuk başlangıç yaşanabilir.
- Gemini ücretsiz kullanım kotası hesap ve modele göre değişebilir.

## Öğrenci bilgileri

- Öğrenci Adı-Soyadı: **Muhammet Sefa Kozan**
- Öğrenci Numarası: **250541057**
