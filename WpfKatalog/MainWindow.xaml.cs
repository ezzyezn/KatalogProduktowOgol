using KatalogProduktow;
using KatalogProduktow.Core;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace WpfKatalog
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ObservableCollection<Produkt> produkty;
        public MainWindow()
        {
            InitializeComponent();
            produkty = new ObservableCollection<Produkt>
            {
                new Podzespol {Nazwa = "Chipsy Lays", Producent = "Lays", Cena = 7.99, Kategoria = "Produkty", Ilosc = 124},
                new Aksesorium {Nazwa = "Bransoletka HaggyWaggy", Cena = 25, Kategoria = "Akcesoria", Ilosc = 50, Kolor = "Niebieski"},
                new Usluga {Nazwa = "Niania dla dziecka", Cena = 400, Kategoria = "Usługi"}
            };

            ProduktyListBox.ItemsSource = produkty;
            LiczbaProduktowTextBlock.Text = produkty.Count.ToString();
            WartoscProduktowTextBlock.Text = produkty.Sum(p => p.Cena * p.Ilosc).ToString("F2") + "zł";
        }

        private void ProduktyListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            KolorPanel.Visibility = Visibility.Collapsed;
            ProducentPanel.Visibility = Visibility.Collapsed;

            if (ProduktyListBox.SelectedItem is Podzespol)
            {
                ProducentPanel.Visibility = Visibility.Visible;
            }
            else if (ProduktyListBox.SelectedItem is Aksesorium)
            {
                KolorPanel.Visibility = Visibility.Visible;
            }
        }
        private void NowyProduktButton_Click(object sender, RoutedEventArgs e)
        {
            string nazwa = NowyNazwaTextBox.Text;

            if (!double.TryParse(NowyCenaTextBox.Text, out double cena) || cena <= 0)
            {
                MessageBox.Show("Cena musi być liczbą dodatnią.", "Błąd",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!int.TryParse(NowyIloscTextBox.Text, out int ilosc) || ilosc < 0)
            {
                MessageBox.Show("Ilość musi być liczbą nieujemną.", "Błąd",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (NowyKategoriaComboBox.SelectedItem == null)
            {
                MessageBox.Show("Proszę wybrać kategorię.", "Błąd",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string kategoria = (NowyKategoriaComboBox.SelectedItem as ComboBoxItem).Content as string ?? "";

            if (NowyRodzajRadioButtonAkcesorium.IsChecked ?? false)
                produkty.Add(new Aksesorium { Nazwa = nazwa, Cena = cena, Ilosc = ilosc, Kategoria = kategoria });

            else if (NowyRodzajRadioButtonPodzespol.IsChecked ?? false)
                produkty.Add(new Podzespol { Nazwa = nazwa, Cena = cena, Ilosc = ilosc, Kategoria = kategoria });

            else if (NowyRodzajRadioButtonUsluga.IsChecked ?? false)
                produkty.Add(new Usluga { Nazwa = nazwa, Cena = cena, Kategoria = kategoria });

            else
                produkty.Add(new Produkt { Nazwa = nazwa, Cena = cena, Ilosc = ilosc, Kategoria = kategoria });

            LiczbaProduktowTextBlock.Text = produkty.Count.ToString();
            WartoscProduktowTextBlock.Text = Magazyn.Wartosc_magazynowa(produkty).ToString("F2") + " zł";
        }

        private void NowyRodzajRadioButtonProdukt_Checked(object sender, RoutedEventArgs e)
        {
            NowyKolorPanel.Visibility = Visibility.Collapsed;
            NowyProducentPanel.Visibility = Visibility.Collapsed;

            if (NowyRodzajRadioButtonPodzespol.IsChecked ?? false)
            {
                NowyProducentPanel.Visibility = Visibility.Visible;
            }

            if (NowyRodzajRadioButtonAkcesorium.IsChecked ?? false)
            {
                NowyKolorPanel.Visibility = Visibility.Visible;
            }
        }
    }
}