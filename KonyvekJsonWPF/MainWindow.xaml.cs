using System.IO;
using System.Text;
using System.Text.Encodings.Web;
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
            string fajlba = JsonSerializer.Serialize(konyvek);
            File.WriteAllText("konyvek.json",fajlba);
        }
        private void modosit_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Konyv)
            {
                var k = dataGrid.SelectedItem as Konyv;
                k.cim = cimek.Text;
                k.szerzok = new List<String>() {szerzok.Text};
                k.kiado.nev = kiadoknev.Text;
                k.kiado.kiadas_ev = int.Parse(kiadasev.Text);
                k.kiado.orszag = kiadasorszag.Text;
                k.oldalszam = int.Parse(oldalszam.Text);
                k.kategoriak = kategoriak.Text.Split(",").ToList();
                k.ar = int.Parse(ar.Text);
                k.elkeszult = elkeszulte.IsChecked == true;
                dataGrid.Items.Refresh();
                string fajlba = JsonSerializer.Serialize(konyvek);
                File.WriteAllText("konyvek.json",fajlba);
            }
        }
        private void torles_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Konyv)
            {
                var k = dataGrid.SelectedItem as Konyv;
                konyvek.Remove(k);
                dataGrid.Items.Refresh();
                string fajlba = JsonSerializer.Serialize(konyvek);
                File.WriteAllText("konyvek.json", fajlba);
            }
        }

        private void dataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dataGrid.SelectedItem is Konyv)
            {
                var k = dataGrid.SelectedItem as Konyv;
                cimek.Text = k.cim;
                szerzok.Text =""+ k.szerzok;
                kiadoknev.Text = k.kiado.nev;
                kiadasev.Text = "" + k.kiado.kiadas_ev;
                kiadasorszag.Text = k.kiado.orszag;
                oldalszam.Text = ""+ k.oldalszam;
                kategoriak.Text="" + k.kategoriak;
                ar.Text =""+ k.ar;
                elkeszulte.IsChecked = k.elkeszult;
            }
        }
    }
}