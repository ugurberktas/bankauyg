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
    public partial class personel_musteri_guncelle : Form
    {
        public personel_musteri_guncelle()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True");



        private void güncelle_Click(object sender, EventArgs e)
        {
            // Boş alan kontrolü
            if (string.IsNullOrWhiteSpace(maskedHESAPNO.Text) ||
                string.IsNullOrWhiteSpace(textAD.Text) ||
                string.IsNullOrWhiteSpace(textSOYAD.Text) ||
                string.IsNullOrWhiteSpace(maskedTC.Text) ||
                string.IsNullOrWhiteSpace(maskedTELEFON.Text) ||
                string.IsNullOrWhiteSpace(textSIFRE.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True"))
                {
                    baglanti.Open();

                    SqlCommand guncelle = new SqlCommand("UPDATE TBLMUSTERİLER SET AD = @p1, SOYAD = @p2, TC = @p3, TELEFON = @p4, SIFRE = @p5 WHERE HESAPNO = @p6", baglanti);
                    guncelle.Parameters.AddWithValue("@p1", textAD.Text);
                    guncelle.Parameters.AddWithValue("@p2", textSOYAD.Text);
                    guncelle.Parameters.AddWithValue("@p3", maskedTC.Text);
                    guncelle.Parameters.AddWithValue("@p4", maskedTELEFON.Text);
                    guncelle.Parameters.AddWithValue("@p5", textSIFRE.Text);
                    guncelle.Parameters.AddWithValue("@p6", maskedHESAPNO.Text);

                    int etkilenenSatir = guncelle.ExecuteNonQuery();
                    if (etkilenenSatir > 0)
                    {
                        MessageBox.Show("Bilgiler başarıyla güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Güncelleme sırasında bir sorun oluştu!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void bilgilerigetir_Click(object sender, EventArgs e)
        {
            // Hesap numarası kontrolü
            if (string.IsNullOrWhiteSpace(maskedHESAPNO.Text))
            {
                MessageBox.Show("Lütfen geçerli bir hesap numarası girin!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True"))
                {
                    baglanti.Open();

                    SqlCommand ara = new SqlCommand("SELECT AD, SOYAD, TC, TELEFON, SIFRE FROM TBLMUSTERİLER WHERE HESAPNO = @K1", baglanti);
                    ara.Parameters.AddWithValue("@K1", maskedHESAPNO.Text);

                    SqlDataReader dr = ara.ExecuteReader();
                    if (dr.Read())
                    {
                        // Veriler TextBox'lara dolduruluyor
                        textAD.Text = dr["AD"].ToString();
                        textSOYAD.Text = dr["SOYAD"].ToString();
                        maskedTC.Text = dr["TC"].ToString();
                        maskedTELEFON.Text = dr["TELEFON"].ToString();
                        textSIFRE.Text = dr["SIFRE"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("Girilen hesap numarasına ait bir müşteri bulunamadı!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void FormuTemizle()
        {
            // Tüm alanları temizle
            textAD.Text = "";
            textSOYAD.Text = "";
            maskedTC.Text = "";
            maskedTELEFON.Text = "";
            maskedHESAPNO.Text = "";
            textSIFRE.Text = "";
        }
        private void simpleButton1_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void personel_musteri_guncelle_Load(object sender, EventArgs e)
        {

        }
    }
}