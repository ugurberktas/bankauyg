using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BANKA1._0
{
    public partial class musteri_hesap_acma : Form
    {
        public musteri_hesap_acma()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True");

        private void musteri_hesap_acma_Load(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // IBAN formatı: TR + 2 kontrol rakamı + 22 haneli sayı
            Random rnd = new Random();

            // 2 haneli kontrol numarası (10-99 arasında rastgele bir sayı)
            string kontrolNumarasi = rnd.Next(10, 100).ToString();

            // 22 haneli hesap numarasını oluşturma
            string hesapNumarasi = "";
            for (int i = 0; i < 22; i++)
            {
                hesapNumarasi += rnd.Next(0, 10).ToString(); // Her rakamı ayrı ayrı üret
            }

            // TR ile birleştirilmiş IBAN
            textIBAN.Text = "TR" + kontrolNumarasi + hesapNumarasi;

            // Örnek çıktı: TR351234567890123456789012
        }
        private void labelControl1_Click(object sender, EventArgs e)
        {
            // Buraya ihtiyacınıza uygun kod ekleyin.
        }

        private void HESAP_AC_Click(object sender, EventArgs e)
        {
            // TC kimlik numarasının boş olup olmadığını kontrol et
            if (string.IsNullOrWhiteSpace(maskedTC.Text))
            {
                MessageBox.Show("Lütfen bir TC numarası giriniz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // IBAN'ın oluşturulmuş olup olmadığını kontrol et
            if (string.IsNullOrWhiteSpace(textIBAN.Text) || !textIBAN.Text.StartsWith("TR") || textIBAN.Text.Length != 26)
            {
                MessageBox.Show("Geçerli bir IBAN oluşturulmamış! Lütfen tekrar deneyiniz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Radyo butonlarından birinin seçilip seçilmediğini kontrol et
            if (!radioButton1.Checked && !radioButton2.Checked)
            {
                MessageBox.Show("Lütfen hesap tipi seçiniz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                baglanti.Open();

                // Kullanıcının daha önce bir hesabı var mı kontrol et
                SqlCommand kontrolKomut = new SqlCommand("SELECT İBANNO FROM TBLMUSTERİLER WHERE TC = @p1", baglanti);
                kontrolKomut.Parameters.AddWithValue("@p1", maskedTC.Text);

                object mevcutIban = kontrolKomut.ExecuteScalar();

                if (mevcutIban != null) // Eğer bir sonuç dönerse
                {
                    MessageBox.Show($"Bu TC kimlik numarasına ait zaten bir hesap bulunmaktadır.\nMevcut IBAN: {mevcutIban}", "Hesap Mevcut", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Yeni müşteri kaydı oluştur
                SqlCommand hesapKaydetKomut = new SqlCommand(
                    "INSERT INTO TBLMUSTERİLER (TC, İBANNO, BAKİYE) VALUES (@p1, @p2, @p3)", baglanti);
                hesapKaydetKomut.Parameters.AddWithValue("@p1", maskedTC.Text);
                hesapKaydetKomut.Parameters.AddWithValue("@p2", textIBAN.Text);
                hesapKaydetKomut.Parameters.AddWithValue("@p3", 0); // Başlangıç bakiyesi 0 TL

                hesapKaydetKomut.ExecuteNonQuery();

                MessageBox.Show("Müşteri hesabı başarıyla oluşturuldu!\nBakiyeniz: 0 TL", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
