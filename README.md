# Chatbot — Lumen

Nesne Tabanlı Programlama dersi için hazırlanmış, kullanıcıyla konuşma geçmişini koruyarak sohbet eden modern bir C# Windows Forms uygulamasıdır.

## Kullanılan teknoloji

- C# / .NET 8 Windows Forms
- `HttpClient`, `async/await` ve `System.Text.Json`
- Yerel LLM sağlayıcısı: [Ollama](https://ollama.com/) (`llama3.2`)
- Harici NuGet paketi yoktur; uygulama .NET'in yerleşik kütüphanelerini kullanır.

## Kurulum ve çalıştırma

1. .NET 8 SDK ve Windows üzerinde Visual Studio 2022 kurulmalıdır.
2. Ollama kurulup model indirilmelidir: `ollama pull llama3.2`
3. Ollama çalıştırılmalıdır: `ollama serve`
4. Proje Visual Studio ile açılıp `F5` ile çalıştırılmalıdır.

Uygulama varsayılan olarak `http://localhost:11434/api/chat` adresine istek gönderir. Endpoint ve model, `Services/ChatServisi.cs` içindeki constructor üzerinden değiştirilebilir. API anahtarı gerektiren bir bulut sağlayıcısına geçilecekse anahtar kaynak koda yazılmamalı; ortam değişkeni veya yerel, git dışı bir ayar dosyası kullanılmalıdır.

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

## Web demosu

`preview/` klasörü, Ollama kurulumu gerektirmeyen ve tarayıcıda doğrudan açılabilen sunum demosudur. Yerel olarak çalıştırmak için:

```bash
python3 -m http.server 4174 --directory preview
```

Ardından `http://localhost:4174` adresini açın. Demo; öneri butonlarını, yeni sohbet akışını ve örnek Lumen yanıtlarını tarayıcı içinde gösterir.

## Bilinen sınırlamalar / geliştirme notları

- WinForms hedefi Windows'a özeldir; bu makinede .NET SDK bulunmadığı için derleme çalıştırılamadı.
- Yerel Ollama servisi ve `llama3.2` modeli kurulu değilse bağlantı hata mesajı gösterilir.
- Sonraki adım olarak geçmişi JSON dosyasına kaydetme ve model seçimini arayüze taşıma eklenebilir.

## Öğrenci bilgileri

- Öğrenci Adı-Soyadı: **Muhammet Sefa Kozan**
- Öğrenci Numarası: **250541057**
