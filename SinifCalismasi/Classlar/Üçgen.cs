using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SinifCalismasi.Classlar
{
    public class Üçgen
    {
        private double k1, k2, k3 , yükseklik;
        public Üçgen(double _k1, double _k2, double _k3, double _yükseklik)
        {
            this.k1 = _k1;
            this.k2 = _k2;
            this.k3 = _k3;
            this.yükseklik = _yükseklik;
        }
        public double AlanHesapla()
        {
            return (k3 * yükseklik) / 2;
        }
        public double CevreHesapla() 
        {
            return k1 + k2 + k3;
        }
    }
}
