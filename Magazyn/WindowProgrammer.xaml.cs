using System;
using System.Collections.Generic;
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
    /// Logika interakcji dla klasy WindowProgrammer.xaml
    /// </summary>
    public partial class WindowProgrammer : Window
    {
        DataBaseManager db;
        public WindowProgrammer()
        {
            InitializeComponent();
            db = new DataBaseManager(results_prg);

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                db.load2(results_prg, query.Text);
                MessageBox.Show("Wykonano Kwerendę");
            }
            catch {
                MessageBox.Show("Błędna Kwerenda");
            }
        }
    }
}
