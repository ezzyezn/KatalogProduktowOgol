using System;
using System.Collections.Generic;
using System.Text;

namespace KatalogProduktow.Core
{
    public class PozycjaZamowienia
    {
        //Każda pyzja składa się z produktu lub zestawu
        public IWyceniany Produkt { get; set; }

        public int Ilosc { get; private set; }


        public PozycjaZamowienia(IWyceniany produkt, int ilosc)
        {
            Produkt = produkt;
            Ilosc = ilosc;
        }


        public double Wartosc => Produkt.Cena * Ilosc;

        public void DodajIlosc(int ilosc) => Ilosc += ilosc;

    }
}
