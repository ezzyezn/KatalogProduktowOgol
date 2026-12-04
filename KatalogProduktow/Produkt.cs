using KatalogProduktow.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace KatalogProduktow
{
    public class Produkt : IWyceniany ,IComparable<Produkt>, INotifyPropertyChanged
    {
        private string nazwa;
        public string? Nazwa{
            get { return nazwa; }
            set
            {
                if (nazwa != value){
                    nazwa = value;
                    Zmiana(nameof(Nazwa));
                }
            }
        }

        private double cena;


        public double Cena
        {
            get { return cena; }

            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Cena nie może być ujemna.");
                }

                if (cena != value)
                {
                    cena = value;
                    Zmiana(nameof(Cena));
                    Zmiana(nameof(Wartosc_magazynowa));
                    Zmiana(nameof(OpisProduktu));
                }
            }
        }

        private string? kategoria;

        public string? Kategoria
        {
            get { return kategoria; }
            set
            {
                if (kategoria != value)
                {
                    kategoria = value;
                    Zmiana(nameof(Kategoria));
                }
            }
        }

        public int ilosc;
        public virtual int Ilosc
        {
            get { return ilosc; }

            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Ilość nie może być ujemna.");
                }

                if (ilosc != value)
                {
                    ilosc = value;
                    Zmiana(nameof(Ilosc));
                }
            }
        }

        private bool dostepnosc;
        public bool Dostepnosc
        {
            get
            {
                return dostepnosc;
            }
            set
            {
                if(dostepnosc != value)
                {
                    dostepnosc = value;
                    Zmiana(nameof(Dostepnosc));
                }
            }
        }

        public virtual double Wartosc_magazynowa
        {
            get { return Cena * Ilosc; }
        }

        public string OpisProduktu => Opis();

        public static string? WalidujDane(
        string? nazwa,
        double cena,
        int ilosc,
        string? kategoria)
        {
            if (string.IsNullOrWhiteSpace(nazwa))
            {
                return "Nazwa produktu nie może być pusta.";
            }

            if (cena < 0)
            {
                return "Cena nie może być ujemna.";
            }

            if (ilosc < 0)
            {
                return "Ilość nie może być ujemna.";
            }

            if (string.IsNullOrWhiteSpace(kategoria))
            {
                return "Wybierz kategorię produktu.";
            }

            return null;
        }
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void Zmiana(string nazwaWlasciwosci)
        {
            PropertyChanged?.Invoke(this, new
                PropertyChangedEventArgs(nazwaWlasciwosci));
        }
        public static void SprawdzWartosc(Produkt p)
        {
            if (p.Wartosc_magazynowa == p.Cena * p.Ilosc)
            {
                Console.WriteLine("Wartość magazynu jest poprawna.");
            }
            else
            {
                Console.WriteLine("Wartość magazynu jest niepoprawna.");
            }
        }

        public static void SprawdzCeny(List<Produkt> produkty)
        {
            foreach (var produkt in produkty)
            {
                if (produkt.Cena < 0)
                {
                    Console.WriteLine($"Produkt {produkt.Nazwa} ma niepoprawną cenę: {produkt.Cena}");
                }
            }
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
        public int CompareTo(Produkt? other)
        {
            if (other == null) return 1;

            return this.Cena.CompareTo(other.Cena);
        }
    }
}
