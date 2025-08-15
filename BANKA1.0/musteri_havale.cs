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
    public partial class musteri_havale : Form
    {
        public musteri_havale()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True");

        private void GÖNDER_Click(object sender, EventArgs e)
        {
            // Giriş bilgilerini kontrol et
            if (string.IsNullOrWhiteSpace(maskedHESAP.Text) ||
                string.IsNullOrWhiteSpace(textIBAN.Text) ||
                string.IsNullOrWhiteSpace(textAD.Text) ||
                string.IsNullOrWhiteSpace(textTUTAR.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // IBAN kontrolü
            if (!textIBAN.Text.StartsWith("TR"))
            {
                MessageBox.Show("IBAN 'TR' ile başlamalıdır!", "Geçersiz IBAN", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                decimal gonderilenTutar = Convert.ToDecimal(textTUTAR.Text);
                decimal kesinti = 4.58m;

                baglanti.Open();

                // 1. Girilen IBAN ve Ad uyuşuyor mu kontrol et
                SqlCommand aliciKontrol = new SqlCommand("SELECT BAKİYE FROM TBLMUSTERİLER WHERE İBANNO = @iban AND AD = @ad", baglanti);
                aliciKontrol.Parameters.AddWithValue("@iban", textIBAN.Text);
                aliciKontrol.Parameters.AddWithValue("@ad", textAD.Text);

                object aliciBakiyeObj = aliciKontrol.ExecuteScalar();

                if (aliciBakiyeObj == null)
                {
                    MessageBox.Show("Girilen İBAN ve ad eşleşmiyor. Lütfen bilgileri kontrol edin!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 2. Göndericinin bakiyesini kontrol et
                SqlCommand gondericiKontrol = new SqlCommand("SELECT BAKİYE FROM TBLMUSTERİLER WHERE HESAPNO = @hesapno", baglanti);
                gondericiKontrol.Parameters.AddWithValue("@hesapno", maskedHESAP.Text);

                object gondericiBakiyeObj = gondericiKontrol.ExecuteScalar();

                if (gondericiBakiyeObj == null)
                {
                    MessageBox.Show("Gönderici hesap bulunamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal gondericiBakiye = Convert.ToDecimal(gondericiBakiyeObj);

                if (gondericiBakiye < (gonderilenTutar + kesinti))
                {
                    MessageBox.Show($"Hesabınızda yeterli bakiye bulunmuyor! (Havale tutarı + kesinti: {gonderilenTutar + kesinti} TL)", "Yetersiz Bakiye", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 3. İşlem: Göndericiden havale tutarını ve kesintiyi düş
                SqlCommand gondericiGuncelle = new SqlCommand("UPDATE TBLMUSTERİLER SET BAKİYE = BAKİYE - @toplamKesinti WHERE HESAPNO = @hesapno", baglanti);
                gondericiGuncelle.Parameters.AddWithValue("@toplamKesinti", gonderilenTutar + kesinti);
                gondericiGuncelle.Parameters.AddWithValue("@hesapno", maskedHESAP.Text);
                gondericiGuncelle.ExecuteNonQuery();

                // 4. Alıcının bakiyesini güncelle
                SqlCommand aliciGuncelle = new SqlCommand("UPDATE TBLMUSTERİLER SET BAKİYE = BAKİYE + @tutar WHERE İBANNO = @iban", baglanti);
                aliciGuncelle.Parameters.AddWithValue("@tutar", gonderilenTutar);
                aliciGuncelle.Parameters.AddWithValue("@iban", textIBAN.Text);
                aliciGuncelle.ExecuteNonQuery();

                // 5. Kesintiyi TBLKASA tablosuna ekle
                SqlCommand kasaKontrol = new SqlCommand("SELECT kar FROM TBLKASA WHERE ID = 1", baglanti);
                object kasaKarObj = kasaKontrol.ExecuteScalar();

                if (kasaKarObj == null || kasaKarObj == DBNull.Value)
                {
                    // Eğer kar NULL ise sıfırla başlat ve kesintiyi ekle
                    SqlCommand kasaGuncelle = new SqlCommand("UPDATE TBLKASA SET kar = @kesinti WHERE ID = 1", baglanti);
                    kasaGuncelle.Parameters.AddWithValue("@kesinti", kesinti);
                    kasaGuncelle.ExecuteNonQuery();
                }
                else
                {
                    // Eğer kar NULL değilse mevcut değerin üzerine ekle
                    SqlCommand kasaGuncelle = new SqlCommand("UPDATE TBLKASA SET kar = kar + @kesinti WHERE ID = 1", baglanti);
                    kasaGuncelle.Parameters.AddWithValue("@kesinti", kesinti);
                    kasaGuncelle.ExecuteNonQuery();
                }

                // İşlem başarılı mesajı
                MessageBox.Show($"Havale işlemi başarılı! Gönderilen Tutar: {gonderilenTutar} TL\nKesinti: {kesinti} TL", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Gönderici bakiyesini güncelle ve göster
                gondericiKontrol = new SqlCommand("SELECT BAKİYE FROM TBLMUSTERİLER WHERE HESAPNO = @hesapno", baglanti);
                gondericiKontrol.Parameters.AddWithValue("@hesapno", maskedHESAP.Text);
                gondericiBakiye = Convert.ToDecimal(gondericiKontrol.ExecuteScalar());
                labelBAKIYE.Text = $"Hesabınızdaki Güncel Bakiye: {gondericiBakiye} TL";

                // Alanları temizle
                textIBAN.Text = "";
                textAD.Text = "";
                textTUTAR.Text = "";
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

   

