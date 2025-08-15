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
    public partial class yonetici_sube_listele : Form
    {
        public yonetici_sube_listele()
        {
            InitializeComponent();
        }

        private void yonetici_sube_listele_Load(object sender, EventArgs e)
        {
            // TODO: Bu kod satırı 'bANKADataSet2.TBLSUBELER' tablosuna veri yükler. Bunu gerektiği şekilde taşıyabilir, veya kaldırabilirsiniz.
            this.tBLSUBELERTableAdapter.Fill(this.bANKADataSet2.TBLSUBELER);

        }

        private void gridControl1_Click(object sender, EventArgs e)
        {

        }
    }
}
