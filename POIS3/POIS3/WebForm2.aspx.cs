using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Npgsql;

namespace POIS3
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }

        protected void submit_Click(object sender, EventArgs e)
        {
            String firstName = first_name.Text;
            String middleName = middle_name.Text;
            String secondName = second_name.Text;
            String phoneNumber = phone_number.Text;
            String emailAddress = email.Text;
            String adrs = address.Text;

            try
            {
                String connectionString = "Server=localhost;Port=5432;User ID=postgres;Password=admin;Database=postgres;";
                NpgsqlConnection connection;
                String query = "INSERT INTO phonebook (first_name, middle_name, second_name, phone_number, email, address) VALUES ('" + firstName + "', '" + middleName + "', '" + secondName + "', '" + phoneNumber + "', '" + emailAddress + "', '" + adrs + "');";

                connection = new NpgsqlConnection(connectionString);
                connection.Open();

                NpgsqlCommand command = new NpgsqlCommand(query, connection);

                NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter();
                dataAdapter.InsertCommand = command;
                dataAdapter.InsertCommand.ExecuteNonQuery();

                connection.Close();
                Response.Redirect("./WebForm1.aspx");
            }
            catch (PostgresException exception) //если возникло исключение при создании объекта класса NpgsqlConnection
            {
                Console.WriteLine(exception); //распечатывается информация об исключении в консоль
            }
        }
    }
}