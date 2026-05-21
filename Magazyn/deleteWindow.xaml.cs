using System;
using System.Collections.Generic;
using System.Data.SQLite;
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
    /// Logika interakcji dla klasy deleteWindow.xaml
    /// </summary>
    public partial class deleteWindow : Window
    {
        public MainWindow main = Application.Current.Windows.OfType<MainWindow>().FirstOrDefault();
        public deleteWindow()
        {
            InitializeComponent();
            main.manager.load(grid, "");
            main.box.Text = "";
            wypelnij();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                main.manager.deleteData(int.Parse(ID.Text), grid);
                main.box.Text = "";
                main.manager.load(main.dg, "");
                wypelnij();
            }
            catch {
                MessageBox.Show("Błąd");
            }

        }
        public void wypelnij()   //Wypełnia Comboboxa
        {
            wybierzID.Items.Clear();
            var path = @"URI=file:" + System.AppDomain.CurrentDomain.BaseDirectory + "\\database.db";
            var connection = new SQLiteConnection(path);
            connection.Open();

            SQLiteCommand command = new SQLiteCommand("Select * from Magazyn;", connection);
            SQLiteDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                string name = reader.GetString(1);
                string ID = Convert.ToString(reader.GetInt32(0));
                wybierzID.Items.Add(ID + " - " + name);
            }

        }
        private void wyborID(object sender, object e)  //Po wybraniu opcji z Comboboxa uzupełnia tabelki
        {
            if (wybierzID.Text != null && wybierzID.Text != "")
            {
                var path = @"URI=file:" + System.AppDomain.CurrentDomain.BaseDirectory + "\\database.db";
                var connection = new SQLiteConnection(path);
                connection.Open();
                string s = wybierzID.Text;
                int found = s.IndexOf("-");
                int Id = Convert.ToInt32(s.Substring(0, found - 1));

                SQLiteCommand command = new SQLiteCommand("Select * from Magazyn WHERE ID = " + Id + ";", connection);
                SQLiteDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    string eID = Convert.ToString(reader.GetInt32(0));

                    ID.Text = eID;
                }
            }

        }
    }
}
