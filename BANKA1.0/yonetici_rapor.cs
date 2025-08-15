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
    public partial class yonetici_rapor : Form
    {
        public yonetici_rapor()
        {
            InitializeComponent();
        }

        private void yonetici_rapor_Load(object sender, EventArgs e)
        {
            // TODO: Bu kod satırı 'bANKADataSet6.TBLZRAPORU' tablosuna veri yükler. Bunu gerektiği şekilde taşıyabilir, veya kaldırabilirsiniz.
            this.tBLZRAPORUTableAdapter.Fill(this.bANKADataSet6.TBLZRAPORU);
            // TODO: Bu kod satırı 'bANKADataSet5.TBLZRAPORU' tablosuna veri yükler. Bunu gerektiği şekilde taşıyabilir, veya kaldırabilirsiniz.
            // this.tBLZRAPORUTableAdapter.Fill(this.bANKADataSet5.TBLZRAPORU);
            // TODO: Bu kod satırı 'bANKADataSet4.TBLPERSONELİZİN' tablosuna veri yükler. Bunu gerektiği şekilde taşıyabilir, veya kaldırabilirsiniz.
            //  this.tBLPERSONELİZİNTableAdapter.Fill(this.bANKADataSet4.TBLPERSONELİZİN);

        }

        private void gridControl1_Click(object sender, EventArgs e)
        {

        }
    }
}