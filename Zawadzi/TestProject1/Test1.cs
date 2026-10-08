namespace TestProject1;
using KatalogProduktow;

    [TestClass]
    public sealed class Test1
    {

        List<Produkt> ListProduktow()
        {
            Random r = new Random();
            var produkty = new List<Produkt>();

            for (int i = 0; i < 3; i++)
            {
                Produkt p = new Produkt
                {
                    nazwa = $"Produkt{i}",
                    cena = r.NextDouble() * 100,
                    kategoria = $"Kategoria{i}",
                    ilosc = r.Next(1, 20)
                };
                produkty.Add(p);
            }
            return produkty;
        }

        Produkt TestowyProdukt()
        {
            Random r = new Random();

            Produkt p = new Produkt
            {
                nazwa = $"ProduktTestowy",
                cena = r.NextDouble() * 100,
                kategoria = $"Kategoria{r.Next(1, 3)}",
                ilosc = r.Next(1, 20)
            };
            return p;
        }
        [TestMethod]
        public void Produkt_SprawdzWaMa()
        {
            //Arrage
            var produkt = TestowyProdukt();
            double sprawdzWa = produkt.cena * produkt.ilosc;
            //Act
            double wartoscMagazynu = produkt.wartosc_magazynowa;
            //Assert
            Assert.AreEqual(sprawdzWa, wartoscMagazynu, "Wartość magazynu powinna być równa Cena * Ilosc");
        }
        [TestMethod]

        public void PoliczWszystkieProdukty()
        {
            //Arrage
            var produkty = ListProduktow();
            //Act
            int liczbaP = produkty.Count;
            //Assert
            Assert.AreEqual(3, liczbaP, "Liczba powinna byc 3");
        }
        [TestMethod]
        
        public void SprawdzanieK()
        {
            //Arrage
            var produkty = ListProduktow();
            //Act
            var liczbaProdWKategor = produkty.Where(p => p.kategoria == "Kategoria1").ToList();
            //Assert
            Assert.AreEqual(5, liczbaProdWKategor.Count , "Liczba prdoktow w kategorii 1 powinna byc 5");
        }
    } // 1. Sprawdzamy czy są dokładnie 3 kategorie prodktow w liscie
        // 2.Sprawdzamy czy w kategorii "Kategoria 1" jest dokładnie 5 produktow
            // #najpierw funkcja