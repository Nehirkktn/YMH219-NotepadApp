using System.Text.Json;

namespace NotepadApp
{
    // Notların listesini tutar, dosyaya kaydeder ve dosyadan yükler
    public class NotDeposu
    {
        private readonly string dosyaYolu;

        public List<Not> Notlar { get; private set; } = new List<Not>();

        public NotDeposu(string dosyaYolu)
        {
            this.dosyaYolu = dosyaYolu;
        }

        public void Ekle(Not not)
        {
            Notlar.Add(not);
        }

        public void Sil(Not not)
        {
            Notlar.Remove(not);
        }

        // List<Not> -> JSON metni -> dosya
        public void Kaydet()
        {
            JsonSerializerOptions ayarlar = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(Notlar, ayarlar);
            File.WriteAllText(dosyaYolu, json);
        }

        // Dosya -> JSON metni -> List<Not>
        // Dosya yoksa FileNotFoundException, bozuksa JsonException fırlatır; Form bunları yakalar
        public void Yukle()
        {
            if (!File.Exists(dosyaYolu))
            {
                throw new FileNotFoundException("Kayıt dosyası bulunamadı.", dosyaYolu);
            }

            string json = File.ReadAllText(dosyaYolu);
            List<Not> okunan = JsonSerializer.Deserialize<List<Not>>(json);

            Notlar = okunan ?? new List<Not>();
        }

        // Tek bir notu düz metin (.txt) olarak dışa aktarır
        public void TxtOlarakDisaAktar(Not not, string hedefYol)
        {
            using (StreamWriter yazici = new StreamWriter(hedefYol))
            {
                yazici.WriteLine("Başlık: " + not.Baslik);
                yazici.WriteLine("Oluşturma: " + not.OlusturmaTarihi.ToString("dd.MM.yyyy HH:mm"));
                yazici.WriteLine("Düzenleme: " + not.DuzenlemeTarihi.ToString("dd.MM.yyyy HH:mm"));
                yazici.WriteLine(new string('-', 40));
                yazici.WriteLine(not.Icerik);
            }
        }
    }
}
