# 📝 Not Defteri — Notların Kaybolmasın

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET 8](https://img.shields.io/badge/.NET%208-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows%20Forms-0078D6?style=for-the-badge&logo=windows&logoColor=white)
![JSON](https://img.shields.io/badge/JSON-Serialization-000000?style=for-the-badge&logo=json&logoColor=white)

> Uygulamayı kapat, bilgisayarı kapat, ertesi gün aç: notların yerinde. 💾

Dışarıdan sade bir not defteri, ama işin asıl kısmı arka planda: notlar **JSON'a serileştirilip** dosyaya yazılıyor ve uygulama açılır açılmaz geri geliyor. YMH 219 Nesne Tabanlı Programlama dersi için **Claude (yapay zekâ) ile birlikte** geliştirdim.

![Ana ekran](screenshots/ana-ekran.png)

## ✨ Neler yapabiliyor?

- ➕ Başlık + içerikten oluşan not **ekle, düzenle, sil**
- 📋 Tüm notlar solda bir listede, son düzenlenme tarihiyle
- 🕒 Her notun **oluşturma** ve **düzenleme** tarihi ayrı ayrı tutuluyor
- 💾 `Ctrl+S` ile kaydet, kapatırken **otomatik kayıt**
- 📂 Açılışta **otomatik yükleme**, `Ctrl+O` ile elle yeniden yükleme
- 📤 Seçili notu `Ctrl+E` ile **.txt olarak dışa aktar**
- 🛡️ Dosya yoksa, bozuksa ya da yazılamıyorsa uygulama çökmüyor, ne olduğunu söylüyor
- 💬 Alttaki durum çubuğu her işlemden sonra geri bildirim veriyor

![Dışa aktarma](screenshots/disa-aktar.png)

## 🧠 Nasıl çalışıyor?

```mermaid
flowchart LR
    A[🚀 Uygulama açılır] --> B{notlar.json var mı?}
    B -- Evet --> C["JSON → Not listesi"]
    B -- Hayır --> D[Boş liste ile başla]
    C --> E[📋 Notlar listelenir]
    D --> E
    E --> F[✍️ Ekle / Düzenle / Sil]
    F --> G[💾 Kaydet veya kapat]
    G --> H["Not listesi → JSON → dosya"]
```

## 🏗️ Sınıf yapısı

```mermaid
classDiagram
    class Not {
        +string Baslik
        +string Icerik
        +DateTime OlusturmaTarihi
        +DateTime DuzenlemeTarihi
        +Guncelle(baslik, icerik)
    }
    class NotDeposu {
        +List~Not~ Notlar
        +Ekle(not)
        +Sil(not)
        +Kaydet()
        +Yukle()
        +TxtOlarakDisaAktar(not, yol)
    }
    NotDeposu "1" o-- "*" Not
    Form1 --> NotDeposu
```

Arayüz (`Form1`) veri işlerinden ayrı: form sadece butonları ve listeyi yönetiyor, dosyaya yazma ve okuma tamamen `NotDeposu`'nun işi.

## 🚀 Çalıştır

```bash
git clone https://github.com/Nehirkktn/YMH219-NotepadApp.git
```

1. `NotepadApp/NotepadApp.csproj` dosyasını **Visual Studio 2022** ile aç
2. `F5` ile çalıştır

Ekstra NuGet paketi yok, `System.Text.Json` .NET'in içinde geliyor.

## ⌨️ Kısayollar

| Kısayol | İşlev |
|:---:|---|
| `Ctrl` + `S` | Kaydet |
| `Ctrl` + `O` | Yükle |
| `Ctrl` + `E` | .txt olarak dışa aktar |

## ⚠️ Bilinen sınırlamalar

- `notlar.json` programın çalıştığı klasörde (`bin/...`) duruyor; exe başka yere taşınırsa notlar onunla gitmiyor
- Arama/filtreleme, kategori ve zengin metin biçimlendirme henüz yok, sıradaki geliştirmelerim bunlar
- Windows Forms kullandığı için sadece Windows'ta çalışıyor

## 🤖 Geliştirme notu

Bu projeyi geliştirirken **Claude (yapay zekâ)** ile birlikte çalıştım; commit'lerde ortak yazar olarak görünmesinin sebebi bu.

## 👩‍💻 Geliştirici

**Nehir Kökten** · 250541039 · [@Nehirkktn](https://github.com/Nehirkktn)
Fırat Üniversitesi Teknoloji Fakültesi — Yazılım Mühendisliği
