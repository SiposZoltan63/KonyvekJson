using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KonyvekJsonWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Konyv> konyvek = new List<Konyv>();
        public MainWindow()
        {
            InitializeComponent();
            betoltes();
        }
        private void betoltes()
        {
            string KonyvekString = File.ReadAllText("konyvek.json");
            konyvek = JsonSerializer.Deserialize<List<Konyv>>(KonyvekString);
            dataGrid.ItemsSource = konyvek;
        }

        private void hozzaadas_Click(object sender, RoutedEventArgs e)
        {
            Kiado kiado = new Kiado(kiadoknev.Text, int.Parse(kiadasev.Text), kiadasorszag.Text);

            Konyv uj = new Konyv( cimek.Text, new List<String>() { szerzok.Text}
            ,kiado, int.Parse(oldalszam.Text), kategoriak.Text.Split(",").ToList(), 
            int.Parse(ar.Text), elkeszulte.IsChecked==true);
            konyvek.Add(uj);
            dataGrid.ItemsSource = konyvek;
            dataGrid.Items.Refresh();
        }
        private void modosit_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Konyv)
            {
                var k = dataGrid.SelectedItem as Konyv;
            }
        }
        private void torles_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Konyv)
            {
                var k = dataGrid.SelectedItem as Konyv;
                konyvek.Remove(k);
                dataGrid.Items.Refresh();
            }
        }
    }
}