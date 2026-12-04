using System;
using System.Collections.Generic;
using System.Text;

namespace KatalogProduktow
{
    public class Usluga : Produkt
    {
        public override double Wartosc_magazynowa => 0d;

        public override int Ilosc
        {
            get => 0;
            set { }
        }

        public override string ToString() => Opis();

        public override string Status => "Usługa";

        public override string Opis()
        {
            return $"{Nazwa} (usługa), Cena: {Cena:F2}";
        }
    }
}
