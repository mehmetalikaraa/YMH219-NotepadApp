# Not Defteri

Başlık ve içerikten oluşan notları eklemek, düzenlemek, aramak ve bilgisayarda saklamak için hazırlanmış bir Windows Forms uygulaması.

## Teknolojiler

C#, .NET 10, Windows Forms, `System.IO` ve `System.Text.Json`. Harici NuGet paketi gerekmez.

## Kurulum ve çalıştırma

Windows'a .NET 10 SDK kur. Depo klasöründe aşağıdaki komutu çalıştır veya `NotepadApp.csproj` dosyasını .NET 10 destekli Visual Studio'da aç ve F5'e bas.

```powershell
dotnet run --project NotepadApp.csproj
```

## Temel özellikler

- **Yeni Not** ile başlık ve içerik yaz. **Kaydet** ile notu listeye ve JSON dosyasına ekle. Kısayollar `Ctrl+N` ve `Ctrl+S`.
- Düzenlemek için listeden bir not seç. Kaydettiğinde oluşturma tarihi korunur ve düzenleme tarihi güncellenir. **Sil** işlemi onay aldıktan sonra dosyaya yazılır.
- **Notlarda ara** alanı başlığı ve içeriği büyük-küçük harf ayrımı yapmadan filtreler.
- **TXT Dışa Aktar** düzenleyicideki başlığı ve içeriği seçtiğin konuma UTF-8 düz metin olarak yazar.
- Uygulama açılışta kayıtları otomatik yükler. **Dosyadan Yükle** ile kayıt dosyasını yeniden okuyabilirsin.

## Ekran görüntüleri

![Kayıtlı notlar ve düzenleme alanı](docs/01.png)

![Not içeriğine göre filtreleme](docs/02.png)

## Sınırlamalar ve geliştirme notları

Notlar `%LOCALAPPDATA%\YMH219-NotepadApp\notlar.json` dosyasında bulunur. `Not` sınıfı içerik, kimlik ve tarihleri tutar. `NotDosyasi` koleksiyonu JSON olarak okur ve yazar. Kaydetme sırasında önce aynı klasöre geçici dosya yazılır, ardından kayıt dosyası değiştirilir.

Kayıt dosyası yoksa uygulama boş başlar. Dosya okunamazsa kaydetme duraklatılır ve mevcut dosya korunur. Dosyayı düzeltip ya da yedeğe taşıyıp **Dosyadan Yükle** seçeneğini kullanarak devam edebilirsin.

Aynı not dosyasına bir uygulama penceresi erişebilir. Notlar ve TXT çıktısı düz metindir. Kategoriler ve bulut eşitleme desteklenmez.

## Öğrenci

Mehmet Ali Kara · 260541126
