using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Magazyn
{



    /// <summary>
    /// Logika interakcji dla klasy addWindow.xaml
    /// </summary>
    public partial class addWindow : Window
    {

        public MainWindow main = Application.Current.Windows.OfType<MainWindow>().FirstOrDefault();


        public addWindow()
        {
            InitializeComponent();
            main.manager.load(tab_results, "");
            main.box.Text = "";
           
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                main.manager.insertData(marka.Text, kod.Text, int.Parse(cena.Text), int.Parse(ilosc.Text), tab_results);
                main.box.Text = "";
                main.manager.load(main.dg, "");
            }
            catch {
                MessageBox.Show("Błąd");
            }
            
        }
    }
}
