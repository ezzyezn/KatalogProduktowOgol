using System;
using System.Collections.Generic;
using System.Text;

namespace KatalogProduktow
{
    public class Produkt
    {
        public string Nazwa { get; set; }

        public double Cena { get; set; }

        public string Kategoria { get; set; }

        public int Ilosc { get; set; }

        public virtual double Wartosc_magazynowa
        {
            get { return Cena * Ilosc; }
        }

    public override string ToString()
        {
            return $"Nazwa: {Nazwa}, Cena {Cena}, Kategoria: {Kategoria}," +
                $"Ilość: {Ilosc}, Wartość magazynowa: {Wartosc_magazynowa}";
        }
        public virtual string Opis()
        {
            return $"Nazwa: {Nazwa}, Cena {Cena}, Kategoria: {Kategoria}," +
                $"Ilość: {Ilosc}, Wartość magazynowa: {Wartosc_magazynowa}";
        }
    }
}
