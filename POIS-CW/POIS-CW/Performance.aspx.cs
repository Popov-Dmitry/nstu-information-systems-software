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
    public partial class Performance : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            int id = 0;
            try
            {
                id = int.Parse(Request.QueryString["p"]);
            }
            catch (Exception)
            {
                Response.Redirect("~/Index");
            }

            String connectionString = "Server=localhost;Port=5432;User ID=postgres;Password=admin;Database=postgres;";
            NpgsqlConnection connection;
            String query = "SELECT * FROM tickets where performance_id= +" + id + ";";


            connection = new NpgsqlConnection(connectionString);
            connection.Open();

            NpgsqlCommand command = new NpgsqlCommand(query, connection);

            NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(command);

            DataTable dataTable = new DataTable();
            dataAdapter.Fill(dataTable);
            System.Diagnostics.Debug.WriteLine("___");
            System.Diagnostics.Debug.WriteLine(dataTable.Rows.Count);

            foreach (DataRow dataRow in dataTable.Rows)
            {
                int row = (int)dataRow["row"];
                int place = (int)dataRow["place"];
                string placeId = "p" + row + "_" + place;
                System.Diagnostics.Debug.WriteLine(placeId);

                if (p1_1.ID.Equals(placeId)) { p1_1.Enabled = false; p1_1.BackColor = System.Drawing.Color.LightYellow; }
                if (p1_2.ID.Equals(placeId)) { p1_2.Enabled = false; p1_2.BackColor = System.Drawing.Color.LightYellow; }
                if (p1_3.ID.Equals(placeId)) { p1_3.Enabled = false; p1_3.BackColor = System.Drawing.Color.LightYellow; }
                if (p1_4.ID.Equals(placeId)) { p1_4.Enabled = false; p1_4.BackColor = System.Drawing.Color.LightYellow; }
                if (p1_5.ID.Equals(placeId)) { p1_5.Enabled = false; p1_5.BackColor = System.Drawing.Color.LightYellow; }
                if (p1_6.ID.Equals(placeId)) { p1_6.Enabled = false; p1_6.BackColor = System.Drawing.Color.LightYellow; }
                if (p1_7.ID.Equals(placeId)) { p1_7.Enabled = false; p1_7.BackColor = System.Drawing.Color.LightYellow; }
                if (p1_8.ID.Equals(placeId)) { p1_8.Enabled = false; p1_8.BackColor = System.Drawing.Color.LightYellow; }
                if (p1_9.ID.Equals(placeId)) { p1_9.Enabled = false; p1_9.BackColor = System.Drawing.Color.LightYellow; }
                if (p1_10.ID.Equals(placeId)) { p1_10.Enabled = false; p1_10.BackColor = System.Drawing.Color.LightYellow; }
                if (p1_11.ID.Equals(placeId)) { p1_11.Enabled = false; p1_11.BackColor = System.Drawing.Color.LightYellow; }
                if (p1_12.ID.Equals(placeId)) { p1_12.Enabled = false; p1_12.BackColor = System.Drawing.Color.LightYellow; }

                if (p2_1.ID.Equals(placeId)) { p2_1.Enabled = false; p2_1.BackColor = System.Drawing.Color.LightYellow; }
                if (p2_2.ID.Equals(placeId)) { p2_2.Enabled = false; p2_2.BackColor = System.Drawing.Color.LightYellow; }
                if (p2_3.ID.Equals(placeId)) { p2_3.Enabled = false; p2_3.BackColor = System.Drawing.Color.LightYellow; }
                if (p2_4.ID.Equals(placeId)) { p2_4.Enabled = false; p2_4.BackColor = System.Drawing.Color.LightYellow; }
                if (p2_5.ID.Equals(placeId)) { p2_5.Enabled = false; p2_5.BackColor = System.Drawing.Color.LightYellow; }
                if (p2_6.ID.Equals(placeId)) { p2_6.Enabled = false; p2_6.BackColor = System.Drawing.Color.LightYellow; }
                if (p2_7.ID.Equals(placeId)) { p2_7.Enabled = false; p2_7.BackColor = System.Drawing.Color.LightYellow; }
                if (p2_8.ID.Equals(placeId)) { p2_8.Enabled = false; p2_8.BackColor = System.Drawing.Color.LightYellow; }
                if (p2_9.ID.Equals(placeId)) { p2_9.Enabled = false; p2_9.BackColor = System.Drawing.Color.LightYellow; }
                if (p2_10.ID.Equals(placeId)) { p2_10.Enabled = false; p2_10.BackColor = System.Drawing.Color.LightYellow; }
                if (p2_11.ID.Equals(placeId)) { p2_11.Enabled = false; p2_11.BackColor = System.Drawing.Color.LightYellow; }
                if (p2_12.ID.Equals(placeId)) { p2_12.Enabled = false; p2_12.BackColor = System.Drawing.Color.LightYellow; }

                if (p3_1.ID.Equals(placeId)) { p3_1.Enabled = false; p3_1.BackColor = System.Drawing.Color.LightYellow; }
                if (p3_2.ID.Equals(placeId)) { p3_2.Enabled = false; p3_2.BackColor = System.Drawing.Color.LightYellow; }
                if (p3_3.ID.Equals(placeId)) { p3_3.Enabled = false; p3_3.BackColor = System.Drawing.Color.LightYellow; }
                if (p3_4.ID.Equals(placeId)) { p3_4.Enabled = false; p3_4.BackColor = System.Drawing.Color.LightYellow; }
                if (p3_5.ID.Equals(placeId)) { p3_5.Enabled = false; p3_5.BackColor = System.Drawing.Color.LightYellow; }
                if (p3_6.ID.Equals(placeId)) { p3_6.Enabled = false; p3_6.BackColor = System.Drawing.Color.LightYellow; }
                if (p3_7.ID.Equals(placeId)) { p3_7.Enabled = false; p3_7.BackColor = System.Drawing.Color.LightYellow; }
                if (p3_8.ID.Equals(placeId)) { p3_8.Enabled = false; p3_8.BackColor = System.Drawing.Color.LightYellow; }
                if (p3_9.ID.Equals(placeId)) { p3_9.Enabled = false; p3_9.BackColor = System.Drawing.Color.LightYellow; }
                if (p3_10.ID.Equals(placeId)) { p3_10.Enabled = false; p3_10.BackColor = System.Drawing.Color.LightYellow; }

                if (p4_1.ID.Equals(placeId)) { p4_1.Enabled = false; p4_1.BackColor = System.Drawing.Color.LightYellow; }
                if (p4_2.ID.Equals(placeId)) { p4_2.Enabled = false; p4_2.BackColor = System.Drawing.Color.LightYellow; }
                if (p4_3.ID.Equals(placeId)) { p4_3.Enabled = false; p4_3.BackColor = System.Drawing.Color.LightYellow; }
                if (p4_4.ID.Equals(placeId)) { p4_4.Enabled = false; p4_4.BackColor = System.Drawing.Color.LightYellow; }
                if (p4_5.ID.Equals(placeId)) { p4_5.Enabled = false; p4_5.BackColor = System.Drawing.Color.LightYellow; }
                if (p4_6.ID.Equals(placeId)) { p4_6.Enabled = false; p4_6.BackColor = System.Drawing.Color.LightYellow; }
                if (p4_7.ID.Equals(placeId)) { p4_7.Enabled = false; p4_7.BackColor = System.Drawing.Color.LightYellow; }
                if (p4_8.ID.Equals(placeId)) { p4_8.Enabled = false; p4_8.BackColor = System.Drawing.Color.LightYellow; }

                if (p5_1.ID.Equals(placeId)) { p5_1.Enabled = false; p5_1.BackColor = System.Drawing.Color.LightYellow; }
                if (p5_2.ID.Equals(placeId)) { p5_2.Enabled = false; p5_2.BackColor = System.Drawing.Color.LightYellow; }
                if (p5_3.ID.Equals(placeId)) { p5_3.Enabled = false; p5_3.BackColor = System.Drawing.Color.LightYellow; }
                if (p5_4.ID.Equals(placeId)) { p5_4.Enabled = false; p5_4.BackColor = System.Drawing.Color.LightYellow; }
                if (p5_5.ID.Equals(placeId)) { p5_5.Enabled = false; p5_5.BackColor = System.Drawing.Color.LightYellow; }
                if (p5_6.ID.Equals(placeId)) { p5_6.Enabled = false; p5_6.BackColor = System.Drawing.Color.LightYellow; }
                if (p5_7.ID.Equals(placeId)) { p5_7.Enabled = false; p5_7.BackColor = System.Drawing.Color.LightYellow; }
                if (p5_8.ID.Equals(placeId)) { p5_8.Enabled = false; p5_8.BackColor = System.Drawing.Color.LightYellow; }

                if (p6_1.ID.Equals(placeId)) { p6_1.Enabled = false; p6_1.BackColor = System.Drawing.Color.LightYellow; }
                if (p6_2.ID.Equals(placeId)) { p6_2.Enabled = false; p6_2.BackColor = System.Drawing.Color.LightYellow; }
                if (p6_3.ID.Equals(placeId)) { p6_3.Enabled = false; p6_3.BackColor = System.Drawing.Color.LightYellow; }
                if (p6_4.ID.Equals(placeId)) { p6_4.Enabled = false; p6_4.BackColor = System.Drawing.Color.LightYellow; }
                if (p6_5.ID.Equals(placeId)) { p6_5.Enabled = false; p6_5.BackColor = System.Drawing.Color.LightYellow; }
                if (p6_6.ID.Equals(placeId)) { p6_6.Enabled = false; p6_6.BackColor = System.Drawing.Color.LightYellow; }

            }
        }
    }
}