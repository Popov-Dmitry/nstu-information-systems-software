using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Npgsql;

namespace POIS_CW
{
    public partial class Order : System.Web.UI.Page
    {
        int id = 0;
        string[] places = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                id = int.Parse(Request.QueryString["p"]);
                places = Request.QueryString["c"].Split('-');
            }
            catch (Exception)
            {
                Response.Redirect("~/Index");
            }
            for (int i = 0; i < places.Length; i++)
            {
                pls.InnerHtml += "<p>" + "Ряд: " + places[i].Split('_')[0].Replace("p", "") + ", место: " + places[i].Split('_')[1] + "</p> ";
            }
        }

        protected void book_Click(object sender, EventArgs e)
        {
            String firstName = first_name.Text;
            String secondName = second_name.Text;
            String phoneNumber = phone_number.Text;

            String connectionString = "Server=localhost;Port=5432;User ID=postgres;Password=admin;Database=postgres;";
            NpgsqlConnection connection;

            String query = "INSERT INTO tickets (performance_id, row, place, first_name, second_name, phone_number) VALUES";

            for (int i = 0; i < places.Length; i++)
            {
                query += " ('" + id + "', '" + places[i].Split('_')[0].Replace("p", "") + "', '" + places[i].Split('_')[1] + "', '" + firstName + "', '" + secondName + "', '" + phoneNumber + "'),";
            }
            query = query.Substring(0, query.Length - 1) + ";";
           

            connection = new NpgsqlConnection(connectionString);
            connection.Open();

            NpgsqlCommand command = new NpgsqlCommand(query, connection);

            NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter();
            dataAdapter.InsertCommand = command;
            dataAdapter.InsertCommand.ExecuteNonQuery();

            connection.Close();
            Response.Redirect("~/Index");
        }
    }
}