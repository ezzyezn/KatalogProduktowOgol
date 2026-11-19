using System;
using System.Collections.Generic;
using System.Text;

namespace KatalogProduktow.Core
{
    public class Magazyn
    {
        public static double Wartosc_magazynowa(IEnumerable<Produkt> produkty)
        {
            return produkty.Sum(p => p.Wartosc_magazynowa);
        }
    }
}
