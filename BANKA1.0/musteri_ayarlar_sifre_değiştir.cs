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
    public partial class musteri_ayarlar_sifre_değiştir : Form
    {
        public musteri_ayarlar_sifre_değiştir()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True");

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            string eskiSifre = textESKISIFRE.Text;
            string yeniSifre = textYENİSIFRE.Text;
            string yeniSifreTekrar = textYENİTEKRAR.Text;

            if (!YeniSifrelerAyniMi(yeniSifre, yeniSifreTekrar))
            {
                MessageBox.Show("Yeni şifreler uyuşmuyor. Lütfen kontrol edin.");
                return;
            }

            baglanti.Open();
            SqlCommand kontrolKomutu = new SqlCommand(
                "SELECT COUNT(*) FROM TBLMUSTERİLER WHERE HESAPNO = @hesapNo AND SIFRE = @eskiSifre",
                baglanti
            );
            kontrolKomutu.Parameters.Add("@hesapNo", SqlDbType.NVarChar).Value = musterigiris.girenKisiHesapNo;
            kontrolKomutu.Parameters.Add("@eskiSifre", SqlDbType.NVarChar).Value = eskiSifre;

            int kayitSayisi = (int)kontrolKomutu.ExecuteScalar();

            if (kayitSayisi == 1)
            {
                SqlCommand guncelleKomutu = new SqlCommand(
                    "UPDATE TBLMUSTERİLER SET SIFRE = @yeniSifre WHERE HESAPNO = @hesapNo",
                    baglanti
                );
                guncelleKomutu.Parameters.Add("@yeniSifre", SqlDbType.NVarChar).Value = yeniSifre;
                guncelleKomutu.Parameters.Add("@hesapNo", SqlDbType.NVarChar).Value = musterigiris.girenKisiHesapNo;

                guncelleKomutu.ExecuteNonQuery();
                MessageBox.Show("Şifreniz başarıyla değiştirildi.");
            }
            else
            {
                MessageBox.Show("Eski şifre yanlış. Lütfen kontrol edin.");
            }

            baglanti.Close();
        }

        private bool YeniSifrelerAyniMi(string sifre1, string sifre2)
        {
            return sifre1 == sifre2;
        }

        private void musteri_ayarlar_sifre_değiştir_Load(object sender, EventArgs e)
        {

        }
    }
}
