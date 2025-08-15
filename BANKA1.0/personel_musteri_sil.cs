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
    public partial class personel_musteri_sil : Form
    {
        public personel_musteri_sil()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True");
        private void BTNKAYDET_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(maskedHESAPNO.Text))
            {
                MessageBox.Show("Lütfen bir hesap numarası giriniz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                baglanti.Open();

                // Müşteri bilgilerini al
                SqlCommand bilgiKomut = new SqlCommand("SELECT AD, SOYAD, BAKİYE FROM TBLMUSTERİLER WHERE HESAPNO = @p1", baglanti);
                bilgiKomut.Parameters.AddWithValue("@p1", maskedHESAPNO.Text);

                SqlDataReader reader = bilgiKomut.ExecuteReader();

                if (reader.Read())
                {
                    string ad = reader["AD"]?.ToString();
                    string soyad = reader["SOYAD"]?.ToString();
                    decimal bakiye = 0;

                    // Bakiye değerini oku
                    if (reader["BAKİYE"] != DBNull.Value)
                    {
                        bakiye = Convert.ToDecimal(reader["BAKİYE"]);
                    }

                    reader.Close();

                    // Bakiyeyi kontrol et
                    if (bakiye != 0)
                    {
                        MessageBox.Show($"Hesap kapatmak için bakiyenizin 0 TL olması gerekmektedir.\nMevcut Bakiye: {bakiye} TL", "Bakiye Eksik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Hesap kapatma onayı al
                    DialogResult sonuc = MessageBox.Show($"{ad} {soyad} adlı müşterinin hesabını kapatmak istediğinizden emin misiniz?", "Hesap Kapatma Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (sonuc == DialogResult.Yes)
                    {
                        SqlCommand kapatKomut = new SqlCommand("DELETE FROM TBLMUSTERİLER WHERE HESAPNO = @p1", baglanti);
                        kapatKomut.Parameters.AddWithValue("@p1", maskedHESAPNO.Text);

                        int etkilenenSatir = kapatKomut.ExecuteNonQuery();

                        if (etkilenenSatir > 0)
                        {
                            MessageBox.Show("Müşteri hesabı başarıyla kapatıldı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Hesap kapatma işlemi başarısız oldu.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

    } }
