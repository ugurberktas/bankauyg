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
    public partial class personel_musteri_para__cek : Form
    {
        public personel_musteri_para__cek()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True");

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            // Hesap No ve Tutar Kontrolü
            if (string.IsNullOrWhiteSpace(maskedHESAPNO.Text) || string.IsNullOrWhiteSpace(maskedTUTAR.Text))
            {
                MessageBox.Show("Lütfen Hesap No ve Tutar alanlarını doldurunuz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                baglanti.Open();

                // Hesap No doğrulama ve bakiye kontrolü
                SqlCommand kontrolKomut = new SqlCommand("SELECT BAKİYE FROM TBLMUSTERİLER WHERE HESAPNO = @hesapno", baglanti);
                kontrolKomut.Parameters.AddWithValue("@hesapno", maskedHESAPNO.Text);

                object bakiyeObj = kontrolKomut.ExecuteScalar();

                if (bakiyeObj != null) // Hesap bulundu
                {
                    decimal bakiye = Convert.ToDecimal(bakiyeObj);
                    decimal cekilecekTutar;

                    if (decimal.TryParse(maskedTUTAR.Text, out cekilecekTutar))
                    {
                        if (cekilecekTutar > bakiye)
                        {
                            MessageBox.Show($"Bakiyeniz yetersiz! Mevcut Bakiye: {bakiye} TL", "Yetersiz Bakiye", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            // Para çekme işlemi
                            decimal yeniBakiye = bakiye - cekilecekTutar;

                            SqlCommand guncelleKomut = new SqlCommand("UPDATE TBLMUSTERİLER SET BAKİYE = @yeniBakiye WHERE HESAPNO = @hesapno", baglanti);
                            guncelleKomut.Parameters.AddWithValue("@yeniBakiye", yeniBakiye);
                            guncelleKomut.Parameters.AddWithValue("@hesapno", maskedHESAPNO.Text);

                            int etkilenenSatir = guncelleKomut.ExecuteNonQuery();

                            if (etkilenenSatir > 0)
                            {
                                MessageBox.Show($"Para çekme işlemi başarılı!\nÇekilen Tutar: {cekilecekTutar} TL\nKalan Bakiye: {yeniBakiye} TL", "İşlem Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                maskedTUTAR.Clear(); // Alanı temizle
                            }
                            else
                            {
                                MessageBox.Show("Para çekme işlemi sırasında bir hata oluştu!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Geçerli bir tutar giriniz!", "Hatalı Tutar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Girilen Hesap No hatalı veya bulunamadı!", "Hesap Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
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

        private void personel_musteri_para__cek_Load(object sender, EventArgs e)
        {

        }
    }
}
   