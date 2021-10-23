using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Npgsql;
using System.Data;


namespace POIS3
{
    public partial class WebForm4 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            activateControls(false);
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

        protected void contactsList_SelectedIndexChanged(object sender, EventArgs e)
        {
            activateControls(true);
            NpgsqlConnection npgSqlConnection = null;
            NpgsqlCommand command;
            NpgsqlDataAdapter ad;
            DataSet dataSet;
            String connectionString = "Server=localhost;Port=5432;User ID=postgres;Password=admin;Database=postgres;";
            npgSqlConnection = new NpgsqlConnection(connectionString);
            npgSqlConnection.Open();

            command = new NpgsqlCommand("select * from phonebook where id = " + contactsList.SelectedValue + ";", npgSqlConnection);
            ad = new NpgsqlDataAdapter(command);
            dataSet = new DataSet();
            ad.Fill(dataSet);

            int value = 0;

            foreach (DataTable dt in dataSet.Tables)
            {
                foreach (DataRow row in dt.Rows)
                {
                    foreach (object cellValue in row.ItemArray)
                    {
                        switch (value)
                        {
                            case 1:
                                first_name.Text = cellValue.ToString();
                                break;
                            case 2:
                                middle_name.Text = cellValue.ToString();
                                break;
                            case 3:
                                second_name.Text = cellValue.ToString();
                                break;
                            case 4:
                                phone_number.Text = cellValue.ToString();
                                break;
                            case 5:
                                email.Text = cellValue.ToString();
                                break;
                            case 6:
                                address.Text = cellValue.ToString();
                                break;
                        }

                        value++;

                    }
                }
            }

            npgSqlConnection.Close();
        }

        protected void submit_Click(object sender, EventArgs e)
        {
            NpgsqlConnection npgSqlConnection = null;
            NpgsqlCommand command;
            NpgsqlDataAdapter ad;
            DataSet dataSet;
            String connectionString = "Server=localhost;Port=5432;User ID=postgres;Password=admin;Database=postgres;";
            npgSqlConnection = new NpgsqlConnection(connectionString);
            npgSqlConnection.Open();


            String firstName = first_name.Text;
            String middleName = middle_name.Text;
            String secondName = second_name.Text;
            String phoneNumber = phone_number.Text;
            String emailAddress = email.Text;
            String adrs = address.Text;

            string sql = "UPDATE phonebook SET " +
                            $"first_name = '{firstName}', middle_name = '{middleName}', " +
                            $"second_name = '{secondName}', phone_number = '{phoneNumber}', " +
                            $"email = '{emailAddress}', address = '{adrs}' " +
                                $"WHERE id = {contactsList.SelectedValue}";


            command = new NpgsqlCommand(sql, npgSqlConnection);
            ad = new NpgsqlDataAdapter(command);
            dataSet = new DataSet();
            ad.Fill(dataSet);

            contactsList.Items.Clear();
            FillContacts(npgSqlConnection);
            npgSqlConnection.Close();
        }
        private void FillContacts(NpgsqlConnection npgSqlConnection)
        {
            NpgsqlCommand command;
            NpgsqlDataAdapter ad;
            DataSet dataSet;
            command = new NpgsqlCommand("select * from phonebook;", npgSqlConnection);
            ad = new NpgsqlDataAdapter(command);
            dataSet = new DataSet();
            ad.Fill(dataSet);

            string contact = "";
            int id = 0;
            int i = 0;
            foreach (DataTable dt in dataSet.Tables)
            {
                foreach (DataRow row in dt.Rows)
                {

                    foreach (object cellValue in row.ItemArray)
                    {
                        i++;
                        contact += cellValue.ToString();
                        contact += " ";
                    }
                    ListItem listItem = new ListItem(contact);
                    listItem.Value = id.ToString();
                    contactsList.Items.Add(listItem);
                    contact = "";
                    i = 0;
                }
            }
        }


        private void activateControls(bool enabled)
        {
            first_name.Enabled = enabled;
            middle_name.Enabled = enabled;
            second_name.Enabled = enabled;
            phone_number.Enabled = enabled;
            email.Enabled = enabled;
            address.Enabled = enabled;
            submit.Enabled = enabled;
        }
    }
}