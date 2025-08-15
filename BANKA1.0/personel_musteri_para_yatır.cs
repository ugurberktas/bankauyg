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
    public partial class personel_musteri_para_yatır : Form
    {
        public personel_musteri_para_yatır()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True");

        private void yatır_Click(object sender, EventArgs e)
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

                // Hesap No doğrulama
                SqlCommand kontrolKomut = new SqlCommand("SELECT BAKİYE FROM TBLMUSTERİLER WHERE HESAPNO = @hesapno", baglanti);
                kontrolKomut.Parameters.AddWithValue("@hesapno", maskedHESAPNO.Text);

                object bakiyeObj = kontrolKomut.ExecuteScalar();

                if (bakiyeObj != null) // Hesap bulundu
                {
                    decimal bakiye = Convert.ToDecimal(bakiyeObj);
                    decimal yatirilanTutar;

                    if (decimal.TryParse(maskedTUTAR.Text, out yatirilanTutar))
                    {
                        // Para yatırma işlemi
                        decimal yeniBakiye = bakiye + yatirilanTutar;

                        SqlCommand guncelleKomut = new SqlCommand("UPDATE TBLMUSTERİLER SET BAKİYE = @yeniBakiye WHERE HESAPNO = @hesapno", baglanti);
                        guncelleKomut.Parameters.AddWithValue("@yeniBakiye", yeniBakiye);
                        guncelleKomut.Parameters.AddWithValue("@hesapno", maskedHESAPNO.Text);

                        int etkilenenSatir = guncelleKomut.ExecuteNonQuery();

                        if (etkilenenSatir > 0)
                        {
                            // TBLKASA'daki toplam_para sütununu güncelle
                            SqlCommand kasaGuncelleKomut = new SqlCommand("UPDATE TBLKASA SET toplam_para = ISNULL(toplam_para, 0) + @yatirilanTutar WHERE ID = 1", baglanti);
                            kasaGuncelleKomut.Parameters.AddWithValue("@yatirilanTutar", yatirilanTutar);
                            kasaGuncelleKomut.ExecuteNonQuery();

                            MessageBox.Show($"Para yatırma işlemi başarılı!\nYatırılan Tutar: {yatirilanTutar} TL\nYeni Bakiye: {yeniBakiye} TL", "İşlem Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            maskedTUTAR.Clear(); // Alanı temizle
                        }
                        else
                        {
                            MessageBox.Show("Para yatırma işlemi sırasında bir hata oluştu!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void personel_musteri_para_yatır_Load(object sender, EventArgs e)
        {

        }
    }
    }

