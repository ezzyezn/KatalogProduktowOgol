using KatalogProduktow;

List<Produkt> produkty = new List<Produkt>()
            {
                new Produkt{Nazwa="Produkt1", Cena=100.0, Kategoria="Kategoria1", Ilosc=10},
                new Produkt{Nazwa="Produkt2", Cena=20.0, Kategoria="Kategoria2", Ilosc=50},
                new Produkt{Nazwa="Produkt3", Cena=30.0, Kategoria="Kategoria3", Ilosc=30},
                new Produkt{Nazwa="Produkt4", Cena=50.0, Kategoria="Kategoria3", Ilosc=5}
            };

var slownikKategorii = new Dictionary<string, List<Produkt>>();

//foreach (var product in produkty)
//{
//    if (!slownikKategorii.ContainsKey(product.kategoria))
//    {
//        slownikKategorii[product.kategoria] = new List<Produkt>();
//    }

//    slownikKategorii[product.kategoria].Add(product);
//}

//Console.WriteLine("------------------------WSZYSTKIE KATEGORIE------------------------");
//foreach (var produkt in produkty)
//    Console.Write($"Nazwa: {produkt.nazwa} | Cena:{produkt.cena} | Kategoria: {produkt.kategoria} | Ilość: {produkt.ilosc} \n");

//Console.Write("\nPodaj kwotę: ");



//while (true)
//{
//    if (double.TryParse(Console.ReadLine(), out double kwota))
//    {
//        foreach (var produkt in produkty.Where(produkt => produkt.cena < kwota).OrderByDescending(produkt => produkt.cena))
//            Console.Write($"Nazwa: {produkt.nazwa} | Cena:{produkt.cena} | Kategoria: {produkt.kategoria} | Ilość: {produkt.ilosc} \n");
//    }
//    else
//    {
//        Console.WriteLine("Podaj prawidłową kwotę: ");
//    }
//}

//foreach (var product in slownikKategorii["Akcesoria"])
//{
//    Console.WriteLine(product.nazwa);
//}

var produktyDziedziczone = new List<Produkt>
{
    new Produkt {Nazwa = "Produkt1", Cena = 100.0, Kategoria = "Kategoria1", Ilosc = 10},
    new Podzespol {Nazwa = "Podzespol1", Cena = 25.0, Kategoria = "Kategoria2", Ilosc = 2, Producent = "Producent1"},
    new Aksesorium {Nazwa = "Aksesorium1", Cena = 15.0, Kategoria = "Kategoria2", Ilosc = 3, Kolor = "Czerwony"},
    new Usluga {Nazwa = "Usluga1", Cena = 20.0, Kategoria = "Kategoria3", Ilosc = 0}
};

foreach (var produkt in produktyDziedziczone)
{
    Console.WriteLine(produkt.Opis());
}