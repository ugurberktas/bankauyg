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
    public partial class yonetici_sifre_degistir : Form
    {
        public yonetici_sifre_degistir()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True");

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            string eskiSifre = textESKISIFRE.Text;
            string yeniSifre = textYENİSIFRE.Text;
            string yeniSifreTekrar = textYENİTEKRAR.Text;

            // Yeni şifrelerin aynı olup olmadığını kontrol eden fonksiyon
            if (!YeniSifrelerAyniMi(yeniSifre, yeniSifreTekrar))
            {
                MessageBox.Show("Yeni şifreler uyuşmuyor. Lütfen kontrol edin.");
                return;
            }

            // Veritabanına bağlan ve eski şifreyi kontrol et
            baglanti.Open();
            SqlCommand kontrolKomutu = new SqlCommand("SELECT COUNT(*) FROM yonetici_giris WHERE sifre = @eskiSifre", baglanti);
            kontrolKomutu.Parameters.AddWithValue("@eskiSifre", eskiSifre);

            int sifreDogruMu = (int)kontrolKomutu.ExecuteScalar();

            if (sifreDogruMu == 1) // Eski şifre doğruysa
            {
                SqlCommand guncelleKomutu = new SqlCommand("UPDATE yonetici_giris SET sifre = @yeniSifre WHERE sifre = @eskiSifre", baglanti);
                guncelleKomutu.Parameters.AddWithValue("@yeniSifre", yeniSifre);
                guncelleKomutu.Parameters.AddWithValue("@eskiSifre", eskiSifre);

                guncelleKomutu.ExecuteNonQuery();
                MessageBox.Show("Şifreniz başarıyla değiştirildi.");
            }
            else
            {
                MessageBox.Show("Eski şifreniz yanlış. Lütfen kontrol edin.");
            }

            baglanti.Close();
        }

        // Yeni şifrelerin aynı olup olmadığını kontrol eden fonksiyon
        private bool YeniSifrelerAyniMi(string sifre1, string sifre2)
        {
            return sifre1 == sifre2;
        }

        private void textYENİSIFRE_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void textYENİTEKRAR_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void textESKISIFRE_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void labelControl1_Click(object sender, EventArgs e)
        {

        }

        private void labelControl4_Click(object sender, EventArgs e)
        {

        }

        private void labelControl2_Click(object sender, EventArgs e)
        {

        }

        private void yonetici_sifre_degistir_Load(object sender, EventArgs e)
        {

        }
    }
}

       
    

