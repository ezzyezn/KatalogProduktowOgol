using System;
using System.Collections.Generic;
using System.Text;

namespace KatalogProduktow
{
    public class Aksesorium : Produkt
    {
        public string? kolor { get; set; }

        public override string Opis()
        {
            return $"Nazwa: {nazwa}, Cena {cena}, Kolor: {kolor}, Kategoria: {kategoria}," +
                $"Ilość: {ilosc}, Wartość magazynowa: {wartosc_magazynowa}";
        }
    }
}
