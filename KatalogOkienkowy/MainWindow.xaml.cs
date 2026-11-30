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
    }
}