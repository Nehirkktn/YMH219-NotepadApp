# YMH219-NotepadApp — Not Defteri Uygulaması

Notları bilgisayarda kalıcı olarak saklayan bir Windows Forms not defteri uygulaması. Notlar JSON biçiminde bir dosyaya serileştirilerek kaydedilir ve uygulama açıldığında otomatik olarak geri yüklenir.

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi olarak hazırlanmıştır.

## Kullanılan Teknolojiler

- C# / .NET 8 (`net8.0-windows`)
- Windows Forms
- `System.Text.Json` (serileştirme)
- `System.IO` (`File`, `StreamWriter`)
- Harici NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

1. Depoyu klonlayın:
   ```
   git clone https://github.com/Nehirkktn/YMH219-NotepadApp.git
   ```
2. `NotepadApp/NotepadApp.csproj` dosyasını Visual Studio 2022 ile açın.
3. `F5` ile derleyip çalıştırın.

Komut satırından: `cd NotepadApp` → `dotnet run`

## Temel Özellikler

- Başlık ve içerikten oluşan not **ekleme, listeleme, düzenleme ve silme**
- Her not için **oluşturma ve düzenleme tarihi**
- Notların `notlar.json` dosyasına **kaydedilmesi** (Dosya → Kaydet / `Ctrl+S`) ve uygulama kapanırken otomatik kaydedilmesi
- Uygulama açıldığında notların **otomatik geri yüklenmesi** (Dosya → Yükle / `Ctrl+O`)
- Seçili notu **.txt olarak dışa aktarma** (Dosya → TXT Olarak Dışa Aktar / `Ctrl+E`)
- **Hata yönetimi:** kayıt dosyası bulunamadığında, dosya bozuk olduğunda veya dosya yazılamadığında kullanıcıya mesaj gösterilir, uygulama kapanmaz
- Alt durum çubuğunda yapılan işlem hakkında geri bildirim

## Sınıf Yapısı

| Sınıf | Görevi |
|---|---|
| `Not` | Tek bir notun verisi: `Baslik`, `Icerik`, `OlusturmaTarihi`, `DuzenlemeTarihi` |
| `NotDeposu` | `List<Not>` koleksiyonunu yönetir; JSON kaydet/yükle ve .txt dışa aktarma |
| `Form1` | Arayüz ve olaylar (butonlar, menü, liste) |

## Ekran Görüntüleri

![Ana ekran](screenshots/ana-ekran.png)

![Not düzenleme ve dışa aktarma](screenshots/disa-aktar.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- `notlar.json` dosyası programın çalıştığı klasörde (`bin/...`) tutulur; program başka klasöre taşınırsa notlar o klasöre taşınmaz.
- Arama/filtreleme, kategori ve zengin metin biçimlendirme henüz yoktur.
- Uygulama Windows Forms kullandığı için yalnızca Windows'ta çalışır.

## Öğrenci

- **Ad Soyad:** Nehir Kökten
- **Öğrenci No:** 250541039
