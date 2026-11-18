using System;
using System.Collections.Generic;
using System.Text;

namespace KatalogProduktow
{
    public class Aksesorium : Produkt
    {
        public string? Kolor { get; set; }

        public override string ToString() => Opis();
        public override string Opis()
        {
            return $"Nazwa: {Nazwa}, Cena {Cena}, Kolor: {Kolor}, Kategoria: {Kategoria}," +
                $"Ilość: {Ilosc}, Wartość magazynowa: {Wartosc_magazynowa}";
        }
    }
}
