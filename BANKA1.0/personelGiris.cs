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
    public partial class personelGiris : Form
    {
        public personelGiris()
        {
            InitializeComponent();
        }
        SqlConnection baglantı = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True");
        private void girisYap_personel_Click(object sender, EventArgs e)
        {
            baglantı.Open();
            SqlCommand komut = new SqlCommand("Select * From TBLPERSONELLER where KULLANICIAD=@p1 and SIFRE=@p2", baglantı);
            komut.Parameters.AddWithValue("@p1", kullanıcıAdı_personel.Text);
            komut.Parameters.AddWithValue("@p2", sıfre_personel.Text);
            SqlDataReader dr = komut.ExecuteReader();
            if (dr.Read())
            {
                personelEkranı frm = new personelEkranı();
                frm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Hatalı Kullanıcı Adı ya da Şifre");
            }
            baglantı.Close();

        }

        private void personelGiris_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            girişEkranı0 yoneticiGirisEkrani = new girişEkranı0();
            yoneticiGirisEkrani.Show();
            this.Hide();
        }
    }
    }

