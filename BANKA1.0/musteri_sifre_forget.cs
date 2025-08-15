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
    public partial class musteri_sifre_forget : Form
    {
        public musteri_sifre_forget()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True");
        private void simpleButton1_Click(object sender, EventArgs e)
        {
            // TC ve telefon kontrolü
            if (string.IsNullOrWhiteSpace(maskedTC.Text) || string.IsNullOrWhiteSpace(maskedTELEFON.Text) ||
                string.IsNullOrWhiteSpace(textYENİ.Text) || string.IsNullOrWhiteSpace(textSIFRE.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (textYENİ.Text != textSIFRE.Text)
            {
                MessageBox.Show("Yeni şifreler eşleşmiyor!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                baglanti.Open();
                // TC ve telefon kontrolü
                SqlCommand kontrolKomut = new SqlCommand("SELECT COUNT(*) FROM TBLMUSTERİLER WHERE TC = @tc AND TELEFON = @telefon", baglanti);
                kontrolKomut.Parameters.AddWithValue("@tc", maskedTC.Text);
                kontrolKomut.Parameters.AddWithValue("@telefon", maskedTELEFON.Text);

                int kayitSayisi = (int)kontrolKomut.ExecuteScalar();
                if (kayitSayisi == 0)
                {
                    MessageBox.Show("Girilen TC veya telefon bilgileri hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Şifre güncelleme
                SqlCommand sifreGuncelleKomut = new SqlCommand("UPDATE TBLMUSTERİLER SET SIFRE = @yeniSifre WHERE TC = @tc AND TELEFON = @telefon", baglanti);
                sifreGuncelleKomut.Parameters.AddWithValue("@yeniSifre", textYENİ.Text);
                sifreGuncelleKomut.Parameters.AddWithValue("@tc", maskedTC.Text);
                sifreGuncelleKomut.Parameters.AddWithValue("@telefon", maskedTELEFON.Text);

                sifreGuncelleKomut.ExecuteNonQuery();
                MessageBox.Show("Şifre başarıyla güncellenmiştir!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Formu temizleme
                textYENİ.Text = "";
                textSIFRE.Text = "";
                maskedTC.Text = "";
                maskedTELEFON.Text = "";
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

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
          //  musterigiris frm33 = new musterigiris();
          //  frm33.Show();
            this.Hide();
        }

        private void musteri_sifre_forget_Load(object sender, EventArgs e)
        {

        }
    }
    }

