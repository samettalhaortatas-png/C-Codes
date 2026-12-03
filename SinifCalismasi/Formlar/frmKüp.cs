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

namespace SinifCalismasi.Formlar
{
    public partial class frmKüp : Form
    {
        public frmKüp()
        {
            InitializeComponent();
        }
        private void frmKüp_FormClosing(object sender, FormClosingEventArgs e)
        {
            Ana_Form ana_Form = new Ana_Form();
            ana_Form.Show();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnAlan_Click(object sender, EventArgs e)
        {
            double ayrıt;
            ayrıt = Convert.ToDouble(txtAyrıt.Text);
            Küp küp = new Küp(ayrıt);
            lblAlan.Text = küp.AlanHesapla().ToString();
        }

        private void btnCevre_Click(object sender, EventArgs e)
        {
            double ayrıt;
            ayrıt = Convert.ToDouble(txtAyrıt.Text);
            Küp küp = new Küp(ayrıt);
            lblCevre.Text = küp.CevreHesapla().ToString();
        }

        private void btnHacim_Click(object sender, EventArgs e)
        {
            double ayrıt;
            ayrıt = Convert.ToDouble(txtAyrıt.Text);
            Küp küp = new Küp(ayrıt);
            lblHacim.Text = küp.HacimHesapla().ToString();
        }
    }
}
