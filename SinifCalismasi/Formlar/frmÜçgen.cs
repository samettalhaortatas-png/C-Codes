using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SinifCalismasi.Classlar;

namespace SinifCalismasi
{
    public partial class frmÜçgen : Form
    {
        public frmÜçgen()
        {
            InitializeComponent();
        }

       

        private void btnAlan_Click(object sender, EventArgs e)
        {
            double k3, yükseklik;
            yükseklik=Convert.ToDouble(txtYukseklik.Text);
            k3=Convert.ToDouble(txtK3.Text);
            Üçgen üçgen = new Üçgen(0,0,k3,yükseklik);
            lblAlan.Text=üçgen.AlanHesapla().ToString();
        }

        private void btnCevre_Click(object sender, EventArgs e)
        {
            double k1, k2, k3;
            k1=Convert.ToDouble(txtK1.Text);
            k2=Convert.ToDouble(txtK2.Text);
            k3 = Convert.ToDouble(txtK3.Text);
            Üçgen üçgen = new Üçgen(k1,k2,k3,0);
            lblCevre.Text = üçgen.CevreHesapla().ToString();
        }

        private void frmÜçgen_FormClosing(object sender, FormClosingEventArgs e)
        {
            Ana_Form ana_Form = new Ana_Form();
            ana_Form.Show();
        }
    }
}
