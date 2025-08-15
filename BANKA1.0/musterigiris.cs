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
    public partial class musterigiris : Form
    {
        public musterigiris()
        {
            InitializeComponent();
            this.ControlBox = false; // Çarpı işaretini kaldırır
            this.FormBorderStyle = FormBorderStyle.FixedSingle; // Çerçeveyi sabit bırakır
        }
        SqlConnection baglantı = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True");
        private void girisYap_musteri_Click(object sender, EventArgs e)
        {
            baglantı.Open();
            SqlCommand komut = new SqlCommand("Select * From TBLMUSTERİLER where HESAPNO=@p1 and SIFRE=@p2", baglantı);
            komut.Parameters.AddWithValue("@p1", kullanıcıAdı_musteri.Text);
            komut.Parameters.AddWithValue("@p2", sifre_musteri.Text);
            SqlDataReader dr = komut.ExecuteReader();
            if (dr.Read())
            {
                musteriEkranı frm = new musteriEkranı();
                frm.Show();
                this.Hide();
                // Hesap numarasını global değişkene kaydet
                girenKisiHesapNo = dr["HESAPNO"].ToString();

            }
            else
            {
                MessageBox.Show("Hatalı Kullanıcı Adı ya da Şifre");
            }
            baglantı.Close();

        }


        private void musterigiris_Load(object sender, EventArgs e)
        {

        }
        public static string girenKisiHesapNo;
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Musteri_kayıt frr = new Musteri_kayıt();
            frr.Show();
            this.Hide();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            musteri_sifre_forget fr34 = new musteri_sifre_forget();
            fr34.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            girişEkranı0 yoneticiGirisEkrani = new girişEkranı0();
            yoneticiGirisEkrani.Show();
            this.Hide();
        }
    }
}
