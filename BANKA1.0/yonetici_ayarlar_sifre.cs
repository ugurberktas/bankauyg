using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BANKA1._0
{
    public partial class yonetici_ayarlar_sifre : Form
    {
        public yonetici_ayarlar_sifre()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True");

        private void bilgilerigetir_Click(object sender, EventArgs e)
        {
            // Kullanıcı adı kontrolü
            if (string.IsNullOrWhiteSpace(textkullanıcı.Text))
            {
                MessageBox.Show("Lütfen geçerli bir kullanıcı adı girin!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True"))
                {
                    baglanti.Open();

                    SqlCommand ara = new SqlCommand("SELECT SIFRE FROM yonetici_giris WHERE kullanıcı_adı = @K1", baglanti);
                    ara.Parameters.AddWithValue("@K1", textkullanıcı.Text);

                    SqlDataReader dr = ara.ExecuteReader();
                    if (dr.Read())
                    {
                        // Şifre TextBox'a dolduruluyor
                        textsıfre.Text = dr["SIFRE"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("Girilen kullanıcı adına ait bir kayıt bulunamadı!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            textkullanıcı.Text = "";
            textsıfre.Text = "";
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void güncelle_Click(object sender, EventArgs e)
        {
            // Boş alan kontrolü
            if (string.IsNullOrWhiteSpace(textkullanıcı.Text) ||
                string.IsNullOrWhiteSpace(textsıfre.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True"))
                {
                    baglanti.Open();

                    SqlCommand guncelle = new SqlCommand("UPDATE yonetici_giris SET sifre = @p1 WHERE kullanıcı_adı = @p2", baglanti);
                    guncelle.Parameters.AddWithValue("@p1", textsıfre.Text);
                    guncelle.Parameters.AddWithValue("@p2", textkullanıcı.Text);

                    int etkilenenSatir = guncelle.ExecuteNonQuery();
                    if (etkilenenSatir > 0)
                    {
                        MessageBox.Show("Şifre başarıyla güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        FormuTemizle();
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

        private void yonetici_ayarlar_sifre_Load(object sender, EventArgs e)
        {

        }

        private void yonetici_ayarlar_sifre_Load_1(object sender, EventArgs e)
        {

        }
    }
}
