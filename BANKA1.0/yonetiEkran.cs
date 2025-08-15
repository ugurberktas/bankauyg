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
    public partial class yonetiEkran : Form
    {
        public yonetiEkran()
        {
            InitializeComponent();
        }

        private void barButtonItem10_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            System.Diagnostics.Process.Start("calc.exe");
        }

        private void barButtonItem11_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            yonetiEkran yg = new yonetiEkran();
            yg.Show();
            this.Hide();
        }

        private void gridControl1_Click(object sender, EventArgs e)
        {

        }

        private void ribbonControl1_Click(object sender, EventArgs e)
        {

        }

        private void yonetiEkran_Load(object sender, EventArgs e)
        {

        }
        yöneticiNot fr9;
        private void barButtonItem12_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if(fr9==null)
            {
                fr9 = new yöneticiNot();
                fr9.MdiParent = this;
                fr9.Show();
            }
        }
        yonetici_personel_ekle fr7;
        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr7 == null)
            {
                fr7 = new yonetici_personel_ekle();
                fr7.MdiParent = this;
                fr7.Show();
            }
        }
        yonetici_personel_sil fr10;
        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr10 == null)
            {
                fr10 = new yonetici_personel_sil();
                fr10.MdiParent = this;
                fr10.Show();
            }
        }
       
       

        yonetici_ayarlar fr13;
        private void barButtonItem26_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr13 == null)
            {
                fr13 = new yonetici_ayarlar();
                fr13.MdiParent = this;
                fr13.Show();
            }
        }
        girişEkranı0 fr19;
        private void barButtonItem28_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr19 == null || fr19.IsDisposed) // Eğer fr16 oluşturulmamış ya da kapatılmışsa
            {
                fr19 = new girişEkranı0();
            }
            fr19.Show(); // Giriş ekranını göster
            this.Hide(); // Şu anki ekranı gizle
        }
        yoneticiKASA fr11;
        private void barButtonItem33_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr11 == null)
            {
                fr11 = new yoneticiKASA();
                fr11.MdiParent = this;
                fr11.Show();
            }

        }
        yonetici_personel_listele fr12;
        private void barButtonItem37_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr12 == null)
            {
                fr12 = new yonetici_personel_listele();
                fr12.MdiParent = this;
                fr12.Show();
            }
        }
        yonetici_personel_güncelle fr22;
        private void barButtonItem5_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr22 == null)
            {
                fr22 = new yonetici_personel_güncelle();
                fr22.MdiParent = this;
                fr22.Show();
            }
        }
        yonetici_sifre_degistir fr23;
        private void barButtonItem29_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr23 == null)
            {
                fr23 = new yonetici_sifre_degistir();
                fr23.MdiParent = this;
                fr23.Show();
            }
        }
        yonetici_ayarlar_kasaislemleri fr24;
        private void barButtonItem30_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr24 == null)
            {
                fr24 = new yonetici_ayarlar_kasaislemleri();
                fr24.MdiParent = this;
                fr24.Show();
            }
        }
        yoneticiSubeler fr25;
        private void barButtonItem34_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

            if (fr25 == null)
            {
                fr25 = new yoneticiSubeler();
                fr25.MdiParent = this;
                fr25.Show();
            }
        }
        yonetici_sube_sil fr26;
        private void barButtonItem35_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr26 == null)
            {
                fr26 = new yonetici_sube_sil();
                fr26.MdiParent = this;
                fr26.Show();
            }
        }
        yonetici_sube_listele fr27;
        private void barButtonItem36_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr27 == null)
            {
                fr27 = new yonetici_sube_listele();
                fr27.MdiParent = this;
                fr27.Show();
            }
        }
        yonetici_rapor fr28;
        private void barButtonItem32_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr28 == null)
            {
                fr28 = new yonetici_rapor();
                fr28.MdiParent = this;
                fr28.Show();
            }
        }
        yonetici_mesaj fr29;
        private void barButtonItem31_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr29 == null)
            {
                fr29 = new yonetici_mesaj();
                fr29.MdiParent = this;
                fr29.Show();
            }
        }
    }
    }

