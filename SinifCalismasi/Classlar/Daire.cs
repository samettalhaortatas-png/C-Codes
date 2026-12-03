using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SinifCalismasi.Classlar
{
    public class Daire
    {
        private double yaricap;
        public Daire(double _yaricap)
        {
            this.yaricap = _yaricap;
        }
        public double AlanHesapla()
        {
            return 3.14*(yaricap*yaricap);
        }
        public double CevreHesapla()
        {
            return (2 * 3.14) * yaricap;
        }
    }
}
