using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KatalogOkienkowy
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Produkt> produkty;
        public MainWindow()
        {
            InitializeComponent();

            produkty = new List<Produkt>()
            {
                new Produkt("Procesor Intel Core i9", 1500.00, "Procesory", 10),
                new Produkt("Karta graficzna NVIDIA GeForce RTX 3080", 4000.00, "Karty graficzne", 5),
                new Produkt("Płyta główna ASUS ROG Strix Z590-E", 1200.99, "Płyty główne", 8),
                new Produkt("Pamięć RAM Corsair Vengeance LPX 16GB", 249.50, "Pamięci RAM", 20),
                new Produkt("Dysk SSD Samsung 970 EVO Plus 1TB", 600.00, "Dyski SSD", 15)
            };

            EtykietaLiczbyProduktow.Text = $"{produkty.Count}";

            EtykietaWartoscMagazyn.Text = $"{Produkt.ObliczWartoscMagazynu(produkty) } zł";

            TextBlock dopisek = new TextBlock();
            dopisek.Text = "To zostało dodane bezpośrednio w kodzie C#";
            dopisek.FontSize = 14;
            //GlownyStackPanel.Children.Add(dopisek);
            AktualizujStatystyki();
            DodajProdukty.IsEnabled = true;
        }

        private void AktualizujStatystyki()
        {
            EtykietaLiczbyProduktow.Text = produkty.Count.ToString();
            EtykietaWartoscMagazyn.Text = $"{Produkt.ObliczWartoscMagazynu(produkty):f2} zł";
        }

        private void ZamknijProgram(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void UsunProdukt(object sender, RoutedEventArgs e)
        {
            if(produkty.Count > 0)
            {
                Produkt currentProduct = produkty[produkty.Count - 1];
                MessageBoxResult result = MessageBox.Show($"Czy napewno chcesz usunąć produkt: {currentProduct.Nazwa}?", "Usuwanie produktu", 
                    MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes) 
                { 
                    produkty.RemoveAt(produkty.Count - 1);
                    UsunProdukty.IsEnabled = produkty.Count > 0;
                    AktualizujStatystyki();
                } else
                {
                    return;
                }
            }
            else
            {
                MessageBox.Show("Nie zostało produktów jakich można usunąc", "Brak produktów", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void ZamykanieOkna(object sender, System.ComponentModel.CancelEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Zamknąć katalog?", "Zamykanie", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.No)
            {
                e.Cancel = true;
            }
        }

        private void NowyProduktZmianaKategorii(object sender, SelectionChangedEventArgs e)
        {
            if(ComboBoxKategoriaProduktu.SelectedItem is ComboBoxItem selectedItem)
            {
                string wybranaKategoria = selectedItem.Content.ToString() ?? "Bez kategorii";
                GenerujPodlad();
            }
        }

        private void ZmianaDostepnosci(object sender, RoutedEventArgs e)
        {
            if(CheckBoxCzyProduktDostepny.IsChecked == true)
            {
                CheckBoxCzyProduktDostepny.Content = "Produkt dostępny";
            } else
            {
                CheckBoxCzyProduktDostepny.Content = "Produkt niedostępny";
            }
            GenerujPodlad();
        }

        private void ZmianaTekstu(object sender, TextChangedEventArgs e)
        {
            TextBox pole = (TextBox)sender;

            if (pole == TextBoxNazwaProduktu)
            {
                bool poprawneDane = !string.IsNullOrWhiteSpace(pole.Text);
                pole.Background = poprawneDane ? Brushes.White : Brushes.MistyRose;
                DodajProdukty.IsEnabled = poprawneDane;
            }

            if (pole == TextBoxCenaProduktu || pole == TextBoxIloscProduktu)
            {
                bool poprawneDane = true;
                if (pole.Text == "") poprawneDane = false;
                if (double.TryParse(pole.Text, out double wynik))
                {
                    if (wynik < 0) poprawneDane = false;
                }
                else
                {
                    poprawneDane = false;
                }
                pole.Background = poprawneDane ? Brushes.White : Brushes.MistyRose;
            }
            if (TextBoxNazwaProduktu.Background == Brushes.White && TextBoxCenaProduktu.Background == Brushes.White && TextBoxIloscProduktu.Background == Brushes.White)
            {
                DodajProdukty.IsEnabled = true;
            }
            else
            {
                DodajProdukty.IsEnabled = false;
            }
            GenerujPodlad();
        }
        public void GenerujPodlad() 
        {
            string podgladProduktu = string.Empty;
            podgladProduktu += $"Nazwa: {TextBoxNazwaProduktu.Text}\n";
            podgladProduktu += $"Cena: {TextBoxCenaProduktu.Text}\n";
            podgladProduktu += $"Ilość: {TextBoxIloscProduktu.Text}\n";
            podgladProduktu += $"Kategoria: {(ComboBoxKategoriaProduktu.SelectedItem as ComboBoxItem)?.Content}\n";
            podgladProduktu += $"Dostępność: {(CheckBoxCzyProduktDostepny.IsChecked == true ? "Dostępny" : "Niedostępny")}\n";
            EtykietaPodglad.Text = podgladProduktu;
        }

        private void DodajProdukt(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TextBoxNazwaProduktu.Text))
            {
                MessageBox.Show("Nazwa produktu nie może być pusta.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            string nazwa = TextBoxNazwaProduktu.Text;

            if (double.TryParse(TextBoxCenaProduktu.Text, out double cena) == false || cena < 0)
            {
                MessageBox.Show("Cena produktu musi być liczbą nieujemną", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (int.TryParse(TextBoxIloscProduktu.Text, out int ilosc) == false || ilosc < 0)
            {
                MessageBox.Show("Ilość produktu musi być liczbą całkowitą a nie ujemną", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if(ComboBoxKategoriaProduktu.SelectedItem is not ComboBoxItem wybranaPozycja)
            {
                MessageBox.Show("Nie wybrano kategorii produktu", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            string kategoria = wybranaPozycja.Content.ToString() ?? "Brak kategorii";
            bool dostepny = CheckBoxCzyProduktDostepny.IsChecked == true;

            Produkt nowyProdukt = new Produkt(nazwa, cena, kategoria, ilosc);
            nowyProdukt.Dostepny = dostepny;
            produkty.Add(nowyProdukt);
            EtykietaKomunikat.Text = $"Dodano produkt: {nazwa}";
            AktualizujStatystyki();
            WyczyscFormularz();
        }
        private void WyczyscFormularz()
        {
            TextBoxNazwaProduktu.Text = string.Empty;
            TextBoxCenaProduktu.Text = string.Empty;
            TextBoxIloscProduktu.Text = string.Empty;
            ComboBoxKategoriaProduktu.SelectedIndex = -1;
            CheckBoxCzyProduktDostepny.IsChecked = false;
            EtykietaPodglad.Text = string.Empty;
            TextBoxNazwaProduktu.Focus();
        }

        private void OdswiezStatystyki(object sender, RoutedEventArgs e)
        {
            AktualizujStatystyki();
        }

        private void WyczyscKlik(object sender, RoutedEventArgs e)
        {
            WyczyscFormularz();
            EtykietaKomunikat.Text = "";
        }
    }
}