namespace Katalog_produktow;

using KatalogProduktow;
using System.Collections.ObjectModel;

public partial class MainPage : ContentPage
{
    bool produktyWczytane = false;

    private readonly List<Produkt> bazaProduktow = new();
    public ObservableCollection<Produkt> widoczneProdukty { get; set; } = new ObservableCollection<Produkt>();

    public MainPage()
    {
        bazaProduktow = new List<Produkt>
    {
        new Produkt{Nazwa = "Apple", Cena = 05.0, Kategoria = "Food", Ilosc = 9},
        new Produkt{Nazwa = "Banana", Cena = 10.0, Kategoria = "Food", Ilosc = 13},
        new Produkt{Nazwa = "Laptop", Cena = 250.0, Kategoria = "Tech", Ilosc = 4},
        new Produkt{Nazwa = "Bricks", Cena = 25.0, Kategoria = "Building", Ilosc = 200},

        new Podzespol{Nazwa = "Telephone", Cena = 4500.0, Kategoria = "Tech", Ilosc = 50, Producent = "Samsung"},

        new Usluga{Nazwa = "Jerking OFF", Cena = 00.0}
        };

        InitializeComponent();

        Odswiez();
        BindingContext = this;

        //nameSearchBar.Text = Preferences.Default.Get("ostatnieWyszukiwanie", string.Empty);
    }

    protected async override void OnAppearing()
    {
        base.OnAppearing();//najpierw ykonaj dziłania bazowe, a pozniej odswiez
        Odswiez();
        if (!produktyWczytane)
        {
            var produktyZPliku = await MagazynPlikowy.WczytajAsync();
            bazaProduktow.AddRange(produktyZPliku);
            produktyWczytane = true;
        }
        Odswiez();
    }
    private async void Odswiez()
    {
        widoczneProdukty.Clear();
        string kryteria = wyszukEntry.Text ?? string.Empty;
        List<Produkt> znalezioneProdukty = Produkt.Szukaj(bazaProduktow, kryteria);
        foreach (var produkt in znalezioneProdukty)
        {
            widoczneProdukty.Add(produkt);
        }
        iloscLabel.Text = $"Ilość produktów: {widoczneProdukty.Count}";

        if (produktyWczytane)
        {
            await MagazynPlikowy.ZapiszAsync(bazaProduktow);
        }

    }
    private void AddProdukt(object? sender, EventArgs e)
    {
        //byte first_r = (byte)rand.Next(0, 255);
        //byte second_r = (byte)rand.Next(0, 255);
        //byte third_r = (byte)rand.Next(0, 255);

        //Label.TextColor = Color.FromRgb(first_r, second_r, third_r);

        string Nazwa = nazwaEntry.Text;
        double Cena = Convert.ToDouble(cenaEntry.Text);
        string? Kategoria = kategoriePicker.SelectedItem.ToString();

        Produkt nowyProdukt = new Produkt
        {
            Nazwa = Nazwa,
            Cena = Cena,
            Kategoria = Kategoria,
            Ilosc = 0
        };
        bazaProduktow.Add(nowyProdukt);
        Odswiez();
    }
    private void DeleteProduct(object? sender, EventArgs e)
    {
        if (ProductsCollection.SelectedItem is Produkt wybranyProdukt)
        {
            bazaProduktow.Remove(wybranyProdukt);
        }
        Odswiez();
    }
    private void BSzukaj(object? sender, EventArgs e)
    {
        Odswiez();
    }


    //private async void SzczegolyClicked(object? sender, EventArgs e)
    //{
    //    if (ProductsCollection.SelectedItem is Produkt wybrany)
    //    {
    //        //położ nową strone na stos i przekaż jej zaznaczony produkt
    //        await Navigation.PushAsync(new SzczegolyPage(wybrany));
    //    }
    //    else
    //    {
    //        await DisplayAlertAsync("Brak wyboru", "Najpierw zaznacz produkt na liście.", "OK");
    //    }
    //}


    //Metoda SzczegolyClicked rożni się od SzczegolyShell_Clicked, tym że w tej funkcji ty robisz stronę sam i przenosisz produkty przez konstruktor
    //A w drugiej metodzie, shell otwiera sam strone po trasie ktorej podajesz i przekazujesz produktyt przez paramentry nawigacji
    //Dla aplikacji z 10 stronami myśle ze lepiej będzie użyc metoda z Shell, bo tam możesz od razu zrobic trasy dla wszystkich stron w jednym miejscu
    //Będzie łatwiej przechodzic między stornami i nie robic 'new' strony samemu, i po prostu będzie łątwiej jak bedą sie pojawiać nowe storne to robisz trase i korzystarz z jej gdzie chcesz latwo i szybko.
    private async void SzczegolyShell_Clicked(object? sender, EventArgs e)
    {
        if (ProductsCollection.SelectedItem is Produkt wybranyProdukt)
        {
            var dane = new Dictionary<string, object>
            {
                { "Produkt", wybranyProdukt },
                {"BazaProduktow", bazaProduktow }
            };
            await Shell.Current.GoToAsync(nameof(SzczegolyPage), dane);
        }
    }
}
