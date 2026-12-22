# Lumen — YMH219 Chatbot

Lumen, YMH219 Nesne Tabanlı Programlama dersi için hazırlanmış modern bir sohbet asistanıdır. Kullanıcı; C#, nesne yönelimli programlama, ders konuları ve proje fikirleri hakkında soru sorabilir, önceki mesajlarıyla konuşmaya devam edebilir.

## Kullanım

Web ve masaüstü sürümlerinde Gemini ile sohbet etmek için internet bağlantısı gerekir. Kendi API anahtarınızı girmeniz veya model kurmanız gerekmez.

- [Web sitesini açın](https://sefakozan.github.io/YMH219-Chatbot/).
- Mesajınızı yazıp gönderin veya başlangıçtaki önerilerden birini seçin.
- Yeni bir konuşma başlatmak için **Yeni sohbet** düğmesini kullanın.
- Masaüstü sürümünde `YMH219-Chatbot.sln` dosyasını Visual Studio 2022 ile açıp **F5** tuşuna basın; sohbet ekranı doğrudan kullanıma hazırdır.

## Teknik yapı

Proje iki istemci ve ortak bir yapay zekâ servisinden oluşur:

- **Windows masaüstü istemcisi:** .NET 8 Windows Forms ile geliştirildi. Kullanıcı arayüzü, mesaj geçmişi ve sohbet etkileşimi C# tarafında yönetilir.
- **Web istemcisi:** HTML, CSS ve vanilla JavaScript kullanır. GitHub Pages sürümü ortak servise bağlanır. Web arayüzü `localhost` veya `127.0.0.1` üzerinden açıldığında hazır örnek yanıtlar gösterir.
- **AI servis katmanı:** Render üzerinde çalışan Node.js servisi, Gemini API’ye `generateContent` istekleri gönderir. Servis, API anahtarını `GEMINI_API_KEY` ortam değişkeninden okur. Model seçimi `GEMINI_MODEL` ile yapılır.
- **Ortak mesaj modeli:** Kullanıcı ve asistan mesajları `role` ve `content` alanlarıyla taşınır. Sistem talimatı, konuşma bağlamıyla birlikte modele gönderilir.

## Teknik özellikler

- `async/await` tabanlı asenkron iletişim
- C# tarafında `HttpClient` ve `System.Text.Json`
- Web tarafında doğal `fetch` API’si ve responsive CSS Grid düzeni
- Son 20 kullanıcı ve asistan mesajının konuşma bağlamı olarak kullanılması
- Web arayüzünde Markdown başlıkları, listeleri, vurguları ve kod bloklarını biçimlendirme
- Yanıt beklerken “yazıyor” göstergesi
- Boş mesaj, bağlantı hatası ve boş model yanıtı kontrolleri ile masaüstünde 90 saniyelik zaman aşımı
- Yeni sohbet başlatma ve konuşma geçmişini temizleme
- Uzun yanıtlar için taşmayan, kendi içinde kaydırılabilen sohbet alanı
- API anahtarının istemci arayüzüne ve kaynak koda yazılmaması

## Veri akışı

1. Kullanıcı masaüstü veya web arayüzünden mesaj gönderir.
2. İstemci, konuşma geçmişini JSON gövdesindeki `messages` dizisinde `POST /api/chat` isteğiyle gönderir.
3. Node.js servisi son 20 kullanıcı ve asistan mesajını seçer, asistan rolünü `model` olarak eşler ve mesajları kendi sistem talimatıyla birlikte Gemini API’ye gönderir.
4. Servis yanıtı JSON içindeki `message` alanında döndürür. İstemci yanıtı konuşma geçmişine ekler.
5. Web istemcisi yanıtı güvenli biçimde Markdown olarak, masaüstü istemcisi ise okunabilir sohbet balonu olarak gösterir.

## Öne çıkan özellikler

- Türkçe, öğretici ve bağlama uygun sohbet yanıtları
- Konuşma geçmişini koruyan sohbet deneyimi
- C# ve nesne yönelimli programlama konularına odaklı yardım
- Markdown biçimli başlık, liste ve kod yanıtları
- Yeni sohbet başlatma ve geçmişi temizleme
- Web ve Windows masaüstü arayüzü
- Sade, modern ve karizmatik Lumen tasarımı

## Ekran görüntüleri

![Lumen ana sohbet ekranı](screenshots/lumen-main.jpg)

![Lumen konuşma yanıtı](screenshots/lumen-response.jpg)

Canlı web sürümünü [buradan açabilirsiniz](https://sefakozan.github.io/YMH219-Chatbot/).

## Öğrenci bilgileri

- Öğrenci Adı-Soyadı: **Muhammet Sefa Kozan**
- Öğrenci Numarası: **250541057**
