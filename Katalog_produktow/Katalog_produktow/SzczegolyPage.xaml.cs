using KatalogProduktow;

namespace Katalog_produktow;

public partial class SzczegolyPage : ContentPage, IQueryAttributable
{
    // strona dostaje produkt z zewnątrz - to jest "przekazanie danych"
    private Produkt? produkt;
    private List<Produkt> baza;
    public SzczegolyPage()
    {
        InitializeComponent();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query["Produkt"] is not Produkt produkt)
            return;
        this.produkt = produkt;
        if (query["BazaProduktow"] is not List<Produkt> baza)
            return;

        this.baza = baza;
        BindingContext = produkt;
        NazwaEntry.Text = produkt.Nazwa;
        CenaEntry.Text = produkt.Cena.ToString();
        IloscEntry.Text = produkt.Ilosc.ToString();
        DostepnoscSwitch.IsToggled = produkt.Dostepnosc;

    }

    private async void Wroc_Clicked(object sender, EventArgs e)
    {
        //Stos stron, to jest takie cos, że storny się nakładają na siebie
        // Metoda która przenosi do poprzedniej strony TO PopAsync()
        await Shell.Current.GoToAsync("..");
        //Metoda która przenosi nas do strony ktorej my wybierzemy w metodzie TO PushAsync(page)
    }
    private async void Zapisz_Clicked(object sender, EventArgs e)
    {
        if (produkt is null || baza is null)
        {
            return;
        }

        if (!double.TryParse(CenaEntry.Text, out double cena))
        {
            await DisplayAlertAsync("Błąd", "Podaj prawidłową cenę.", "OK");
            return;
        }

        if (!int.TryParse(IloscEntry.Text, out int ilosc))
        {
            await DisplayAlertAsync("Błąd", "Podaj prawidłową ilość.", "OK");
            return;
        }

        string? blad = Produkt.WalidujDane(
            NazwaEntry.Text,
            cena,
            ilosc,
            produkt.Kategoria);

        if (blad != null)
        {
            await DisplayAlertAsync("Błąd", blad, "OK");
            return;
        }

        produkt.Nazwa = NazwaEntry.Text.Trim();
        produkt.Cena = cena;
        produkt.Ilosc = ilosc;
        produkt.Dostepnosc = DostepnoscSwitch.IsToggled;

        await MagazynPlikowy.ZapiszAsync(baza);

        await Shell.Current.GoToAsync("..");
    }
    private async void Usun_Clicked(object sender, EventArgs e)
    {
        bool answer = await DisplayAlertAsync("Potwierdzenie", "Czy na pewno chcesz usunąć produkt?", "Tak", "Nie");
        if (!answer)
        {
            return;
        }
        if (produkt is not null && baza is not null)
        {
            baza.Remove(produkt);
            await MagazynPlikowy.ZapiszAsync(baza);
        }

        await Shell.Current.GoToAsync("..");
    }
}