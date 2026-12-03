using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SinifCalismasi.Classlar
{
    public class DikdörtgenPrizma
    {
        private double yükseklik, genişlik, uzunluk;
        public DikdörtgenPrizma(double _yükseklik, double _genişlik, double _uzunluk)
        {
            this.yükseklik = _yükseklik;
            this.genişlik = _genişlik;
            this.uzunluk = _uzunluk;
        }
        public double HacimHesapla()
        {
            return yükseklik * genişlik * uzunluk;
        }
        public double AlanHesapla()
        {
            return 2 * (yükseklik * genişlik + yükseklik * uzunluk + genişlik * uzunluk);
        }
        public double CevreHesapla()
        {
            return 4 * (yükseklik + genişlik + uzunluk);
        }
    }
}
