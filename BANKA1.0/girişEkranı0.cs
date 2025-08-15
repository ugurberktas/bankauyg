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
    public partial class girişEkranı0 : Form
    {
        public girişEkranı0()
        {
            InitializeComponent();
          

        }
        void kaldır()
        {
           // this.ControlBox = false; // Çarpı işaretini kaldırır
           //  this.FormBorderStyle = FormBorderStyle.FixedSingle; // Çerçeveyi sabit bırakır
        }
        private void textEdit1_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void pictureEdit1_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
           

            // Yönetici Giriş ekranını aç
            yöneticigiriss yoneticiGirisEkrani = new yöneticigiriss();
            yoneticiGirisEkrani.Show();
            this.Hide();
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            personelGiris personelgiris = new personelGiris();
            personelgiris.Show();
            this.Hide();
            Hide();
        }

        private void simpleButton3_Click(object sender, EventArgs e)
        {
            musterigiris musteriGiris = new musterigiris();
            musteriGiris.Show();
            this.Hide();

        }
        private void Form1_Load(object sender, EventArgs e)
        {
           
        }

        private void girişEkranı0_Load(object sender, EventArgs e)
        {

        }

        private void simpleButton4_Click(object sender, EventArgs e)
        {

            
                SendKeys.Send("%{F4}"); // % işareti "Alt" tuşunu temsil eder.
            


        }
    }
}
