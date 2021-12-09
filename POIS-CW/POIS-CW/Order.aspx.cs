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
            NpgsqlConnection connection1;

            String query = "INSERT INTO tickets (performance_id, row, place, first_name, second_name, phone_number) VALUES";
            String checkingQuery = "SELECT * FROM tickets where performance_id= +" + id + "AND (";

            for (int i = 0; i < places.Length; i++)
            {
                query += " ('" + id + "', '" + places[i].Split('_')[0].Replace("p", "") + "', '" + places[i].Split('_')[1] + "', '" + firstName + "', '" + secondName + "', '" + phoneNumber + "'),";
                checkingQuery += "(row=" + places[i].Split('_')[0].Replace("p", "") + " AND place=" + places[i].Split('_')[1] + ") OR ";
            }
            query = query.Substring(0, query.Length - 1) + ";";
            checkingQuery = checkingQuery.Substring(0, checkingQuery.Length - 4) + ");";

            connection1 = new NpgsqlConnection(connectionString);
            connection1.Open();

            NpgsqlCommand checkingcommand = new NpgsqlCommand(checkingQuery, connection1);

            NpgsqlDataAdapter checkingdataAdapter = new NpgsqlDataAdapter(checkingcommand);

            DataTable dataTable = new DataTable();
            checkingdataAdapter.Fill(dataTable);
            connection1.Close();

            if (dataTable.Rows.Count != 0)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", 
                    "alert('Место уже недоступно'); window.location.href = '/Performance?p=" + id + "';", true);
            }
            else
            {
                NpgsqlConnection connection = new NpgsqlConnection(connectionString);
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
}