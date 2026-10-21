using System;
using System.Collections.Generic;
using System.Text;

namespace KatalogProduktow
{
    public class Podzespol: Produkt
    {
        public string? producent { get; set; }
        public override string ToString()
        {
            return $"Nazwa: {nazwa}, Cena: {cena}, Kategoria: {kategoria}, Ilość: {ilosc}, Wartość magazynu: {wartosc_magazynowa}, Producent: {producent}";
        }
        public override string Opis()
        {
            return $"Producent: {producent}, Nazwa: {nazwa}, Cena {cena}, Kategoria: {kategoria}," +
                $"Ilość: {ilosc}, Wartość magazynowa: {wartosc_magazynowa}";
        }

    }
}
