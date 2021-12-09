using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Npgsql;

namespace POIS_CW
{
    public partial class Index : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            String connectionString = "Server=localhost;Port=5432;User ID=postgres;Password=admin;Database=postgres;";
            NpgsqlConnection connection;
            String query = "SELECT * FROM performances where date > to_timestamp(" + DateTimeOffset.Now.ToUnixTimeSeconds() + ");";

            connection = new NpgsqlConnection(connectionString);
            connection.Open();

            NpgsqlCommand command = new NpgsqlCommand(query, connection);

            NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(command);

            DataTable dataTable = new DataTable();
            dataAdapter.Fill(dataTable);
            System.Diagnostics.Debug.WriteLine("___");
            System.Diagnostics.Debug.WriteLine(dataTable.Rows.Count);

            items_list.DataSource = dataTable;
            items_list.DataBind();

            connection.Close();
        }
    }
}