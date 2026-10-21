using System;
using System.Collections.Generic;
using System.Text;

namespace KatalogProduktow
{
    internal class Usluga : Produkt
    {
        public override double wartosc_magazynowa => 0d;

        public override string Opis()
        {
            return $"{nazwa} (usługa), Cena: {cena:F2}";
        }
    }
}
