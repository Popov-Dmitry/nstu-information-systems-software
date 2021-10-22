using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Npgsql;

namespace POIS3
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                String connectionString = "Server=localhost;Port=5432;User ID=postgres;Password=admin;Database=postgres;";
                NpgsqlConnection connection;
                String query = "SELECT * FROM phonebook;";
                
                
                connection = new NpgsqlConnection(connectionString);
                connection.Open();

                NpgsqlCommand command = new NpgsqlCommand(query, connection);

                NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(command);
                DataSet dataSet = new DataSet();
                dataAdapter.Fill(dataSet);


                string[] headerTable = new string[] {
                    "id",
                    "Имя",
                    "Отчество",
                    "Фамилия",
                    "Номер телефона",
                    "Email",
                    "Адрес"
            };

                TableRow tableRow = new TableRow();
                for (int i = 0; i < headerTable.Length; i++)
                {
                    TableCell cell = new TableCell();
                    cell.Text = headerTable[i];
                    tableRow.Cells.Add(cell);
                }
                table.Rows.Add(tableRow);

                foreach (DataTable dt in dataSet.Tables)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        tableRow = new TableRow();
                        foreach (object cellValue in row.ItemArray)
                        {
                            
                            TableCell cell = new TableCell();
                            cell.Text = cellValue.ToString();
                            tableRow.Cells.Add(cell);
                        }
                        table.Rows.Add(tableRow);
                    }
                }

                connection.Close();
            }
            catch (PostgresException exception) //если возникло исключение при создании объекта класса NpgsqlConnection
            {
                Console.WriteLine(exception); //распечатывается информация об исключении в консоль
            }
        }
    }
}