using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SinifCalismasi.Formlar;

namespace SinifCalismasi
{
    public partial class Ana_Form : Form
    {
        public Ana_Form()
        {
            InitializeComponent();
        }

        private void btnDikdortgen_Click(object sender, EventArgs e)
        {
            frmDikdörtgen frmDikdörtgen = new frmDikdörtgen();
            frmDikdörtgen.Show();
            this.Hide();
        }

        private void btnKare_Click(object sender, EventArgs e)
        {
            frmKare frmKare = new frmKare();
            frmKare.Show();
            this.Hide();
        }

        private void btnUcgen_Click(object sender, EventArgs e)
        {
            frmÜçgen frmÜçgen = new frmÜçgen();
            frmÜçgen.Show();
            this.Hide();
        }

        private void btnDaire_Click(object sender, EventArgs e)
        {
            frmDaire frmDaire = new frmDaire();
            frmDaire.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            frmKüp frmKüp = new frmKüp();
            frmKüp.Show();
            this.Hide();
        }
    }
}
