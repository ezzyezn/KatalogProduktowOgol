using System;
using System.Collections.Generic;
using System.Text;

namespace KatalogProduktow
{
    public class Produkt
    {
        public string nazwa { get; set; }

        public double cena { get; set; }

        public string kategoria { get; set; }

        public int ilosc { get; set; }

        public double wartosc_magazynowa
        {
            get { return cena * ilosc; }
        }
    }
}
