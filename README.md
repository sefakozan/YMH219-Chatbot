# Lumen — YMH219 Chatbot

Lumen, YMH219 Nesne Tabanlı Programlama dersi için hazırlanmış modern bir sohbet asistanıdır. Kullanıcı; C#, nesne yönelimli programlama, ders konuları ve proje fikirleri hakkında soru sorabilir, önceki mesajlarıyla konuşmaya devam edebilir.

## Kullanım

Lumen’i kullanmak için API anahtarı, model kurulumu veya ek bir ayar gerekmez.

- [Web sitesini açın](https://sefakozan.github.io/YMH219-Chatbot/).
- Mesajınızı yazıp gönderin veya başlangıçtaki önerilerden birini seçin.
- Yeni bir konuşma başlatmak için **Yeni sohbet** düğmesini kullanın.
- Masaüstü sürümünde `YMH219-Chatbot.sln` dosyasını Visual Studio 2022 ile açıp **F5** tuşuna basın; sohbet ekranı doğrudan kullanıma hazırdır.

## Teknik yapı

Proje iki istemci ve ortak bir yapay zekâ servisinden oluşur:

- **Windows masaüstü istemcisi:** .NET 8 Windows Forms ile geliştirildi. Kullanıcı arayüzü, mesaj geçmişi ve sohbet etkileşimi C# tarafında yönetilir.
- **Web istemcisi:** HTML, CSS ve vanilla JavaScript kullanır. Harici bir frontend framework’üne ihtiyaç duymaz; responsive ve sade bir sohbet arayüzü sunar.
- **AI servis katmanı:** Node.js üzerinde çalışan HTTP/JSON tabanlı servis, istemcilerden gelen konuşma geçmişini işler ve Gemini modeline iletir.
- **Ortak mesaj modeli:** Kullanıcı ve asistan mesajları `role` ve `content` alanlarıyla taşınır. Sistem talimatı, konuşma bağlamıyla birlikte modele gönderilir.

## Teknik özellikler

- `async/await` tabanlı asenkron iletişim
- C# tarafında `HttpClient` ve `System.Text.Json`
- Web tarafında doğal `fetch` API’si ve responsive CSS Grid düzeni
- Konuşma geçmişinin her istekte bağlam olarak korunması
- Markdown başlıkları, listeleri, vurguları ve kod bloklarını biçimlendirme
- Mesaj gönderme sırasında yazıyor durumu ve buton kilitleme
- Boş mesaj, bağlantı hatası, timeout ve boş model yanıtı kontrolleri
- Yeni sohbet başlatma ve konuşma geçmişini temizleme
- Uzun yanıtlar için taşmayan, kendi içinde kaydırılabilen sohbet alanı
- API anahtarının istemci arayüzüne ve kaynak koda yazılmaması

## Veri akışı

1. Kullanıcı masaüstü veya web arayüzünden mesaj gönderir.
2. İstemci, mevcut konuşma geçmişini JSON gövdesiyle servis katmanına iletir.
3. Servis katmanı sistem talimatını ve mesaj geçmişini model isteğine dönüştürür.
4. Model yanıtı istemciye iletilir ve konuşma geçmişine eklenir.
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
