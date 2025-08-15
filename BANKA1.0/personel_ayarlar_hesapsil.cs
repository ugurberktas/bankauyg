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
    public partial class personel_ayarlar_hesapsil : Form
    {
        public personel_ayarlar_hesapsil()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True");

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            string kullaniciAd = textKULLANICI.Text;
            string sifre = textSIFRE.Text;

            // Veritabanına bağlan ve kullanıcı adı ve şifreyi kontrol et
            baglanti.Open();
            SqlCommand kontrolKomutu = new SqlCommand(
                "SELECT COUNT(*) FROM TBLPERSONELLER WHERE KULLANICIAD = @kullaniciAd AND SIFRE = @sifre",
                baglanti
            );
            kontrolKomutu.Parameters.AddWithValue("@kullaniciAd", kullaniciAd);
            kontrolKomutu.Parameters.AddWithValue("@sifre", sifre);

            int kayitSayisi = (int)kontrolKomutu.ExecuteScalar();

            if (kayitSayisi == 1) // Kullanıcı adı ve şifre doğruysa
            {
                DialogResult sonuc = MessageBox.Show(
                    "Hesabınızı silmek istediğinize emin misiniz? Bu işlem geri alınamaz.",
                    "Hesap Silme Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (sonuc == DialogResult.Yes)
                {
                    SqlCommand silKomutu = new SqlCommand(
                        "DELETE FROM TBLPERSONELLER WHERE KULLANICIAD = @kullaniciAd AND SIFRE = @sifre",
                        baglanti
                    );
                    silKomutu.Parameters.AddWithValue("@kullaniciAd", kullaniciAd);
                    silKomutu.Parameters.AddWithValue("@sifre", sifre);

                    silKomutu.ExecuteNonQuery();
                    MessageBox.Show("Hesabınız başarıyla silindi.");
                }
                else
                {
                    MessageBox.Show("Hesap silme işlemi iptal edildi.");
                }
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre yanlış. Lütfen kontrol edin.");
            }

            baglanti.Close();
        }

        private void labelControl3_Click(object sender, EventArgs e)
        {

        }

        private void textKULLANICI_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void textSIFRE_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void labelControl4_Click(object sender, EventArgs e)
        {

        }
    }
}
    