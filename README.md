# YMH219-Translator

Windows Forms ile geliştirilmiş, çok dilli bir çeviri uygulaması. Kullanıcı kaynak ve hedef dili seçer, bir metin girer ve "Çevir" butonuna basar. Uygulama metni MyMemory çeviri servisine gönderir ve çeviriyi ekranda gösterir. Bu proje, Nesne Tabanlı Programlama (YMH219) dersi kapsamında geliştirildi.

## Kullanılan Teknolojiler

- **Platform:** .NET (C#), Windows Forms
- **Geliştirme ortamı:** Visual Studio
- **HTTP istekleri:** `System.Net.Http.HttpClient`
- **JSON çözümleme:** `System.Text.Json` (ek NuGet paketi gerektirmez)
- **Çeviri servisi:** [MyMemory API](https://mymemory.translated.net/)

## API Seçimi ve Gerekçesi

Çeviri için MyMemory API kullanıldı. Bu servis:

- **Anahtar (API key) gerektirmiyor**, bu yüzden kaynak kodda gizli bilgi tutulmasına gerek kalmıyor.
- **Ücretsiz**.
- Basit bir GET isteğiyle çalışır.

### Kullanım Limitleri

Resmi kullanım limitleri ([MyMemory API usage limits](https://mymemory.translated.net/doc/usagelimits.php)) şöyle:

- Anonim kullanımda günde **5000 karakter**.
- `de` parametresiyle geçerli bir e-posta gönderilirse günde **50.000 karakter**.
- `q` parametresi en fazla **500 byte** olabilir.

Kota dolduğunda servis normal bir yanıtla bunu bildirir. Uygulama bu durumu yakalayıp kullanıcıya "Günlük çeviri limitine ulaşıldı" mesajını gösterir.

## Özellikler

- Kaynak ve hedef dil seçimi (`tr`, `en`, `de`, `fr`)
- Metin girişi ve çeviri sonucunun salt okunur kutuda gösterimi
- Asenkron çeviri isteği: istek sürerken arayüz donmaz
- Çeviri sırasında "Çevir" butonu geçici olarak devre dışı kalır
- Boş metin girildiğinde uyarı mesajı
- Ağ hatası, servis hatası ve kota aşımında anlaşılır hata mesajları; uygulama kapanmaz
- Pencere boyutuna göre uyum sağlayan arayüz (Anchor ayarları)

## Proje Yapısı

```
YMH219-Translator/
├── Models/
│   └── MyMemoryYanit.cs     # API yanıtının C# karşılığı (JSON modeli)
├── Services/
│   └── CeviriServisi.cs     # HttpClient ile API isteği ve yanıt çözümleme
├── Form1.cs                 # Arayüz ve olay yönetimi
├── Form1.Designer.cs        # Kontrollerin Designer tarafından oluşturulan kodu
├── screenshots/             # README görselleri
└── README.md
```

## Kurulum ve Çalıştırma

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/esmanuryilmaz3012/YMH219-Translator.git
   ```
2. `YMH219-Translator.sln` dosyasını **Visual Studio** ile açın. Windows Forms (.NET) iş yükü kurulu olmalıdır.
3. Çözümü derleyin (`Ctrl+Shift+B`).
4. Projeyi çalıştırın (`F5`).
5. Uygulamanın çalışması için **internet bağlantısı gereklidir**.

## Ekran Görüntüleri

### Başarılı çeviri (İngilizce hedef dil)
![İngilizce çeviri](screenshots/ceviri-en.png)

### Başarılı çeviri (Fransızca hedef dil)
![Fransızca çeviri](screenshots/ceviri-fr.png)

### İnternet bağlantısı yokken hata mesajı
![İnternet hatası](screenshots/internet-hatasi.png)

## Bilinen Sınırlamalar

- Uygulama internet bağlantısı olmadan çalışmaz. Bağlantı yoksa kullanıcıya hata mesajı gösterilir.
- Anonim kullanımda günlük 5000 karakter sınırı vardır. Bu sınıra ulaşıldığında çeviri yapılamaz.
- `q` parametresinin 500 byte sınırı kodda kontrol edilmiyor. Çok uzun metinler servis tarafından reddedilebilir.
- Çeviri kalitesi MyMemory servisinin verisine bağlıdır. Bazı cümleler birebir doğru çevrilmeyebilir.
- Çeviri geçmişi tutulmuyor, dosyaya kaydetme ve sesli okutma özellikleri eklenmedi.

-----------------------
- **Öğrenci:** Esmanur Yılmaz - 250541033
