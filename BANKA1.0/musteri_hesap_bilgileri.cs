using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BANKA1._0
{
    public partial class musteri_hesap_bilgileri : Form
    {
        public musteri_hesap_bilgileri()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True");

        private void musteri_hesap_bilgileri_Load(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();

                // Sorgu
                SqlCommand komut = new SqlCommand("SELECT AD, SOYAD, TC, TELEFON, HESAPNO, İBANNO, BAKİYE FROM TBLMUSTERİLER WHERE HESAPNO = @hesapNo", baglanti);
                komut.Parameters.AddWithValue("@hesapNo", musterigiris.girenKisiHesapNo); // Parametreyi ekle

                SqlDataReader dr = komut.ExecuteReader();

                if (dr.Read())
                {
                    AD.Text = dr["AD"].ToString();
                    SOYAD.Text = dr["SOYAD"].ToString();
                    TC.Text = dr["TC"].ToString();
                    TELEFON.Text = FormatPhoneNumber(dr["TELEFON"].ToString());
                    HESAP.Text = dr["HESAPNO"].ToString();
                    İBAN.Text = dr["İBANNO"].ToString();
                    BAKİYE.Text = $"{Convert.ToDecimal(dr["BAKİYE"]):C}"; // Para formatı
                }
                else
                {
                    MessageBox.Show("Hesap bilgileri bulunamadı.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Bir hata oluştu: {ex.Message}");
            }
            finally
            {
                baglanti.Close();
            }
        }

        private string FormatPhoneNumber(string phoneNumber)
        {
            // Telefon numarasını formatlamak için güvenli bir yöntem
            if (!string.IsNullOrEmpty(phoneNumber) && phoneNumber.Length == 10)
            {
                return $"+90 ({phoneNumber.Substring(0, 3)}) {phoneNumber.Substring(3, 3)} {phoneNumber.Substring(6, 2)} {phoneNumber.Substring(8, 2)}";
            }
            return phoneNumber; // Formatlanamayan numarayı olduğu gibi döndür
        }
    }
}
