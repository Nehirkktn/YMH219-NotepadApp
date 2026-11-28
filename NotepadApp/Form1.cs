using System.Text.Json;

namespace NotepadApp
{
    public partial class Form1 : Form
    {
        // notlar.json, programın .exe dosyasının yanında tutulur
        private readonly NotDeposu depo =
            new NotDeposu(Path.Combine(AppContext.BaseDirectory, "notlar.json"));

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            NotlariYukle(ilkAcilis: true);
        }

        // ---------- Yardımcı metotlar ----------

        private Not SeciliNot()
        {
            return lstNotlar.SelectedItem as Not;
        }

        private void ListeyiYenile()
        {
            lstNotlar.Items.Clear();
            foreach (Not not in depo.Notlar)
            {
                lstNotlar.Items.Add(not);
            }
        }

        private void AlanlariTemizle()
        {
            lstNotlar.ClearSelected();
            txtBaslik.Clear();
            txtIcerik.Clear();
            lblTarih.Text = "Oluşturma: -   |   Düzenleme: -";
            txtBaslik.Focus();
        }

        private void DurumYaz(string mesaj)
        {
            lblDurum.Text = DateTime.Now.ToString("HH:mm:ss") + "  " + mesaj;
        }

        private bool BaslikGecerliMi()
        {
            if (string.IsNullOrWhiteSpace(txtBaslik.Text))
            {
                MessageBox.Show("Başlık boş olamaz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBaslik.Focus();
                return false;
            }
            return true;
        }

        private bool NotlariKaydet()
        {
            try
            {
                depo.Kaydet();
                DurumYaz(depo.Notlar.Count + " not kaydedildi.");
                return true;
            }
            catch (Exception ex) // IOException, UnauthorizedAccessException vb.
            {
                MessageBox.Show("Notlar kaydedilemedi:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void NotlariYukle(bool ilkAcilis)
        {
            try
            {
                depo.Yukle();
                DurumYaz(depo.Notlar.Count + " not yüklendi.");
            }
            catch (FileNotFoundException)
            {
                // İlk açılışta dosyanın olmaması normaldir
                if (ilkAcilis)
                {
                    DurumYaz("Kayıtlı not bulunamadı, yeni liste oluşturuldu.");
                }
                else
                {
                    MessageBox.Show("Kayıt dosyası bulunamadı.", "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (JsonException)
            {
                MessageBox.Show("Kayıt dosyası bozuk, okunamadı.\nBoş liste ile devam ediliyor.",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DurumYaz("Bozuk kayıt dosyası.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Notlar yüklenemedi:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            ListeyiYenile();
            AlanlariTemizle();
        }

        // ---------- Liste ----------

        private void lstNotlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            Not not = SeciliNot();
            if (not == null)
            {
                return;
            }

            txtBaslik.Text = not.Baslik;
            txtIcerik.Text = not.Icerik;
            lblTarih.Text = "Oluşturma: " + not.OlusturmaTarihi.ToString("dd.MM.yyyy HH:mm")
                          + "   |   Düzenleme: " + not.DuzenlemeTarihi.ToString("dd.MM.yyyy HH:mm");
        }

        // ---------- Butonlar ----------

        private void btnYeni_Click(object sender, EventArgs e)
        {
            AlanlariTemizle();
            DurumYaz("Yeni not için alanlar temizlendi.");
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!BaslikGecerliMi())
            {
                return;
            }

            Not yeniNot = new Not(txtBaslik.Text.Trim(), txtIcerik.Text);
            depo.Ekle(yeniNot);
            ListeyiYenile();
            lstNotlar.SelectedItem = yeniNot;
            DurumYaz("\"" + yeniNot.Baslik + "\" eklendi.");
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            Not not = SeciliNot();
            if (not == null)
            {
                MessageBox.Show("Güncellemek için listeden bir not seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!BaslikGecerliMi())
            {
                return;
            }

            not.Guncelle(txtBaslik.Text.Trim(), txtIcerik.Text);
            ListeyiYenile();
            lstNotlar.SelectedItem = not;
            DurumYaz("\"" + not.Baslik + "\" güncellendi.");
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            Not not = SeciliNot();
            if (not == null)
            {
                MessageBox.Show("Silmek için listeden bir not seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult cevap = MessageBox.Show("\"" + not.Baslik + "\" silinsin mi?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
            {
                return;
            }

            depo.Sil(not);
            ListeyiYenile();
            AlanlariTemizle();
            DurumYaz("\"" + not.Baslik + "\" silindi.");
        }

        private void btnDisaAktar_Click(object sender, EventArgs e)
        {
            Not not = SeciliNot();
            if (not == null)
            {
                MessageBox.Show("Dışa aktarmak için listeden bir not seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Başlıkta dosya adında kullanılamayan karakterler varsa '_' yap
            string dosyaAdi = not.Baslik;
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                dosyaAdi = dosyaAdi.Replace(c, '_');
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Metin Dosyası (*.txt)|*.txt";
                dialog.FileName = dosyaAdi + ".txt";

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    depo.TxtOlarakDisaAktar(not, dialog.FileName);
                    DurumYaz("Dışa aktarıldı: " + dialog.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya yazılamadı:\n" + ex.Message, "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ---------- Menü ----------

        private void menuKaydet_Click(object sender, EventArgs e)
        {
            NotlariKaydet();
        }

        private void menuYukle_Click(object sender, EventArgs e)
        {
            NotlariYukle(ilkAcilis: false);
        }

        private void menuDisaAktar_Click(object sender, EventArgs e)
        {
            btnDisaAktar_Click(sender, e);
        }

        private void menuCikis_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Uygulama kapanırken notlar otomatik kaydedilir
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!NotlariKaydet())
            {
                DialogResult cevap = MessageBox.Show("Notlar kaydedilemedi. Yine de çıkılsın mı?",
                    "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (cevap == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }
    }
}
