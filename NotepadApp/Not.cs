namespace NotepadApp
{
    public class Not
    {
        public string Baslik { get; set; }
        public string Icerik { get; set; }
        public DateTime OlusturmaTarihi { get; set; }
        public DateTime DuzenlemeTarihi { get; set; }

        // JSON'dan geri yüklerken serializer parametresiz constructor ister
        public Not()
        {
        }

        public Not(string baslik, string icerik)
        {
            Baslik = baslik;
            Icerik = icerik;
            OlusturmaTarihi = DateTime.Now;
            DuzenlemeTarihi = DateTime.Now;
        }

        public void Guncelle(string baslik, string icerik)
        {
            Baslik = baslik;
            Icerik = icerik;
            DuzenlemeTarihi = DateTime.Now;
        }

        // ListBox bu metodu kullanarak notu listede gösterir
        public override string ToString()
        {
            return Baslik + "  (" + DuzenlemeTarihi.ToString("dd.MM.yyyy HH:mm") + ")";
        }
    }
}
