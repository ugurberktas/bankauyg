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
    public partial class yoneticiSubeler : Form
    {
        public yoneticiSubeler()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True");

        private void yoneticiSubeler_Load(object sender, EventArgs e)
        {

        }

        private void maskedTC_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void labelControl5_Click(object sender, EventArgs e)
        {

        }
        private void FormuTemizle()
        {
            // Tüm alanları temizle
            textSUBEAD.Text = "";
            maskedKOD.Text = "";
            textIL.Text = "";
            maskedTELEFON.Text = "";
            textMUDUR.Text = "";
            maskedTARİH.Text = "";
        }

        private void BTNHESAP_Click(object sender, EventArgs e)
        {
            // Random bir hesap numarası oluştur
            Random rastgele = new Random();
            int sayı = rastgele.Next(100000, 1000000);
            maskedKOD.Text = sayı.ToString();

            // Hesap numarasını mesaj kutusu ile bildir
            MessageBox.Show("Oluşturulan Hesap Numarası: " + sayı, "Hesap Numarası", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            // Hesap numarası kontrolü
            if (string.IsNullOrWhiteSpace(maskedKOD.Text))
            {
                MessageBox.Show("Lütfen bir şube kodu alınız!", "Eksik şube kodu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Diğer alanların eksik kontrolü
            if (string.IsNullOrWhiteSpace(textSUBEAD.Text) || string.IsNullOrWhiteSpace(maskedKOD.Text) ||
                string.IsNullOrWhiteSpace(maskedTARİH.Text) || string.IsNullOrWhiteSpace(maskedTELEFON.Text) ||
                string.IsNullOrWhiteSpace(textIL.Text) || string.IsNullOrWhiteSpace(textMUDUR.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                FormuTemizle();
                return;
            }
            try
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("INSERT INTO TBLSUBELER (SUBE_ADI, SUBE_KODU, İL, TELEFON, YONETİCİ, ACILIS_TARİHİ) VALUES (@p1, @p2, @p3, @p4, @p5, @p6)", baglanti);
                komut.Parameters.AddWithValue("@p1", textSUBEAD.Text);
                komut.Parameters.AddWithValue("@p2", maskedKOD.Text);
                komut.Parameters.AddWithValue("@p3", textIL.Text);
                komut.Parameters.AddWithValue("@p4", maskedTELEFON.Text);
                komut.Parameters.AddWithValue("@p5", textMUDUR.Text);
                komut.Parameters.AddWithValue("@p6", DateTime.Parse(maskedTARİH.Text));

                komut.ExecuteNonQuery();
                MessageBox.Show("Şube kayıt başarılı bir şekilde oluşturulmuştur", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);


              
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
    

