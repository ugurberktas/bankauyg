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
    public partial class yonetici_personel_güncelle : Form
    {
        public yonetici_personel_güncelle()
        {
            InitializeComponent();
        }
        SqlConnection baglantii = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True");
        private void bilgilerigetir_Click(object sender, EventArgs e)
        {
            // Kullanıcı adına göre veritabanından bilgileri çekme
            try
            {
                baglantii.Open();
                SqlCommand getir = new SqlCommand("SELECT AD, SOYAD, TC, TELEFON, SIFRE, EPOSTA, ADRES FROM TBLPERSONELLER WHERE KULLANICIAD = @kullaniciad", baglantii);
                getir.Parameters.AddWithValue("@kullaniciad", textKULLANICIADI.Text);

                SqlDataReader dr = getir.ExecuteReader();

                if (dr.Read())
                {
                    textAD.Text = dr["AD"].ToString();
                    textSOYAD.Text = dr["SOYAD"].ToString();
                    maskedTC.Text = dr["TC"].ToString();
                    maskedTELEFON.Text = dr["TELEFON"].ToString();
                    textSIFRE.Text = dr["SIFRE"].ToString();
                    textEPOSTA.Text = dr["EPOSTA"].ToString();
                    textADRES.Text = dr["ADRES"].ToString();
                }
                else
                {
                    MessageBox.Show("Kullanıcı bulunamadı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                baglantii.Close();
            }
        }

        private void güncelle_Click(object sender, EventArgs e)
        {
            // Kullanıcı bilgilerini güncelleme
            try
            {
                baglantii.Open();
                SqlCommand guncelle = new SqlCommand("UPDATE TBLPERSONELLER SET AD = @a1, SOYAD = @a2, TC = @a3, TELEFON = @a4, SIFRE = @a6, EPOSTA = @a7, ADRES = @a8 WHERE KULLANICIAD = @a5", baglantii);
                guncelle.Parameters.AddWithValue("@a1", textAD.Text);
                guncelle.Parameters.AddWithValue("@a2", textSOYAD.Text);
                guncelle.Parameters.AddWithValue("@a3", maskedTC.Text);
                guncelle.Parameters.AddWithValue("@a4", maskedTELEFON.Text);
                guncelle.Parameters.AddWithValue("@a5", textKULLANICIADI.Text);
                guncelle.Parameters.AddWithValue("@a6", textSIFRE.Text);
                guncelle.Parameters.AddWithValue("@a7", textEPOSTA.Text);
                guncelle.Parameters.AddWithValue("@a8", textADRES.Text);

                int sonuc = guncelle.ExecuteNonQuery();
                if (sonuc > 0)
                {
                    MessageBox.Show("Bilgiler başarıyla güncellendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Güncelleme başarısız oldu. Kullanıcı adı bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                baglantii.Close();
            }
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
          
                textAD.Text = "";
                textSOYAD.Text = "";
                maskedTC.Text = "";
                maskedTELEFON.Text = "";
                textKULLANICIADI.Text = "";
                textSIFRE.Text = "";
                textEPOSTA.Text = "";
                textADRES.Text = "";
            

        }

        private void yonetici_personel_güncelle_Load(object sender, EventArgs e)
        {

        }
    }
}

      


        
