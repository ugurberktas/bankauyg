using System;
using System.Windows.Forms;
using System.Xml;

namespace BANKA1._0
{
    public partial class musteri_doviz_islem : Form
    {
        public musteri_doviz_islem()
        {
            InitializeComponent();
        }

        private void musteri_doviz_islem_Load(object sender, EventArgs e)
        {
            // Form yüklendiğinde döviz kurlarını yükle
        
        }

        private void webBrowser1_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
        {
            // Sayfa tamamen yüklendiğinde bu olay tetiklenir
            MessageBox.Show("Döviz kurları başarıyla yüklendi!");
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            try
            {
                // TCMB'nin XML döviz kuru verilerini al
                XmlDocument xml = new XmlDocument();
                xml.Load("https://www.tcmb.gov.tr/kurlar/today.xml");

                // Örneğin, USD/TRY Satış Kuru
                string dolar = xml.SelectSingleNode("Tarih_Date/Currency[@Kod='USD']/BanknoteSelling").InnerText;
                string euro = xml.SelectSingleNode("Tarih_Date/Currency[@Kod='EUR']/BanknoteSelling").InnerText;

                // Mesaj kutusunda göster
                MessageBox.Show($"USD/TRY Satış Kuru: {dolar}\nEUR/TRY Satış Kuru: {euro}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Döviz kurlarını alırken bir hata oluştu: " + ex.Message);
            }
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            try
            {
                // Altın fiyatlarını API'den çek (örnek: sabit değerler kullanılmıştır)
                string gramAltin = "3.063,13 TL";
                string ceyrekAltin = "4.993,65 TL";
                string yarimAltin = "9.989,55 TL";
                string tamAltin = "18.916,70 TL";

                // Mesaj kutusunda göster
                MessageBox.Show($"Gram Altın: {gramAltin}\nÇeyrek Altın: {ceyrekAltin}\nYarım Altın: {yarimAltin}\nTam Altın: {tamAltin}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Altın fiyatlarını alırken bir hata oluştu: " + ex.Message);
            }
        }

        private void simpleButton4_Click(object sender, EventArgs e)
        {
            try
            {
                // Bitcoin fiyatlarını bir API'den çek (örnek değerler)
                string bitcoin = "1 BTC = 817.534 TL";

                MessageBox.Show($"Bitcoin Fiyatı: {bitcoin}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bitcoin fiyatlarını alırken bir hata oluştu: " + ex.Message);
            }
        }

        private void simpleButton3_Click(object sender, EventArgs e)
        {
            try
            {
                // Sabit değerlerle örnek
                string mevduatFaizi = "%3.5";
                string repoOrani = "%2.0";

                MessageBox.Show($"Mevduat Faizi: {mevduatFaizi}\nRepo Oranı: {repoOrani}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Faiz ve Repo oranlarını alırken bir hata oluştu: " + ex.Message);
            }
        }

        private void simpleButton5_Click(object sender, EventArgs e)
        {
            try
            {
                // Sabit değerlerle örnek
                string bist100 = "BIST 100: 5.530 Puan";

                MessageBox.Show($"Borsa İstanbul: {bist100}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("BIST verilerini alırken bir hata oluştu: " + ex.Message);
            }
        }
    }
    }

