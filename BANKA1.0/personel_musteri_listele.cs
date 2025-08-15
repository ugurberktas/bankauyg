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
    public partial class personel_musteri_listele : Form
    {
        public personel_musteri_listele()
        {
            InitializeComponent();
        }

        private void personel_musteri_listele_Load(object sender, EventArgs e)
        {
            // TODO: Bu kod satırı 'bANKADataSet7.TBLMUSTERİLER' tablosuna veri yükler. Bunu gerektiği şekilde taşıyabilir, veya kaldırabilirsiniz.
            this.tBLMUSTERİLERTableAdapter1.Fill(this.bANKADataSet7.TBLMUSTERİLER);
            // TODO: Bu kod satırı 'bANKADataSet.TBLMUSTERİLER' tablosuna veri yükler. Bunu gerektiği şekilde taşıyabilir, veya kaldırabilirsiniz.
            this.tBLMUSTERİLERTableAdapter.Fill(this.bANKADataSet.TBLMUSTERİLER);

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
