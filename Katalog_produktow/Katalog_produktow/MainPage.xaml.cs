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
        InitializeComponent();

        Odswiez();
        BindingContext = this;

        wyszukEntry.Text = Preferences.Default.Get("ostatnieWyszukiwanie", string.Empty);
    }
    private void WyszukEntry_TextChanged(object? sender, TextChangedEventArgs e)
    {
        Preferences.Default.Set("ostatnieWyszukiwanie", wyszukEntry.Text ?? string.Empty);
        Odswiez();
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
    private async void AddProdukt(object? sender, EventArgs e)
    {
        string nazwa = nazwaEntry.Text?.Trim() ?? string.Empty;

        if (!double.TryParse(cenaEntry.Text, out double cena))
        {
            await DisplayAlertAsync("Błąd", "Podaj prawidłową cenę.", "OK");
            return;
        }

        string? kategoria = kategoriePicker.SelectedItem?.ToString();

        string? blad = Produkt.WalidujDane(
            nazwa,
            cena,
            0,
            kategoria);

        if (blad != null)
        {
            await DisplayAlertAsync("Błąd", blad, "OK");
            return;
        }

        Produkt nowyProdukt = new Produkt
        {
            Nazwa = nazwa,
            Cena = cena,
            Kategoria = kategoria,
            Ilosc = 0
        };

        bazaProduktow.Add(nowyProdukt);

        Odswiez();

        nazwaEntry.Text = string.Empty;
        cenaEntry.Text = string.Empty;
        kategoriePicker.SelectedItem = null;
    }
    private async void DeleteProduct(object? sender, EventArgs e)
    {
        if (ProductsCollection.SelectedItem is not Produkt wybranyProdukt)
        {
            await DisplayAlertAsync("Informacja", "Najpierw wybierz produkt.", "OK");
            return;
        }

        bool odpowiedz = await DisplayAlertAsync(
            "Potwierdzenie",
            "Czy na pewno chcesz usunąć produkt?",
            "Tak",
            "Nie");

        if (!odpowiedz)
        {
            return;
        }

        bazaProduktow.Remove(wybranyProdukt);
        ProductsCollection.SelectedItem = null;

        Odswiez();
    }
    private void BSzukaj(object? sender, EventArgs e)
    {
        Preferences.Default.Set("ostatnieWyszukiwanie", wyszukEntry.Text ?? string.Empty);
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
