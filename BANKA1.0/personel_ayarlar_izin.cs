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
    public partial class personel_ayarlar_izin : Form
    {
        public personel_ayarlar_izin()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=ugur-pc\\sqlexpress02;Initial Catalog=BANKA;Integrated Security=True");

        private void GÖNDER_Click(object sender, EventArgs e)
        {
            string adSoyad = textAD.Text; // Ad-Soyad text box'ı
            DateTime izinBaslangic;
            DateTime izinBitis;

            // Tarihlerin geçerli olup olmadığını kontrol et
            if (!DateTime.TryParse(maskedBASLANGIC.Text, out izinBaslangic) ||
                !DateTime.TryParse(maskedBITIS.Text, out izinBitis))
            {
                MessageBox.Show("Geçerli bir tarih formatı giriniz.");
                return;
            }

            // İzin günlerini hesapla
            int izinGunu = (izinBitis - izinBaslangic).Days + 1; // Başlangıç ve bitiş günü dahil
            if (izinGunu <= 0)
            {
                MessageBox.Show("İzin bitiş tarihi, başlangıç tarihinden sonra olmalıdır.");
                return;
            }

            // Toplam yıllık izin gün sayısı
            int toplamIzin = 20;

            // Kalan izin günlerini hesapla
            int kalanIzin = toplamIzin - izinGunu;

            // Kullanıcıya bilgi göster
            if (kalanIzin < 0)
            {
                MessageBox.Show($"{adSoyad} için {izinGunu} gün izin alınamamaktadır.\nLütfen yöneticinize danışınız!");
            }
            else
            {
                MessageBox.Show($"{adSoyad} için {izinGunu} gün izin alınmıştır.\nKalan izin günleriniz: {kalanIzin}");
            }
        }

        private void textAD_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }

       
       
        

        
    }
    

