# Çoklu Dil Çeviri Uygulaması

Modern ve kullanıcı dostu bir C# WPF çeviri uygulaması. 30'dan fazla dil desteği ile metinlerinizi kolayca çevirebilirsiniz.

## Özellikler

- 🌐 30+ dil desteği
- 🎨 Modern ve kullanıcı dostu arayüz
- ⚡ Hızlı çeviri işlemi
- 🔄 Dilleri tek tıkla değiştirme
- ✅ Gerçek zamanlı input validasyonu
- 📝 Hata ve başarı mesajları
- 💾 API key gerektirmez (MyMemory Translation API kullanır)

## Desteklenen Diller

Türkçe, İngilizce, Almanca, Fransızca, İspanyolca, İtalyanca, Rusça, Japonca, Korece, Çince, Arapça, Portekizce ve daha fazlası...

## Gereksinimler

- .NET 8.0 SDK veya üzeri
- Windows İşletim Sistemi
- İnternet bağlantısı (çeviri API'si için)

## Kurulum

1. Projeyi klonlayın veya indirin
2. Terminal/Command Prompt'ta proje klasörüne gidin
3. Aşağıdaki komutu çalıştırın:

```bash
dotnet restore
dotnet build
dotnet run
```

## Kullanım

1. Uygulamayı başlatın
2. Kaynak dili seçin (sol ComboBox)
3. Hedef dili seçin (sağ ComboBox)
4. Çevrilecek metni sol textbox'a yazın
5. "Çevir" butonuna tıklayın
6. Çeviri sonucu sağ textbox'ta görünecektir

## Notlar

- Uygulama MyMemory Translation API kullanmaktadır (ücretsiz, API key gerektirmez)
- İnternet bağlantısı gereklidir
- Günlük çeviri limiti API tarafından belirlenir

## Teknik Detaylar

- Framework: .NET 8.0
- UI Teknolojisi: WPF (Windows Presentation Foundation)
- Çeviri API: MyMemory Translation API
- HTTP Client: System.Net.Http.HttpClient
- JSON Parsing: Newtonsoft.Json

## Lisans

Bu proje eğitim amaçlı geliştirilmiştir.

