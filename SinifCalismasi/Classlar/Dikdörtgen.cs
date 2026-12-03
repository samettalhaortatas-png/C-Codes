using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SinifCalismasi
{
    public class Dikdörtgen
    {
        private double uk, kk;
        public Dikdörtgen(double _uk, double _kk)
        {
            this.uk = _uk;
            this.kk = _kk;
        }
        public double AlanHesapla()
        {
            return uk * kk;
        }
        public double CevreHesapla()
        {
            return 2 * (uk + kk);
        }
    }
}
