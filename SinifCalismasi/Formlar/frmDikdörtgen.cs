using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SinifCalismasi
{
    public partial class frmDikdörtgen : Form
    {
        public frmDikdörtgen()
        {
            InitializeComponent();
        }

        private void btnAlan_Click(object sender, EventArgs e)
        {
            double uzunkenar, kısakenar;
            uzunkenar = Convert.ToDouble(txtUzunKenar.Text);
            kısakenar = Convert.ToDouble(txtKısaKenar.Text);
            Dikdörtgen dikdörtgen = new Dikdörtgen(uzunkenar,kısakenar);
            lblAlan.Text= dikdörtgen.AlanHesapla().ToString();
            
        }

        private void btnCevre_Click(object sender, EventArgs e)
        {
            double uzunkenar, kısakenar;
            uzunkenar = Convert.ToDouble(txtUzunKenar.Text);
            kısakenar = Convert.ToDouble(txtKısaKenar.Text);
            Dikdörtgen dikdörtgen = new Dikdörtgen(uzunkenar, kısakenar);
            lblCevre.Text = dikdörtgen.CevreHesapla().ToString();
        }

        private void frmDikdörtgen_FormClosed(object sender, FormClosedEventArgs e)
        {
            Ana_Form ana_Form = new Ana_Form();
            ana_Form.Show();
        }
    }
}
