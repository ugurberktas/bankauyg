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
    public partial class personelAyarlar : Form
    {
        public personelAyarlar()
        {
            InitializeComponent();
        }
        girişEkranı0 fr16;
      
        private void simpleButton4_Click(object sender, EventArgs e)
        {
            if (fr16 == null || fr16.IsDisposed) // Eğer fr16 oluşturulmamış ya da kapatılmışsa
            {
                fr16 = new girişEkranı0();
            }
            fr16.Show(); // Giriş ekranını göster
            this.Hide(); // Şu anki ekranı gizle
        }

    }

}


