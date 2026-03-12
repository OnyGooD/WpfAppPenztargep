using System.IO;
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
using WpfAppPenztargep.Models;

namespace WpfAppPenztargep
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Penztargep geza = new Penztargep();
        public MainWindow()
        {
            InitializeComponent();
            //geza.Rogzit(12430, 'k');
            //geza.Rogzit(3425, 'b');
            //geza.Rogzit(430, 'k');
            //geza.Rogzit(45630, 'k');

            //kiiro.Items.Add(geza.TetelekSzama());

            //kiiro.Items.Add(geza.NapiKeszpenzesForgalom());

            //File.WriteAllLines("forgalom.txt",geza.GetCSVLine());
        }

        private void btnRogzit_Click(object sender, RoutedEventArgs e)
        {
            int osszeg;
            char fizetesKiiras;
            osszeg = int.Parse(txtOsszeg.Text);

            if (rbtnBank.IsChecked == true)
            {
                fizetesKiiras = 'b';
            }
            else
            {
                fizetesKiiras = 'k';
            }

            geza.Rogzit(osszeg, fizetesKiiras);
            kiiro.Items.Add(geza.Listazas(osszeg, fizetesKiiras));

            lbForgalom.Content = geza.NapiForgalom();
            lbBank.Content = geza.NapiBankartyasForgalom();
            lbKesz.Content = geza.NapiKeszpenzesForgalom();

        }
    }
}