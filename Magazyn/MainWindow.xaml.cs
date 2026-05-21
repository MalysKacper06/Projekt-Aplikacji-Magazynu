using OfficeOpenXml;
using Microsoft.Office.Interop.Excel;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Diagnostics;
using System.IO;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
namespace Magazyn
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : System.Windows.Window
    {
        
        public DataBaseManager manager;
        public DataGrid dg;
        public System.Windows.Controls.TextBox box = new System.Windows.Controls.TextBox();

        public MainWindow()
        {
            InitializeComponent();
            manager = new DataBaseManager(tab_results);
            dg = tab_results;
            box = arg;

        }

        

        private void Name_Click(object sender, RoutedEventArgs e)
        {
            if (Name.IsChecked == true)
            {
                manager.Sreach("Marka", tab_results,arg.Text);
            }
            else
            {
                manager.Sreach("Kod_Produktu",tab_results ,arg.Text);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            WindowProgrammer wp = new WindowProgrammer();
            wp.Show();

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            manager.ExportToExcel();
        }

        public void Button_Click_2(object sender, RoutedEventArgs e)
        {
           
                try
                {
                    string filename = "TelewizoryDane.xlsx";
               
                    Process.Start("cmd", $"/c start {filename}");
                
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Wystąpił błąd podczas otwierania pliku: {ex.Message}", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            addWindow aw = new addWindow();
            aw.Show();

        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            editWindow ew = new editWindow();
            ew.Show();
        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {
            deleteWindow dw = new deleteWindow();
            dw.Show();
        }
    }
}
