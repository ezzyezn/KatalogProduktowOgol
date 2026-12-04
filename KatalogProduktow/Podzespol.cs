using System;
using System.Collections.Generic;
using System.Text;

namespace KatalogProduktow
{
    public class Podzespol: Produkt
    {
        private string producent;
        public string Producent
        {
            get { return producent; }
            set
            {
                if (producent != value)
                {
                    producent = value;
                    Zmiana(nameof(Producent));
                    Zmiana(nameof(OpisProduktu));
                }
            }
        }
        public override string ToString()
        {
            return $"Nazwa: {Nazwa}, Cena: {Cena}, Kategoria: {Kategoria}, Ilość: {Ilosc}, Wartość magazynu: {Wartosc_magazynowa}, Producent: {Producent}";
        }
        public override string Opis()
        {   //zwraca to samo co i produkt, tylko ze dodaje jeszcze producenta
            return $"Producent: {Producent}, Nazwa: {Nazwa}, Cena: {Cena}, Kategoria: {Kategoria}, " +
                $"Ilość: {Ilosc}, Wartość magazynowa: {Wartosc_magazynowa}";
        }

    }
}
