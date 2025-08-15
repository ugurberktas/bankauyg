using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Diagnostics;  // Process için
using System.Threading;    // Thread için

namespace BANKA1._0
{
    public partial class personel_mesaj : Form
    {
        public personel_mesaj()
        {
            InitializeComponent();
        }
        // Veritabanı bağlantısı
        SqlConnection baglanti = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True");

        // Telefon numaralarını çeken metot
        List<string> NumaraGetir(string tabloAdi)
        {
            List<string> numaralar = new List<string>();
            try
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand($"SELECT Telefon FROM {tabloAdi}", baglanti);
                SqlDataReader dr = komut.ExecuteReader();
                while (dr.Read())
                {
                    string numara = dr["Telefon"].ToString();
                    numara = FormatNumara(numara);
                    if (!string.IsNullOrEmpty(numara))
                    {
                        numaralar.Add(numara);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
            return numaralar;
        }

        // Telefon numarasını düzgün formata çevirme (90 ekleme)
        string FormatNumara(string numara)
        {
            numara = numara.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");

            if (numara.StartsWith("0"))
            {
                numara = "90" + numara.Substring(1);  // 0'ı çıkar, 90 ekle
            }
            else if (!numara.StartsWith("90"))
            {
                numara = "90" + numara;  // 90 ekle
            }

            if (numara.Length == 12)  // 90 + 10 haneli numara
            {
                return numara;
            }
            else
            {
                return "";  // Geçersiz numara
            }
        }

        // WhatsApp mesaj gönderme metodu
        void WhatsAppMesajGonder(List<string> numaralar, string mesaj)
        {
            foreach (var numara in numaralar)
            {
                string url = $"https://api.whatsapp.com/send?phone={numara}&text={Uri.EscapeDataString(mesaj)}";
                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = url,
                        UseShellExecute = true
                    });
                    Thread.Sleep(2000);  // Çakışmayı önlemek için 2 saniye bekle
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Mesaj gönderilirken hata oluştu: " + ex.Message);
                }
            }
        }
        private void GONDER_Click(object sender, EventArgs e)
        {
            if (comboALICI.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir alıcı grubu seçiniz.");
                return;
            }

            string secilenGrup = comboALICI.SelectedItem.ToString();
            string mesaj = richMESAJ.Text;

            if (string.IsNullOrWhiteSpace(mesaj))
            {
                MessageBox.Show("Lütfen gönderilecek mesajı giriniz.");
                return;
            }

            string tabloAdi = "";

            switch (secilenGrup)
            {
                case "ŞUBELER":
                    tabloAdi = "TBLSUBELER";
                    break;
                case "PERSONELLER":
                    tabloAdi = "TBLPERSONELLER";
                    break;
                case "MÜŞTERİLER":
                    tabloAdi = "TBLMUSTERiLER";
                    break;
                default:
                    MessageBox.Show("Geçerli bir alıcı grubu seçiniz.");
                    return;
            }

            List<string> numaralar = NumaraGetir(tabloAdi);
            if (numaralar.Count > 0)
            {
                WhatsAppMesajGonder(numaralar, mesaj);
                MessageBox.Show("Mesajlar gönderiliyor.");
            }
            else
            {
                MessageBox.Show("Seçilen gruba ait geçerli bir numara bulunamadı.");
            }
        }

        private void yonetici_mesaj_Load(object sender, EventArgs e)
        {
            // Form yüklendiğinde varsayılan ayarlar yapılabilir.
        }

        private void personel_mesaj_Load(object sender, EventArgs e)
        {

        }
    }
}
    

