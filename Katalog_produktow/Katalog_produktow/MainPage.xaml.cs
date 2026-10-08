namespace Katalog_produktow;

using KatalogProduktow;

public partial class MainPage : ContentPage
{
    Random rand = new Random();
    public MainPage()
    {
        InitializeComponent();


        List<Produkt> products = new List<Produkt>
    {
        new Produkt{nazwa = "Apple", cena = 05.0, kategoria = "Food", ilosc = 9},
        new Produkt{nazwa = "Banana", cena = 10.0, kategoria = "Food", ilosc = 13},
        new Produkt{nazwa = "Laptop", cena = 250.0, kategoria = "Tech", ilosc = 4},
        new Produkt{nazwa = "Bricks", cena = 25.0, kategoria = "Building", ilosc = 200}
    };
        BindingContext = this;
        ProductsCollection.ItemsSource = products;


    }
    private void OnClicked(object? sender, EventArgs e)
    {
        byte first_r = (byte)rand.Next(0, 255);
        byte second_r = (byte)rand.Next(0, 255);
        byte third_r = (byte)rand.Next(0, 255);

        Label.BackgroundColor = Color.FromRgb(first_r, second_r, third_r);
        Entry.Text = "";
    }
}
