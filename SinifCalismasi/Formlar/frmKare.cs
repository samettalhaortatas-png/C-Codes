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
    public partial class frmKare : Form
    {
        public frmKare()
        {
            InitializeComponent();
        }

        private void btnAlan_Click(object sender, EventArgs e)
        {
            double kenar=Convert.ToDouble(txtKenar.Text);
            Kare kare = new Kare(kenar);
            lblAlan.Text=kare.AlanHesapla().ToString();
            
        }

        private void btnCevre_Click(object sender, EventArgs e)
        {
            double kenar = Convert.ToDouble(txtKenar.Text);
            Kare kare = new Kare(kenar);
            lblCevre.Text = kare.CevreHesapla().ToString();
        }

        private void frmKare_FormClosing(object sender, FormClosingEventArgs e)
        {
            Ana_Form ana_Form = new Ana_Form();
            ana_Form.Show();
        }
    }
}
