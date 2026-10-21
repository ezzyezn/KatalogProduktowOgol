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

        public virtual double wartosc_magazynowa
        {
            get { return cena * ilosc; }
        }

    public override string ToString()
        {
            return $"Nazwa: {nazwa}, Cena {cena}, Kategoria: {kategoria}," +
                $"Ilość: {ilosc}, Wartość magazynowa: {wartosc_magazynowa}";
        }
        public virtual string Opis()
        {
            return $"Nazwa: {nazwa}, Cena {cena}, Kategoria: {kategoria}," +
                $"Ilość: {ilosc}, Wartość magazynowa: {wartosc_magazynowa}";
        }
    }
}
