using KatalogProduktow.Core;
using System;
using System.Collections.Generic;
using System.Text;

namespace KatalogProduktow
{
    public class Produkt : IWyceniany //IComparable<Produkt>
    {
        public string? Nazwa { get; set; }

        public double Cena { get; set; }

        public string? Kategoria { get; set; }

        public int Ilosc { get; set; }

        public virtual double Wartosc_magazynowa
        {
            get { return Cena * Ilosc; }
        }

        public virtual string Status =>
            Ilosc == 0 ? "Brak" :
            Ilosc < 5 ? "Ostatnie sztuki" :
            "Dosępny";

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
        public static List<Produkt> Szukaj(List<Produkt> produkty, string nazwa)
        {
            List<Produkt> znalezioneProdukty = new List<Produkt>();
            //można pętlą foreach przeszukać listę produktów i dodać do znalezioneProdukty te, które zawierają w nazwie szukany ciąg znaków
            foreach (var produkt in produkty)
            {
                if (produkt.Nazwa.Contains(nazwa, StringComparison.OrdinalIgnoreCase))
                {
                    znalezioneProdukty.Add(produkt);
                }
            }
            //alternatywnie można użyć LINQ do wyszukiwania produktów:
            znalezioneProdukty.Clear(); //czyścimy listę, żeby nie dublować wyników
            znalezioneProdukty = produkty.Where(p => p.Nazwa.Contains(nazwa, StringComparison.OrdinalIgnoreCase)).ToList();
            //zwracamy listę znalezionych produktów
            return znalezioneProdukty;
        }
    }
}
