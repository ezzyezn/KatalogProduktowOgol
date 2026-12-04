using System;
using System.Collections.Generic;
using System.Text;

namespace KatalogProduktow
{
    public class Aksesorium : Produkt
    {
        private string kolor;
        public string Kolor
        {
            get { return kolor; }
            set
            {
                if (kolor != value)
                {
                    kolor = value;
                    Zmiana(nameof(Kolor));
                    Zmiana(nameof(OpisProduktu));
                }
            }
        }
        public override string ToString() => Opis();
        public override string Opis()
        {
            return $"Nazwa: {Nazwa}, Cena: {Cena}, Kolor: {Kolor}, Kategoria: {Kategoria}," +
                $"Ilość: {Ilosc}, Wartość magazynowa: {Wartosc_magazynowa}";
        }
    }
}
