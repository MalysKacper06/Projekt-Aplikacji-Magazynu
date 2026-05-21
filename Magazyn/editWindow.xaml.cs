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
using System.Data;
using System.Data.SQLite;

namespace Magazyn
{
    /// <summary>
    /// Logika interakcji dla klasy editWindow.xaml
    /// </summary>
    public partial class editWindow : Window
    {
        public MainWindow main = Application.Current.Windows.OfType<MainWindow>().FirstOrDefault();
        public editWindow()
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
                main.manager.updateData(int.Parse(ID.Text), Marka.Text, Kod.Text, int.Parse(Cena.Text), int.Parse(ilosc.Text),grid);
                main.manager.load(main.dg, "");
                main.box.Text = "";
            }
            catch {
                MessageBox.Show("Błąd");
            }
        }

        private void ID_TextChanged(object sender, TextChangedEventArgs e)
        {
            DataTable data = new DataTable();
            data = main.manager.re();
            try
            {
                foreach (DataRow row in data.Rows) {
                    if (row[0].ToString() == ID.Text) {
                        Marka.Text = row[1].ToString();
                        Kod.Text = row[2].ToString();
                        Cena.Text = row[3].ToString();
                        ilosc.Text = row[4].ToString();
                    
                    
                    }
                }

            }
            catch { 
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
                    string eName = reader.GetString(1);
                    string eKod = reader.GetString(2);
                    string eCena = Convert.ToString(reader.GetInt32(3));
                    string eIlosc = Convert.ToString(reader.GetInt32(4));

                    ID.Text = eID;
                    Marka.Text = eName;
                    Kod.Text = eKod;
                    Cena.Text = eCena;
                    ilosc.Text = eIlosc;
                }
            }

        }

    }
}
