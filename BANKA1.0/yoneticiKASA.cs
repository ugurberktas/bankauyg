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
    public partial class yoneticiKASA : Form
    {
        public yoneticiKASA()
        {
            InitializeComponent();
        }
        SqlConnection baglantı = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True");
        private void labelControl1_Click(object sender, EventArgs e)
        {

        }

            private void simpleButton1_Click(object sender, EventArgs e)
            {
            try
            {
                using (SqlConnection baglantı = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True"))
                {
                    baglantı.Open();
                    SqlCommand komut = new SqlCommand("Select * From TBLKASA where şifre=@p1", baglantı);
                    komut.Parameters.AddWithValue("@p1", textEdit2.Text);

                    SqlDataReader dr = komut.ExecuteReader();
                    if (dr.Read())
                    {
                        // Open the new form when the password is correct
                        yonetici_kasa_islemleri form = new yonetici_kasa_islemleri();
                        form.Show(); // You can also use form.ShowDialog() if you want the form to be modal
                        //this.Hide(); // Optionally hide the current form
                    }
                    else
                    {
                        MessageBox.Show("Hatalı Şifre");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Bir hata oluştu: {ex.Message}");
            }
        }

      
    }
    }
    

