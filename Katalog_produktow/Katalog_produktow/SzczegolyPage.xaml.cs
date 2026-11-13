using KatalogProduktow;

namespace Katalog_produktow;

public partial class SzczegolyPage : ContentPage, IQueryAttributable
{
    // strona dostaje produkt z zewnątrz - to jest "przekazanie danych"
    private Produkt? produkt;
    public SzczegolyPage()
    {
        InitializeComponent();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query["Produkt"] is not Produkt produkt)
            return;
        
        this.produkt = produkt;
        BindingContext = produkt;
        NazwaEntry.Text = produkt.Nazwa;
        CenaEntry.Text = produkt.Cena.ToString();
        IloscEntry.Text = produkt.Ilosc.ToString();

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
        if (String.IsNullOrWhiteSpace(NazwaEntry.Text))
        {
            await DisplayAlertAsync("Błąd","Nieprawidłowa nazwa","OK");
            return;
        }
        if (!double.TryParse(CenaEntry.Text, out double cena) || cena < 0)
        {
            await DisplayAlertAsync("Błąd", "Nieprawidłowa cena", "OK");
            return;
        }
        if (!int.TryParse(IloscEntry.Text, out int ilosc) || ilosc < 0)
        {
            await DisplayAlertAsync("Błąd", "Nieprawidłowa ilosc", "OK");
            return;
        }
        if(produkt is null)
        {
            return;
        }
        produkt.Nazwa = NazwaEntry.Text;
        produkt.Cena = cena;
        produkt.Ilosc = ilosc;
        await Shell.Current.GoToAsync("..");
    }
}