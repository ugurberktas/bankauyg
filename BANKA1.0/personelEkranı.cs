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
    public partial class personelEkranı : Form
    {
        public personelEkranı()
        {
            InitializeComponent();
          //  this.IsMdiContainer = true; // Bu formun bir MDI Parent olduğunu belirt
        }
      /*  mdi fr2;
        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if(fr2==null)
            {
                fr2 = new mdi();
                fr2.MdiParent = this;
                fr2.Show();
            }
        }*/

      

        private void barButtonItem9_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            System.Diagnostics.Process.Start("calc.exe");
        }
        personel_musteri_sil fr3;
        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr3 == null)
            {
                fr3 = new personel_musteri_sil();
                fr3.MdiParent = this;
                fr3.Show();
            }
        }
        personel_musteri_guncelle fr4;
        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr4 == null)
            {
                fr4 = new personel_musteri_guncelle();
                fr4.MdiParent = this;
                fr4.Show();
            }
        }
       personel_musteri_listele fr5;
        private void barButtonItem6_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr5 == null)
            {
                fr5 = new  personel_musteri_listele();
                fr5.MdiParent = this;
                fr5.Show();
            }
        }
        PersonelGünSonu fr6;
        private void barButtonItem8_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr6 == null)
            {
                fr6 = new PersonelGünSonu();
                fr6.MdiParent = this;
                fr6.Show();
            }
        }
        personelAyarlar fr7;
        private void barButtonItem10_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr7 == null)
            {
                fr7 = new personelAyarlar();
                fr7.MdiParent = this;
                fr7.Show();
            }
        }

        private void barButtonItem14_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            personelEkranı fr = new personelEkranı();
            fr.Show();
            this.Hide();
           
        }

        private void ribbonControl1_Click(object sender, EventArgs e)
        {

        }
        girişEkranı0 fr18;
        private void barButtonItem15_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr18 == null || fr18.IsDisposed) // Eğer fr16 oluşturulmamış ya da kapatılmışsa
            {
                fr18 = new girişEkranı0();
            }
            fr18.Show(); // Giriş ekranını göster
            this.Hide(); // Şu anki ekranı gizle
        }
        personel_musteri_ekle frm2;
        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (frm2 == null)
            {
                frm2 = new personel_musteri_ekle();
                frm2.MdiParent = this;
                frm2.Show();
            }
        }
        girişEkranı0 fr19;
        private void barButtonItem22_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fr19 == null || fr19.IsDisposed) // Eğer fr16 oluşturulmamış ya da kapatılmışsa
            {
                fr19 = new girişEkranı0();
            }
            fr19.Show(); // Giriş ekranını göster
            this.Hide(); // Şu anki ekranı gizle
        }

        private void personelEkranı_Load(object sender, EventArgs e)
        {

        }
        PersonelGünSonu frm22;
        private void barButtonItem21_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (frm22 == null)
            {
                frm22 = new PersonelGünSonu();
                frm22.MdiParent = this;
                frm22.Show();
            }
        }
        personel_ayarlar_sifre_degistir frm23;
        private void barButtonItem23_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (frm23== null)
            {
                frm23 = new personel_ayarlar_sifre_degistir();
                frm23.MdiParent = this;
                frm23.Show();
            }
        }
        personel_ayarlar_izin frm24;
        private void barButtonItem25_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (frm24 == null)
            {
                frm24 = new personel_ayarlar_izin();
                frm24.MdiParent = this;
                frm24.Show();
            }
        }
        personel_ayarlar_hesapsil frm25;
        private void barButtonItem24_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (frm25 == null)
            {
                frm25 = new personel_ayarlar_hesapsil();
                frm25.MdiParent = this;
                frm25.Show();
            }
        }
        personel_musteri_para__cek frm26;
        private void barButtonItem29_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (frm26 == null)
            {
                frm26 = new personel_musteri_para__cek();
                frm26.MdiParent = this;
                frm26.Show();
            }
        }
        personel_musteri_para_yatır frm27;
        private void barButtonItem28_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (frm27 == null)
            {
                frm27 = new personel_musteri_para_yatır();
                frm27.MdiParent = this;
                frm27.Show();
            }
        }
        personel_mesaj frm28;
        private void barButtonItem30_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (frm28 == null)
            {
                frm28 = new personel_mesaj();
                frm28.MdiParent = this;
                frm28.Show();
            }
        }
    }
}
