using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BANKA1._0
{
    public partial class yonetici_personel_ekle : Form
    {
        public yonetici_personel_ekle()
        {
            InitializeComponent();
        }

        // Veritabanı bağlantısı
        SqlConnection baglanti = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True");

        private void BTNKAYDET_Click(object sender, EventArgs e)
        {
            // Boş alan kontrolü
            if (string.IsNullOrWhiteSpace(textAD.Text) || string.IsNullOrWhiteSpace(textSAYAD.Text) ||
                string.IsNullOrWhiteSpace(maskedTC.Text) || string.IsNullOrWhiteSpace(maskedTELEFON.Text) ||
                string.IsNullOrWhiteSpace(textKULLANICIADI.Text) || string.IsNullOrWhiteSpace(textSIFRE.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // TC Kimlik No kontrolü (11 karakter olmalı)
            if (maskedTC.Text.Length != 11)
            {
                MessageBox.Show("Geçersiz TC Kimlik Numarası!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Telefon numarası kontrolü (örneğin 10 haneli olmalı)
            if (maskedTELEFON.Text.Length != 14)
            {
                MessageBox.Show("Geçersiz Telefon Numarası!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kullanıcı adı kontrolü (zaten var mı?)
            if (KullaniciAdiVarMi(textKULLANICIADI.Text))
            {
                MessageBox.Show("Bu kullanıcı adı zaten alınmış. Lütfen başka bir kullanıcı adı seçin.", "Kullanıcı Adı Mevcut", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (baglanti)  // Veritabanı bağlantısı using bloğunda açılıyor
                {
                    baglanti.Open();

                    // SQL komutu
                    SqlCommand komut = new SqlCommand("INSERT INTO TBLPERSONELLER (AD, SOYAD, TC, TELEFON, KULLANICIAD, SIFRE, EPOSTA, ADRES) " +
                        "VALUES (@p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8)", baglanti);

                    // Parametreler ekleniyor
                    komut.Parameters.AddWithValue("@p1", textAD.Text);
                    komut.Parameters.AddWithValue("@p2", textSAYAD.Text);
                    komut.Parameters.AddWithValue("@p3", maskedTC.Text);
                    komut.Parameters.AddWithValue("@p4", maskedTELEFON.Text);
                    komut.Parameters.AddWithValue("@p5", textKULLANICIADI.Text);
                    komut.Parameters.AddWithValue("@p6", textSIFRE.Text);  // Şifreyi daha güvenli saklamak için hashleme eklenebilir
                    komut.Parameters.AddWithValue("@p7", textMAİL.Text);
                    komut.Parameters.AddWithValue("@p8", textADRES.Text);

                    // Komut çalıştırılıyor
                    komut.ExecuteNonQuery();
                    MessageBox.Show("Kayıt başarılı bir şekilde oluşturulmuştur", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Formu temizle
                    FormuTemizle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormuTemizle()
        {
            // Formdaki alanları temizle
            textAD.Text = "";
            textSAYAD.Text = "";
            maskedTC.Text = "";
            maskedTELEFON.Text = "";
            textKULLANICIADI.Text = "";
            textSIFRE.Text = "";
            textMAİL.Text = "";
            textADRES.Text = "";
        }

        // Kullanıcı adı var mı? Kontrolü
        private bool KullaniciAdiVarMi(string kullaniciAdi)
        {
            bool varMi = false;
            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True"))
                {
                    conn.Open();
                    SqlCommand komut = new SqlCommand("SELECT COUNT(*) FROM TBLPERSONELLER WHERE KULLANICIAD = @p1", conn);
                    komut.Parameters.AddWithValue("@p1", kullaniciAdi);

                    int sayi = (int)komut.ExecuteScalar();
                    if (sayi > 0)
                    {
                        varMi = true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return varMi;
        }

        private void yonetici_personel_ekle_Load(object sender, EventArgs e)
        {

        }

        private void maskedTELEFON_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }
    }
}
