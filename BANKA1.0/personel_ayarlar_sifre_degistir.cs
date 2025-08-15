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
    public partial class personel_ayarlar_sifre_degistir : Form
    {
        public personel_ayarlar_sifre_degistir()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True");

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            string kullaniciAd = textKULLANICI.Text;
            string eskiSifre = textESKISIFRE.Text;
            string yeniSifre = textYENİSIFRE.Text;
            string yeniSifreTekrar = textYENİTEKRAR.Text;

            // Yeni şifrelerin aynı olup olmadığını kontrol eden fonksiyon
            if (!YeniSifrelerAyniMi(yeniSifre, yeniSifreTekrar))
            {
                MessageBox.Show("Yeni şifreler uyuşmuyor. Lütfen kontrol edin.");
                return;
            }

            // Veritabanına bağlan ve kullanıcı adı ve eski şifreyi kontrol et
            baglanti.Open();
            SqlCommand kontrolKomutu = new SqlCommand(
                "SELECT COUNT(*) FROM TBLPERSONELLER WHERE KULLANICIAD = @kullaniciAd AND SIFRE = @eskiSifre",
                baglanti
            );
            kontrolKomutu.Parameters.AddWithValue("@kullaniciAd", kullaniciAd);
            kontrolKomutu.Parameters.AddWithValue("@eskiSifre", eskiSifre);

            int kayitSayisi = (int)kontrolKomutu.ExecuteScalar();

            if (kayitSayisi == 1) // Kullanıcı adı ve eski şifre doğruysa
            {
                SqlCommand guncelleKomutu = new SqlCommand(
                    "UPDATE TBLPERSONELLER SET SIFRE = @yeniSifre WHERE KULLANICIAD = @kullaniciAd AND SIFRE = @eskiSifre",
                    baglanti
                );
                guncelleKomutu.Parameters.AddWithValue("@yeniSifre", yeniSifre);
                guncelleKomutu.Parameters.AddWithValue("@kullaniciAd", kullaniciAd);
                guncelleKomutu.Parameters.AddWithValue("@eskiSifre", eskiSifre);

                guncelleKomutu.ExecuteNonQuery();
                MessageBox.Show("Şifreniz başarıyla değiştirildi.");
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya eski şifre yanlış. Lütfen kontrol edin.");
            }

            baglanti.Close();
        }

        // Yeni şifrelerin aynı olup olmadığını kontrol eden fonksiyon
        private bool YeniSifrelerAyniMi(string sifre1, string sifre2)
        {
            return sifre1 == sifre2;
        }

        private void labelControl3_Click(object sender, EventArgs e)
        {

        }

        private void textKULLANICI_EditValueChanged(object sender, EventArgs e)
        {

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
    }

   
    }
    

