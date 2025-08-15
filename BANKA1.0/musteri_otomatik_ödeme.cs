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
    public partial class musteri_otomatik_ödeme : Form
    {
        public musteri_otomatik_ödeme()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True");
        private void TALİMAT_Click(object sender, EventArgs e)
        {
            string faturaTuru = comboFATURA.SelectedItem.ToString(); // Fatura türü ComboBox'tan alınıyor
            string aboneNo = maskedABONE.Text; // Abone numarası TextBox'tan alınıyor

            if (string.IsNullOrWhiteSpace(faturaTuru) || string.IsNullOrWhiteSpace(aboneNo))
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz!");
                return;
            }

            using (SqlConnection baglanti = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True"))
            {
                baglanti.Open();
                SqlCommand kontrolKomut = new SqlCommand(
                    "SELECT COUNT(*) FROM TBLFATURA WHERE ABONENO = @aboneNo ", baglanti);
                kontrolKomut.Parameters.AddWithValue("@aboneNo", aboneNo);
                //kontrolKomut.Parameters.AddWithValue("@faturaTuru", faturaTuru);

                int sonuc = (int)kontrolKomut.ExecuteScalar(); // Sorgudan dönen sonuç

                if (sonuc > 0)
                {
                    MessageBox.Show($"Girdiğiniz {aboneNo} numaralı abone için {faturaTuru} faturasına otomatik ödeme talimatı başarıyla oluşturuldu!");
                }
                else
                {
                    MessageBox.Show("Girilen abone numarası ve fatura türü eşleşmedi. Lütfen bilgilerinizi kontrol ediniz.");
                }
            }
        }
    }
}
