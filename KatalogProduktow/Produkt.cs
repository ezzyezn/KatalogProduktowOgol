using KatalogProduktow.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace KatalogProduktow
{
    public class Produkt : IWyceniany ,IComparable<Produkt>, INotifyPropertyChanged
    {
        public string nazwa;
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
                if(cena != value)
                {
                    cena = value;
                    Zmiana(nameof(Cena));
                    Zmiana(nameof(Wartosc_magazynowa));
                    Zmiana(nameof(OpisProduktu));
                }
            }
        }

        public string? Kategoria { get; set; }

        public int ilosc;
        public virtual int Ilosc
        {
            get { return ilosc; }

            set
            {
                if(ilosc != value)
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

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void Zmiana(string nazwaWlasciwosci)
        {
            PropertyChanged?.Invoke(this, new
                PropertyChangedEventArgs(nazwaWlasciwosci));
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
