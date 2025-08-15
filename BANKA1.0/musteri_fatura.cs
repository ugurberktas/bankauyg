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
    public partial class musteri_fatura : Form
    {
        public musteri_fatura()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True");
        private void ÖDEME_Click(object sender, EventArgs e)
        {
            if (maskedABONE.Text.Length != 6)
            {
                MessageBox.Show("Abone numarası 6 haneli olmalıdır.");
                return;
            }

            baglanti.Open();

            SqlCommand komut = new SqlCommand("SELECT FİYAT FROM TBLFATURA WHERE ABONENO = @aboneNo", baglanti);
            komut.Parameters.AddWithValue("@aboneNo", maskedABONE.Text);

            SqlDataReader dr = komut.ExecuteReader();

            if (dr.Read())
            {
                decimal faturaTutari = Convert.ToDecimal(dr["FİYAT"]);
                dr.Close();

                decimal hizmetBedeli = 2.44m;
                decimal toplamTutar = faturaTutari + hizmetBedeli;

                DialogResult result = MessageBox.Show($"Fatura tutarı: {faturaTutari:C}\nHizmet bedeli: {hizmetBedeli:C}\nToplam: {toplamTutar:C}\nBu işlem karşılığında bankamız tarafından {hizmetBedeli:C} kesilecektir. Devam etmek istiyor musunuz?", "Fatura Ödeme", MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    SqlCommand bakiyeKomut = new SqlCommand("SELECT BAKİYE FROM TBLMUSTERİLER WHERE HESAPNO = @hesapNo", baglanti);
                    bakiyeKomut.Parameters.AddWithValue("@hesapNo", musterigiris.girenKisiHesapNo);

                    decimal bakiye = Convert.ToDecimal(bakiyeKomut.ExecuteScalar());

                    if (bakiye >= toplamTutar)
                    {
                        decimal yeniBakiye = bakiye - toplamTutar;

                        SqlCommand bakiyeGuncelle = new SqlCommand("UPDATE TBLMUSTERİLER SET BAKİYE = @yeniBakiye WHERE HESAPNO = @hesapNo", baglanti);
                        bakiyeGuncelle.Parameters.AddWithValue("@yeniBakiye", yeniBakiye);
                        bakiyeGuncelle.Parameters.AddWithValue("@hesapNo", musterigiris.girenKisiHesapNo);
                        bakiyeGuncelle.ExecuteNonQuery();

                        SqlCommand faturaSil = new SqlCommand("DELETE FROM TBLFATURA WHERE ABONENO = @aboneNo", baglanti);
                        faturaSil.Parameters.AddWithValue("@aboneNo", maskedABONE.Text);
                        faturaSil.ExecuteNonQuery();

                        SqlCommand kasaGuncelle = new SqlCommand("UPDATE TBLKASA SET kar= kar + @hizmetBedeli", baglanti);
                        kasaGuncelle.Parameters.AddWithValue("@hizmetBedeli", hizmetBedeli);
                        kasaGuncelle.ExecuteNonQuery();

                        SqlCommand kasaParaGuncelle = new SqlCommand("UPDATE TBLKASA SET toplam_para = toplam_para- @faturaTutari", baglanti);
                        kasaParaGuncelle.Parameters.AddWithValue("@faturaTutari", faturaTutari);
                        kasaParaGuncelle.ExecuteNonQuery();

                        MessageBox.Show($"Fatura ödendi. Yeni bakiyeniz: {yeniBakiye:C}");
                    }
                    else
                    {
                        MessageBox.Show("Bakiyeniz yetersiz. Lütfen yükleme yapınız.");
                    }
                }
            }
            else
            {
                MessageBox.Show("Girilen abone numarasına ait bir fatura bulunamadı.");
            }

            baglanti.Close();
        }

        private void musteri_fatura_ödeme_Load(object sender, EventArgs e)
        {

        }

        private void musteri_fatura_Load(object sender, EventArgs e)
        {

        }
    }

    /* private void FaturaOdeme_Load(object sender, EventArgs e)
         {
             // Form yüklendiğinde yapılacaklar (gerekirse ekleyebilirsiniz)
         }*/
}
        
