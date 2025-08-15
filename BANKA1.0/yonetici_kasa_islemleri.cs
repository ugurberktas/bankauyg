using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BANKA1._0
{
    public partial class yonetici_kasa_islemleri : Form
    {
        public yonetici_kasa_islemleri()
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
        // SQL bağlantısı
        SqlConnection baglanti = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True");

        private decimal oncekiToplamPara = 0;
        private decimal oncekiKar = 0;

        private void yonetici_kasa_islemleri_Load(object sender, EventArgs e)
        {
            // Timer ayarları
            timer1.Interval = 5000; // 5 saniyede bir güncelleme
            timer1.Enabled = true;
            timer1.Tick += new EventHandler(timer1_Tick);

            // İlk yüklemede verileri getir
            VerileriGuncelle();
        }

        private async void VerileriGuncelle()
        {
            try
            {
                // Bağlantı açık mı kontrol et
                if (baglanti.State == System.Data.ConnectionState.Closed)
                {
                    baglanti.Open();
                }

                SqlCommand kasaKomut = new SqlCommand("SELECT toplam_para, kar FROM TBLKASA", baglanti);
                SqlDataReader dr = kasaKomut.ExecuteReader();

                if (dr.Read())
                {
                    decimal yeniToplamPara = Convert.ToDecimal(dr["toplam_para"]);
                    decimal yeniKar = Convert.ToDecimal(dr["kar"]);

                    // Animasyon ve renk değişimi
                    await AnimasyonluDegerGuncelle(labelTOPLAM, oncekiToplamPara, yeniToplamPara);
                    await AnimasyonluDegerGuncelle(labelKAR, oncekiKar, yeniKar);

                    // Yeni değerleri kaydet
                    oncekiToplamPara = yeniToplamPara;
                    oncekiKar = yeniKar;
                }
                else
                {
                    await AnimasyonluDegerGuncelle(labelTOPLAM, 0, 0);
                    await AnimasyonluDegerGuncelle(labelKAR, 0, 0);
                }

                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler güncellenirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (baglanti.State == System.Data.ConnectionState.Open)
                {
                    baglanti.Close();
                }
            }
        }

        private async Task AnimasyonluDegerGuncelle(Label label, decimal eskiDeger, decimal yeniDeger)
        {
            // Değer farkı
            decimal fark = yeniDeger - eskiDeger;

            // Animasyon başlangıcı
            for (decimal i = eskiDeger; i <= yeniDeger; i += Math.Max(fark / 50, 1))
            {
                label.Text = $"{Math.Round(i, 2)} TL";
                await Task.Delay(30); // Animasyon hızı
            }

            // Final değerini göster
            label.Text = $"{yeniDeger} TL";

            // Renk değişimi
            if (fark > 0)
            {
                label.ForeColor = Color.Red; // Artış varsa kırmızı
            }
            else
            {
                label.ForeColor = Color.Black; // Değişiklik yoksa siyah
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // Timer her çalıştığında verileri güncelle
            VerileriGuncelle();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
