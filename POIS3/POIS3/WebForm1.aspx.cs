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
        string xmlPath = "E:\\phonebook.xml";
        String connectionString = "Server=localhost;Port=5432;User ID=postgres;Password=admin;Database=postgres;";
        DataSet dataSet;
        protected void Page_Load(object sender, EventArgs e)
        {
                NpgsqlConnection connection;
                String query = "SELECT * FROM phonebook;";
                
                
                connection = new NpgsqlConnection(connectionString);
                connection.Open();

                NpgsqlCommand command = new NpgsqlCommand(query, connection);

                NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(command);
                dataSet = new DataSet();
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
        protected void saveXmlClick(object sender, EventArgs e)
        {
            dataSet.WriteXml(xmlPath);
        }
        protected void loadXmlClick(object sender, EventArgs e)
        {
            dataSet.ReadXml(xmlPath);
            NpgsqlCommand command;
            NpgsqlDataAdapter dataAdapter;
            NpgsqlConnection npgSqlConnection = new NpgsqlConnection(connectionString);
            npgSqlConnection.Open();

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
            
            table.Rows.Add(tableRow);

            foreach (DataTable dt in dataSet.Tables)
            {
                foreach (DataRow row in dt.Rows)
                {
                    tableRow = new TableRow();
                    
                    //String insertQuery = "INSERT INTO phonebook (first_name, middle_name, second_name, phone_number, email, address) VALUES ('" 
                        //+ firstName + "', '" + middleName + "', '" + secondName + "', '" + phoneNumber + "', '" + emailAddress + "', '" + adrs + "');";
                    String insertQuery = "INSERT INTO phonebook (id, first_name, middle_name, second_name, phone_number, email, address) VALUES (";
                    foreach (object cellValue in row.ItemArray)
                    {
                        TableCell cell = new TableCell();
                        cell.Text = cellValue.ToString();
                        insertQuery += "'" + cellValue.ToString() + "',";
                        tableRow.Cells.Add(cell);
                    }
                    table.Rows.Add(tableRow);
                    insertQuery = insertQuery.Substring(0, insertQuery.Length - 1) + ");";
                    System.Diagnostics.Debug.WriteLine(insertQuery);
                    command = new NpgsqlCommand(insertQuery, npgSqlConnection);
                    dataAdapter = new NpgsqlDataAdapter(command);
                    dataSet = new DataSet();
                    dataAdapter.Fill(dataSet);
                }
            }
            npgSqlConnection.Close();
        }
    }
}