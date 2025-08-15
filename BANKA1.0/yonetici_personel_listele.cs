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
    public partial class yonetici_personel_listele : Form
    {
        public yonetici_personel_listele()
        {
            InitializeComponent();
        }

        private void yonetici_personel_listele_Load(object sender, EventArgs e)
        {
            // TODO: Bu kod satırı 'bANKADataSet1.TBLPERSONELLER' tablosuna veri yükler. Bunu gerektiği şekilde taşıyabilir, veya kaldırabilirsiniz.
            this.tBLPERSONELLERTableAdapter.Fill(this.bANKADataSet1.TBLPERSONELLER);

        }
    }
}
