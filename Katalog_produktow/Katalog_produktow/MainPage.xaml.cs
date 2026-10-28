namespace Katalog_produktow;

using KatalogProduktow;
using System.Collections.ObjectModel;

public partial class MainPage : ContentPage
{
    Random rand = new Random();

    public ObservableCollection<Produkt> Produkty { get; set; }

    public MainPage()
    {
        Produkty = new ObservableCollection<Produkt>
    {
        new Produkt{nazwa = "Apple", cena = 05.0, kategoria = "Food", ilosc = 9},
        new Produkt{nazwa = "Banana", cena = 10.0, kategoria = "Food", ilosc = 13},
        new Produkt{nazwa = "Laptop", cena = 250.0, kategoria = "Tech", ilosc = 4},
        new Produkt{nazwa = "Bricks", cena = 25.0, kategoria = "Building", ilosc = 200}
    };
        InitializeComponent();

        BindingContext = this;
        ProductsCollection.ItemsSource = Produkty; }
    private void OnClicked(object? sender, EventArgs e)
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
            nazwa = Nazwa,
            cena = Cena,
            kategoria = Kategoria,
            ilosc = 0
        };
        Produkty.Add(nowyProdukt);
    }
    private void DeleteProduct(object? sender, EventArgs e)
    {
        if (ProductsCollection.SelectedItem is Produkt wybranyProdukt)
        {
            Produkty.Remove(wybranyProdukt);
        }
    }
}
