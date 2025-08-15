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
    public partial class Musteri_kayıt : Form
    {
        public Musteri_kayıt()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True");
        private void BTNKAYDET_Click(object sender, EventArgs e)
        {
            // Hesap numarası kontrolü
            if (string.IsNullOrWhiteSpace(maskedHESAPNO.Text))
            {
                MessageBox.Show("Lütfen bir hesap numarası alınız!", "Eksik Hesap Numarası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Diğer alanların eksik kontrolü
            if (string.IsNullOrWhiteSpace(textAD.Text) || string.IsNullOrWhiteSpace(textSAYAD.Text) ||
                string.IsNullOrWhiteSpace(maskedTC.Text) || string.IsNullOrWhiteSpace(maskedTELEFON.Text) ||
                string.IsNullOrWhiteSpace(textSIFRE.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("INSERT INTO TBLMUSTERİLER (AD, SOYAD, TC, TELEFON, HESAPNO, SIFRE) VALUES (@p1, @p2, @p3, @p4, @p5, @p6)", baglanti);
                komut.Parameters.AddWithValue("@p1", textAD.Text);
                komut.Parameters.AddWithValue("@p2", textSAYAD.Text);
                komut.Parameters.AddWithValue("@p3", maskedTC.Text);
                komut.Parameters.AddWithValue("@p4", maskedTELEFON.Text);
                komut.Parameters.AddWithValue("@p5", maskedHESAPNO.Text);
                komut.Parameters.AddWithValue("@p6", textSIFRE.Text);
                komut.ExecuteNonQuery();
                MessageBox.Show("Kayıt başarılı bir şekilde oluşturulmuştur", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);


                // Formu temizleme
                FormuTemizle();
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

        private void FormuTemizle()
        {
            // Tüm alanları temizle
            textAD.Text= "";
            textSAYAD.Text = "";
            maskedTC.Text = "";
            maskedTELEFON.Text = "";
            maskedHESAPNO.Text = "";
            textSIFRE.Text = "";
        }




        private void BTNHESAP_Click(object sender, EventArgs e)
        {
            // Random bir hesap numarası oluştur
            Random rastgele = new Random();
            int sayı = rastgele.Next(100000, 1000000);
            maskedHESAPNO.Text = sayı.ToString();

            // Hesap numarasını mesaj kutusu ile bildir
            MessageBox.Show("Oluşturulan Hesap Numarası: " + sayı, "Hesap Numarası", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            musterigiris frm1 = new musterigiris();
            frm1.Show();
            this.Hide();
        }

        private void Musteri_kayıt_Load(object sender, EventArgs e)
        {

        }
    }
}
