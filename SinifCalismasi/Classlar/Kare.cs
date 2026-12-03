using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SinifCalismasi.Classlar
{
    public class Kare
    {
        private double kenar;
        public Kare(double _kenar)
        {
            this.kenar = _kenar;
        }
        public double AlanHesapla()
        {
            return kenar * kenar;
        }
        public double CevreHesapla()
        {
            return 4 * kenar;
        }
    }
}
