using KatalogProduktow;

List<Produkt> produkty = new List<Produkt>()
            {
                new Produkt{nazwa="Produkt1", cena=100.0, kategoria="Kategoria1", ilosc=10},
                new Produkt{nazwa="Produkt2", cena=20.0, kategoria="Kategoria2", ilosc=50},
                new Produkt{nazwa="Produkt3", cena=30.0, kategoria="Kategoria3", ilosc=30},
                new Produkt{nazwa="Produkt4", cena=50.0, kategoria="Kategoria3", ilosc=5}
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
    new Produkt {nazwa = "Produkt1", cena = 100.0, kategoria = "Kategoria1", ilosc = 10},
    new Podzespol {nazwa = "Podzespol1", cena = 25.0, kategoria = "Kategoria2", ilosc = 2, producent = "Producent1"},
    new Aksesorium {nazwa = "Aksesorium1", cena = 15.0, kategoria = "Kategoria2", ilosc = 3, kolor = "Czerwony"},
    new Usluga {nazwa = "Usluga1", cena = 20.0, kategoria = "Kategoria3", ilosc = 0}
};

foreach (var produkt in produktyDziedziczone)
{
    Console.WriteLine(produkt.Opis());
}