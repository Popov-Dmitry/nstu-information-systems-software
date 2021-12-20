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
    public partial class WebForm3 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            String connectionString = "Server=localhost;Port=5432;User ID=postgres;Password=admin;Database=postgres;";
            NpgsqlConnection connection;
            String query = "SELECT * FROM phonebook;";

            connection = new NpgsqlConnection(connectionString);
            connection.Open();

            NpgsqlCommand command = new NpgsqlCommand(query, connection);

            NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(command);
            DataTable dataTable = new DataTable();
            dataAdapter.Fill(dataTable);

            int numrows = dataTable.Rows.Count;
            int numcols = dataTable.Columns.Count;

            if (numrows != 0)
            {
                if (contactsList.Items.Count == 1)
                {
                    for (int j = 0; j < numrows; j++)
                    {
                        ListItem listItem = new ListItem(
                            dataTable.Rows[j]["first_name"].ToString() + " " +
                            dataTable.Rows[j]["middle_name"].ToString() + " " +
                            dataTable.Rows[j]["second_name"].ToString() + ", " +
                            dataTable.Rows[j]["phone_number"].ToString() + ", " +
                            dataTable.Rows[j]["email"].ToString() + ", " +
                            dataTable.Rows[j]["address"].ToString()
                            );
                        listItem.Value = dataTable.Rows[j]["id"].ToString();
                        contactsList.Items.Add(listItem);
                    }
                }
            }

        }
        protected void submit_Click(object sender, EventArgs e)
        {
            NpgsqlConnection npgSqlConnection = null;
            NpgsqlCommand command;
            NpgsqlDataAdapter ad;
            DataSet dataSet;
            String connectionString = "Server=localhost;Port=5432;User ID=postgres;Password=admin;Database=postgres;";
            npgSqlConnection = new NpgsqlConnection(connectionString);

            command = new NpgsqlCommand("delete from phonebook where id= " + contactsList.SelectedValue + ";", npgSqlConnection);
            ad = new NpgsqlDataAdapter(command);
            dataSet = new DataSet();
            ad.Fill(dataSet);
            npgSqlConnection.Close();

            Response.Redirect("./WebForm1.aspx");
        }
        protected void delete_all_Click(object sender, EventArgs e)
        {
            NpgsqlConnection npgSqlConnection = null;
            NpgsqlCommand command;
            NpgsqlDataAdapter ad;
            DataSet dataSet;
            String connectionString = "Server=localhost;Port=5432;User ID=postgres;Password=admin;Database=postgres;";
            npgSqlConnection = new NpgsqlConnection(connectionString);

            command = new NpgsqlCommand("truncate table phonebook;", npgSqlConnection);
            ad = new NpgsqlDataAdapter(command);
            dataSet = new DataSet();
            ad.Fill(dataSet);
            npgSqlConnection.Close();

            Response.Redirect("./WebForm1.aspx");
        }
    }
}