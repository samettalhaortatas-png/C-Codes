using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SinifCalismasi.Classlar
{
    public class Küp
    {
        private double ayrıt;
        public Küp(double _ayrıt)
        {
            this.ayrıt = _ayrıt;
        }
        public double AlanHesapla()
        {
            return ayrıt*ayrıt;
        }
        public double CevreHesapla()
        {
            return 12 * ayrıt;
        }
        public double HacimHesapla()
        {
            return ayrıt*ayrıt*ayrıt;
        }
    }
}
