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
namespace BANKA1._0
{
    public partial class personel_musteri_hesap_sil : Form
    {
        public personel_musteri_hesap_sil()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True");

        private void personel_musteri_hesap_sil_Load(object sender, EventArgs e)
        {

        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            // Hesap numarasının boş olup olmadığını kontrol et
            if (string.IsNullOrWhiteSpace(textHESAPNO.Text))
            {
                MessageBox.Show("Lütfen bir hesap numarası giriniz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                baglanti.Open();

                // Müşterinin bilgilerini (Ad, Soyad, Bakiye) veritabanından çek
                SqlCommand bilgiKomut = new SqlCommand("SELECT AD, SOYAD, BAKİYE FROM TBLMUSTERİLER WHERE HESAPNO = @p1", baglanti);
                bilgiKomut.Parameters.AddWithValue("@p1", textHESAPNO.Text);

                SqlDataReader reader = bilgiKomut.ExecuteReader();

                if (reader.Read())
                {
                    string ad = reader["AD"]?.ToString();
                    string soyad = reader["SOYAD"]?.ToString();
                    decimal bakiye = reader["BAKIYE"] != DBNull.Value ? Convert.ToDecimal(reader["BAKIYE"]) : 0;

                    reader.Close(); // Reader'ı kapatıyoruz çünkü aynı bağlantıyı kullanacağız

                    // Bakiyenin sıfır olup olmadığını kontrol et
                    if (bakiye != 0)
                    {
                        MessageBox.Show($"Hesap kapatmak için bakiyenizin 0 TL olması gerekmektedir.\nMevcut Bakiye: {bakiye} TL", "Bakiye Eksik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Kapatma işlemi için onay al
                    DialogResult sonuc = MessageBox.Show($"{ad} {soyad} adlı müşterinin hesabını kapatmak istediğinizden emin misiniz?", "Hesap Kapatma Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (sonuc == DialogResult.Yes)
                    {
                        // Hesabı sil veya pasif hale getir (burada silme işlemi yapılıyor)
                        SqlCommand kapatKomut = new SqlCommand("DELETE FROM TBLMUSTERİLER WHERE HESAPNO = @p1", baglanti);
                        kapatKomut.Parameters.AddWithValue("@p1", textHESAPNO.Text);

                        int etkilenenSatir = kapatKomut.ExecuteNonQuery();

                        if (etkilenenSatir > 0)
                        {
                            MessageBox.Show("Müşteri hesabı başarıyla kapatıldı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Hesap kapatma işlemi başarısız oldu. Lütfen tekrar deneyiniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Hesap kapatma işlemi iptal edildi.", "İptal Edildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Bu hesap numarasına ait bir müşteri bulunmamaktadır.", "Hesap Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                baglanti.Close();
            }
        }
    }
}
