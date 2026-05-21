using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using System.Data;
using System.IO;
using System.Windows.Controls;
using OfficeOpenXml;

namespace Magazyn
{
   public class DataBaseManager
    {

        public DataBaseManager(DataGrid dg)
        {
            load(dg, "");
        }



        public DataTable re() {

            var path = @"URI=file:" + System.AppDomain.CurrentDomain.BaseDirectory + "\\database.db";
            var connection = new SQLiteConnection(path);
          
            connection.Open();
            SQLiteCommand command = new SQLiteCommand("Select * from Magazyn;", connection);
            SQLiteDataReader reader = command.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(reader);
            return dt;

        }

        public void load(DataGrid dg, string query)
        {
            var path = @"URI=file:" + System.AppDomain.CurrentDomain.BaseDirectory + "\\database.db";
            var connection = new SQLiteConnection(path);
            query = "Select * from Magazyn;";
            connection.Open();
            SQLiteCommand command = new SQLiteCommand(query, connection);
            SQLiteDataReader reader = command.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(reader);
            dg.ItemsSource = dt.DefaultView;
        }

        public void load2(DataGrid dg, string query)
        {
            var path = @"URI=file:" + System.AppDomain.CurrentDomain.BaseDirectory + "\\database.db";
            var connection = new SQLiteConnection(path);

            connection.Open();
            SQLiteCommand command = new SQLiteCommand(query, connection);
            
            SQLiteDataReader reader = command.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(reader);
            dg.ItemsSource = dt.DefaultView;
           
            
        }


        public void Sreach(string arg, DataGrid dg, string like)
        {
            string query = $"Select * from Magazyn where {arg} LIKE'{like}%' or {arg} LIKE'%{like}%' or {arg} LIKE'%{like}'";
            load2(dg, query);
        }



        public void ExportToExcel()
        {
            string connectionString = "Data Source=database.db;Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                string sql = "SELECT * FROM Magazyn";
                using (SQLiteCommand command = new SQLiteCommand(sql, connection))
                {
                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                        ExcelPackage excelPackage = new ExcelPackage();
                        ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets.Add("Dane");

                        worksheet.Cells[1, 1].Value = "ID";
                        worksheet.Cells[1, 2].Value = "Marka";
                        worksheet.Cells[1, 3].Value = "KodProduktu";
                        worksheet.Cells[1, 4].Value = "Cena";
                        worksheet.Cells[1, 5].Value = "IloscSztuk";

                        int row = 2;
                        while (reader.Read())
                        {
                            worksheet.Cells[row, 1].Value = Convert.ToInt32(reader["ID"]);
                            worksheet.Cells[row, 2].Value = reader["Marka"].ToString();
                            worksheet.Cells[row, 3].Value = reader["Kod_Produktu"].ToString();
                            worksheet.Cells[row, 4].Value = Convert.ToDouble(reader["Cena"]);
                            worksheet.Cells[row, 5].Value = Convert.ToInt32(reader["Ilosc_Sztuk"]);
                            row++;
                        }

                        string filename = "TelewizoryDane.xlsx";
                        FileInfo fileInfo = new FileInfo(filename);
                        excelPackage.SaveAs(fileInfo);
                    }
                }
            }
        }



        public void insertData( string mark, string postCode, int price, int count, DataGrid dg)
        {
            var path = @"URI=file:" + System.AppDomain.CurrentDomain.BaseDirectory + "\\database.db";
            var connection = new SQLiteConnection(path);
            connection.Open();

            var insertCmd = connection.CreateCommand();
            insertCmd.CommandText = "Insert INTO Magazyn (`ID`, `Marka`, `Kod_Produktu`, `Cena`, `Ilosc_Sztuk`) VALUES (Null, @Marka ,@Kod_Produktu ,@Cena ,@Ilosc_Sztuk);";
            insertCmd.Parameters.AddWithValue("Marka", mark);
            insertCmd.Parameters.AddWithValue("Kod_Produktu", postCode);
            insertCmd.Parameters.AddWithValue("Cena", price);
            insertCmd.Parameters.AddWithValue("Ilosc_Sztuk", count);
            insertCmd.ExecuteNonQuery();
            load(dg, "");

            connection.Close();
        }






        public void updateData(int ID, string mark, string postCode, int price, int count, DataGrid dg)
        {
            var path = @"URI=file:" + System.AppDomain.CurrentDomain.BaseDirectory + "\\database.db";
            var connection = new SQLiteConnection(path);
            connection.Open();

            var insertCmd = connection.CreateCommand();
            insertCmd.CommandText = "UPDATE Magazyn SET Marka = @Marka, Kod_Produktu = @Kod_Produktu, Cena = @Cena, Ilosc_Sztuk = @Ilosc_Sztuk WHERE ID = @ID;";
            insertCmd.Parameters.AddWithValue("ID", ID);
            insertCmd.Parameters.AddWithValue("Marka", mark);
            insertCmd.Parameters.AddWithValue("Kod_Produktu", postCode);
            insertCmd.Parameters.AddWithValue("Cena", price);
            insertCmd.Parameters.AddWithValue("Ilosc_Sztuk", count);
            insertCmd.ExecuteNonQuery();

            load(dg, "");
            connection.Close();
        }

        public void deleteData(int ID, DataGrid dg)
        {
            var path = @"URI=file:" + System.AppDomain.CurrentDomain.BaseDirectory + "\\database.db";
            var connection = new SQLiteConnection(path);
            connection.Open();

            var insertCmd = connection.CreateCommand();
            insertCmd.CommandText = "DELETE FROM Magazyn WHERE ID = @ID;";
            insertCmd.Parameters.AddWithValue("ID", ID);
            insertCmd.ExecuteNonQuery();
            load(dg, "");
            connection.Close();
        }



    }
}
