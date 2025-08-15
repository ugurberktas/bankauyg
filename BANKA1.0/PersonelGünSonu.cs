using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Data.SqlClient;
namespace BANKA1._0
{
    public partial class PersonelGünSonu : Form
    {
        public PersonelGünSonu()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True");

        private void PersonelGünSonu_Load(object sender, EventArgs e)
        {

        }

        private void labelControl3_Click(object sender, EventArgs e)
        {

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void simpleButton4_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();

           /* OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "PDF Files|*.pdf";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string dosyaYolu = openFileDialog.FileName;
                MessageBox.Show("Seçilen dosya: " + dosyaYolu);

                // Hedef klasörü kontrol et ve gerekirse oluştur
              

                

               

                try
                {
                    
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya yüklenirken bir hata oluştu: " + ex.Message);
                }
            }*/







        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textKULLANICI.Text))
            {
                MessageBox.Show("Lütfen kullanıcı adınızı yazınız", "Eksik kullanıcı adı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(textAD.Text) || string.IsNullOrWhiteSpace(textKULLANICI.Text) ||
                string.IsNullOrWhiteSpace(maskedTARİH.Text) || string.IsNullOrWhiteSpace(richRAPOR.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DateTime tarih;
                if (!DateTime.TryParse(maskedTARİH.Text, out tarih))
                {
                    MessageBox.Show("Geçerli bir tarih giriniz!", "Hatalı Tarih", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                baglanti.Open();
                SqlCommand komut = new SqlCommand("INSERT INTO TBLZRAPORU (AD_SOYAD, KULLANICI_ADI, TARİH, Z_RAPOR) VALUES (@p1, @p2, @p3, @p4)", baglanti);
                komut.Parameters.AddWithValue("@p1", textAD.Text);
                komut.Parameters.AddWithValue("@p2", textKULLANICI.Text);
                komut.Parameters.Add("@p3", SqlDbType.Date).Value = tarih;
                komut.Parameters.AddWithValue("@p4", richRAPOR.Text);

                komut.ExecuteNonQuery();
                MessageBox.Show("Kayıt başarılı bir şekilde oluşturulmuştur", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void FormuTemizle()
        {
            // Tüm alanları temizle
            textAD.Text = "";
            textKULLANICI.Text = "";
            maskedTARİH.Text = "";
            richRAPOR.Text = "";
            
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }
    }
}

