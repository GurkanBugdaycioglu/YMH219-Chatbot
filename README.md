## Proje Hakkında
Bu proje, Nesne Tabanlı Programlama (YMH 219) dersi kapsamında C# ve Windows Forms kullanılarak geliştirilmiş, LLM destekli bir masaüstü sohbet botu uygulamasıdır. Mesaj modelleri, konuşma geçmişi, servis iletişimi ve hata kontrolleri arayüz katmanından bağımsız nesne tabanlı sınıflar ile yönetilmektedir.

## Kullanılan Teknolojiler
* **Programlama Dili:** C#
* **Platform:** .NET 10.0 (Windows Forms)
* **LLM Servisi:** Ollama (Yerel API — `llama3.2:1b`)
* **HTTP ve JSON:** `System.Net.Http.HttpClient`, `System.Text.Json`
* **Geliştirme Ortamı:** Visual Studio

## Kurulum ve Çalıştırma Adımları
1. Bilgisayarınızda Ollama kurulu olduğundan ve servisin çalıştığından emin olun, ardından kullanılacak modeli indirin:
   ```bash
   ollama pull llama3.2:1b
    ```
2. Depoyu bilgisayarınıza klonlayın:
     ```bash
    git clone https://github.com/GurkanBugdaycioglu/YMH219-Chatbot.git
     ```
3. Proje klasöründeki YMH219-Chatbot.slnx dosyasını Visual Studio ile açın.
4. Üst menüden Start butonuna tıklayarak veya F5 tuşuna basarak uygulamayı derleyip çalıştırın.
5. Mesajınızı yazıp göndermek için Gönder butonunu veya Enter tuşunu kullanın.

## Ekran Görüntüleri
| Sohbet | Servis Hatası |
| :---: | :---: |
| ![Sohbet](Screenshots/1.PNG) | ![Servis Hatası](Screenshots/2.PNG) |

## Geliştirici Bilgileri
- **Adı Soyadı:** Gürkan Buğdaycıoğlu
- **Öğrenci Numarası:** 200541048