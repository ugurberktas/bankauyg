using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BANKA1._0
{
    public partial class musteriEkranı : Form
    {
        public musteriEkranı()
        {
            InitializeComponent();
        }

        private void musteriEkranı_Load(object sender, EventArgs e)
        {

        }

        private void barButtonItem10_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            System.Diagnostics.Process.Start("calc.exe");
        }

        private void barButtonItem12_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }
        musteri_ayarlar fr14;
        private void barButtonItem7_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

            if (fr14 == null)
            {
                fr14 = new musteri_ayarlar();
                fr14.MdiParent = this;
                fr14.Show();
            }
        }
        müsteri_hesap fr20;
        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr20 == null)
            {
                fr20 = new müsteri_hesap();
                fr20.MdiParent = this;
                fr20.Show();
            }
        }
        girişEkranı0 fr16;
        private void barButtonItem8_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr16 == null || fr16.IsDisposed) // Eğer fr16 oluşturulmamış ya da kapatılmışsa
            {
                fr16 = new girişEkranı0();
            }
            fr16.Show(); // Giriş ekranını göster
            this.Hide(); // Şu anki ekranı gizle
        }
        musteri_para_islemleri fr23;
        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr23 == null)
            {
                fr23 = new musteri_para_islemleri();
                fr23.MdiParent = this;
                fr23.Show();
            }
        }
        musteri_doviz fr24;
        private void barButtonItem5_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr24 == null)
            {
                fr24 = new musteri_doviz();
                fr24.MdiParent = this;
                fr24.Show();
            }
        }

        private void barButtonItem11_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            musteriEkranı musteri_ekran = new musteriEkranı();
            musteri_ekran.Show();
            this.Hide();
        }
        girişEkranı0 fr19;
        private void barButtonItem29_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr19 == null || fr19.IsDisposed) // Eğer fr16 oluşturulmamış ya da kapatılmışsa
            {
                fr19 = new girişEkranı0();
            }
            fr19.Show(); // Giriş ekranını göster
            this.Hide(); // Şu anki ekranı gizle
        }

        private void barButtonItem44_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            System.Diagnostics.Process.Start("calc.exe");
        }
        musteri_ayarlar_sifre_değiştir fr25;
        private void barButtonItem30_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr25 == null)
            {
                fr25 = new musteri_ayarlar_sifre_değiştir();
                fr25.MdiParent = this;
                fr25.Show();
            }
        }
        musteri_ayarlar_guncelle fr26;
        private void barButtonItem31_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr26 == null)
            {
                fr26 = new musteri_ayarlar_guncelle();
                fr26.MdiParent = this;
                fr26.Show();
            }
        }
        musteri_ayarlar_hesapsil fr27;
        private void barButtonItem32_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr27 == null)
            {
                fr27 = new musteri_ayarlar_hesapsil();
                fr27.MdiParent = this;
                fr27.Show();
            }
        }
        musteri_doviz_islem fr28;
        private void barButtonItem27_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr28 == null)
            {
                fr28 = new musteri_doviz_islem();
                fr28.MdiParent = this;
                fr28.Show();
           
            }
        }
        musteri_hesap_acma fr29;
        private void barButtonItem15_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr29 == null)
            {
                fr29 = new musteri_hesap_acma();
                fr29.MdiParent = this;
                fr29.Show();

            }
        }
        musteri_havale fr30;
        private void barButtonItem35_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr30 == null)
            {
                fr30 = new musteri_havale();
                fr30.MdiParent = this;
                fr30.Show();

            }
        }
        musteri_hesap_bilgileri fr32;
        private void barButtonItem13_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr32 == null)
            {
                fr32 = new musteri_hesap_bilgileri();
                fr32.MdiParent = this;
                fr32.Show();

            }
        }
        musteri_fatura fr33;
        private void barButtonItem41_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr33 == null)
            {
                fr33 = new musteri_fatura();
                fr33.MdiParent = this;
                fr33.Show();

            }
        }
        musteri_otomatik_ödeme fr34;
        private void barButtonItem42_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr34 == null)
            {
                fr34 = new musteri_otomatik_ödeme();
                fr34.MdiParent = this;
                fr34.Show();

            }
        }
    }
}
