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
    public partial class yonetici_personel_sil : Form
    {
        public yonetici_personel_sil()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True");
        private void BTNKAYDET_Click(object sender, EventArgs e)
        {
            // Boş hesap numarası kontrolü
            if (string.IsNullOrWhiteSpace(textKULLANICI.Text))
            {
                MessageBox.Show("Lütfen geçerli bir hesap numarası girin!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True"))
                {
                    baglanti.Open();

                    SqlCommand sil = new SqlCommand("DELETE FROM TBLPERSONELLER WHERE KULLANICIAD = @K1", baglanti);
                    sil.Parameters.AddWithValue("@K1", textKULLANICI.Text);

                    int etkilenenSatir = sil.ExecuteNonQuery();

                    // Eğer silinen kayıt yoksa kullanıcıyı bilgilendir
                    if (etkilenenSatir == 0)
                    {
                        MessageBox.Show("Girilen kullanıcı adı ile eşleşen bir personel bulunamadı!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show("Kayıt başarıyla silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        textKULLANICI.Text = ""; // Alanı temizle
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
    }

