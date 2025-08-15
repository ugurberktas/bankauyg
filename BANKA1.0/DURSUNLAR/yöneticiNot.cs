using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BANKA1._0
{
    public partial class yöneticiNot : Form
    {
        public yöneticiNot()
        {
            InitializeComponent();
        }

        SqlConnection baglantı = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True");

        void listele()
        {
            DataTable dt = new DataTable();

            // SqlDataAdapter'ı doğru şekilde bağlantı nesnesi ile oluştur
            SqlDataAdapter da = new SqlDataAdapter("Select * from TBL_NOTLAR", baglantı);

            // Veriyi al
            da.Fill(dt);

            // GridControl'a veri kaynağını atayın
            gridControl1.DataSource = dt;
        }

        private void yöneticiNot_Load(object sender, EventArgs e)
        {
            listele();
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            // Veritabanı bağlantısını açıyoruz
            if (baglantı.State != ConnectionState.Open)
            {
                baglantı.Open();
            }

            // Insert komutunu hazırlıyoruz
            SqlCommand komut = new SqlCommand("insert into TBL_NOTLAR (TARİH,BASLIK,HİTAP, DETAY) values (@p1, @p2, @p3, @p4)", baglantı);

            // Parametreleri ekliyoruz
            komut.Parameters.AddWithValue("@p1", maskedTextBox1.Text); // MaskedTextBox'ın Text özelliğini kullan
            komut.Parameters.AddWithValue("@p2", textEdit2.Text);      // TextEdit'in Text özelliğini kullan
            komut.Parameters.AddWithValue("@p3", textEdit3.Text);      // TextEdit'in Text özelliğini kullan
            komut.Parameters.AddWithValue("@p4", richTextBox1.Text);  // RichTextBox'ın Text özelliğini kullan

            // SQL komutunu çalıştırıyoruz
            komut.ExecuteNonQuery();

            // Bağlantıyı kapatıyoruz
            baglantı.Close();

            // Listeyi güncelliyoruz
            listele();

            // Kullanıcıya bilgi veriyoruz
            MessageBox.Show("NOT BİLGİSİ SİSTEME EKLENDİ");
        }
        void temizle()
        {
            textEdit2.Text = "";
            textEdit3.Text = "";
            maskedTextBox1.Text = "";
            richTextBox1.Text = "";
        }
        private void simpleButton4_Click(object sender, EventArgs e)
        {
            temizle();
        }

       /** private void simpleButton2_Click(object sender, EventArgs e)
        {
          
            
                SqlCommand komut = new SqlCommand("Delete From TBL_Notlar Where ID=@p1", bgl.baglanti());
                komut.Parameters.AddWithValue("@p1", ); // Silinecek kaydın ID'sini alıyoruz.
                komut.ExecuteNonQuery(); // Komutu çalıştırıyoruz.
                baglantı().Close(); // Bağlantıyı kapatıyoruz.
                MessageBox.Show("Not sistemden silindi.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); // Kullanıcıyı bilgilendiriyoruz.
                listele(); // Güncel listeyi tekrar yüklüyoruz.
            
        }**/
    }
}
