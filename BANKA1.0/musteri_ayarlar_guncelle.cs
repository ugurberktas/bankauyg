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
    public partial class musteri_ayarlar_guncelle : Form
    {
        public musteri_ayarlar_guncelle()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True");
        
        private void musteri_bilgileri_guncelle_Load(object sender, EventArgs e)
        {
           
        }
        private void BTNKAYDET_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(maskedTC.Text))
            {
                MessageBox.Show("Lütfen bir TC numarası giriniz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("SELECT * FROM TBLMUSTERİLER WHERE TC = @p1", baglanti);
                komut.Parameters.AddWithValue("@p1", maskedTC.Text);

                SqlDataReader dr = komut.ExecuteReader();

                if (dr.Read())
                {
                    // Bilgileri text alanlarına doldur
                    textAD.Text = dr["AD"].ToString();
                    textSAYAD.Text = dr["SOYAD"].ToString();
                    maskedTELEFON.Text = dr["TELEFON"].ToString();
                    maskedHESAPNO.Text = dr["HESAPNO"].ToString();
                    textSIFRE.Text = dr["SIFRE"].ToString();
                }
                else
                {
                    MessageBox.Show("Girilen TC numarasına ait müşteri bulunamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                dr.Close();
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

        private void GÜNCELLE_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(maskedTC.Text))
            {
                MessageBox.Show("Lütfen bir TC numarası giriniz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("UPDATE TBLMUSTERİLER SET AD = @p1, SOYAD = @p2, TELEFON = @p3, SIFRE = @p4 WHERE TC = @p5", baglanti);
                komut.Parameters.AddWithValue("@p1", textAD.Text);
                komut.Parameters.AddWithValue("@p2", textSAYAD.Text);
                komut.Parameters.AddWithValue("@p3", maskedTELEFON.Text);
                komut.Parameters.AddWithValue("@p4", textSIFRE.Text);
                komut.Parameters.AddWithValue("@p5", maskedTC.Text);

                komut.ExecuteNonQuery();
                MessageBox.Show("Bilgileriniz başarıyla güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void musteri_ayarlar_guncelle_Load(object sender, EventArgs e)
        {

        }

        private void textAD_EditValueChanged(object sender, EventArgs e)
        {

        }
    }
}

       
