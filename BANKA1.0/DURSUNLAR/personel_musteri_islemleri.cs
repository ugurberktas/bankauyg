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
    public partial class personel_musteri_islemleri : Form
    {
        public personel_musteri_islemleri()
        {
            InitializeComponent();
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            personel_musteri_ekle frm1 = new personel_musteri_ekle();
            frm1.Show();
        }

        private void simpleButton4_Click(object sender, EventArgs e)
        {
            personel_musteri_sil frm1 = new personel_musteri_sil();
            frm1.Show();
        }

        private void simpleButton5_Click(object sender, EventArgs e)
        {
            personel_musteri_guncelle frm1 = new personel_musteri_guncelle();
            frm1.Show();
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            personel_musteri_listele frm1 = new personel_musteri_listele();
            frm1.Show();
        }
    }
}
