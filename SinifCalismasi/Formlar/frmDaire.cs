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
    public partial class frmDaire : Form
    {
        public frmDaire()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double yaricap;
            yaricap=Convert.ToDouble(txtYaricap.Text);
            Daire daire = new Daire(yaricap);
            lblAlan.Text=daire.AlanHesapla().ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double yaricap;
            yaricap = Convert.ToDouble(txtYaricap.Text);
            Daire daire = new Daire(yaricap);
            lblCevre.Text = daire.CevreHesapla().ToString();
        }

        private void frmDaire_FormClosing(object sender, FormClosingEventArgs e)
        {
            Ana_Form ana_Form = new Ana_Form();
            ana_Form.Show();
        }
    }
}
