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
    public partial class yöneticigiriss : Form
    {
        public yöneticigiriss()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None; // Formun kenarlıklarını ve başlık çubuğunu gizler
            this.ControlBox = false; // Pencereyi kapama, minimize ve maximize butonlarını gizler
                                     // Siyah şeridi oluşturmak için bir Panel ekleyelim
                                     // Siyah ince sınır eklemek için formun etrafına çizim yapalım
            this.Paint += new PaintEventHandler(Form_Paint);
        }

        private void Form_Paint(object sender, PaintEventArgs e)
        {
            // Formun etrafına ince bir siyah çizgi çizmek için
            using (Pen p = new Pen(Color.Black, 5)) // 1 piksel kalınlığında siyah çizgi
            {
                e.Graphics.DrawRectangle(p, 0, 0, this.ClientSize.Width - 1, this.ClientSize.Height - 1);
            }
        }
        SqlConnection baglantı = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True");
        private void labelControl1_Click(object sender, EventArgs e)
        {

        }

        private void girisYap_yonetici_Click(object sender, EventArgs e)
        {
            baglantı.Open();
            SqlCommand komut = new SqlCommand("Select * From yonetici_giris where Kullanıcı_adı=@p1 and Sifre=@p2", baglantı);
            komut.Parameters.AddWithValue("@p1", kullanıcıAdı_yonetici.Text);
            komut.Parameters.AddWithValue("@p2", sifre_yonetici.Text);
            SqlDataReader dr = komut.ExecuteReader();
            if (dr.Read())
            {
               yonetiEkran frm = new yonetiEkran();
                frm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Hatalı Kullanıcı Adı ya da Şifre");
            }
            baglantı.Close(); 
        }

        private void yöneticigiriss_Load(object sender, EventArgs e)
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
