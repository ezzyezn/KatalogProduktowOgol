using KatalogProduktow;

namespace Katalog_produktow;

public partial class SzczegolyPage : ContentPage
{
    // strona dostaje produkt z zewnątrz - to jest "przekazanie danych"
    public SzczegolyPage(Produkt produkt)
    {
        InitializeComponent();
        BindingContext = produkt;          // etykiety z {Binding ...} czytają z tego obiektu
        opisLabel.Text = produkt.Opis();   // Opis() wywołany na konkretnym obiekcie
    }

    private async void Wroc_Clicked(object sender, EventArgs e)
    {
        //Stos stron, to jest takie cos, że storny się nakładają na siebie
        // Metoda która przenosi do poprzedniej strony TO PopAsync()
        await Navigation.PopAsync();
        //Metoda która przenosi nas do strony ktorej my wybierzemy w metodzie TO PushAsync(page)
    }
}