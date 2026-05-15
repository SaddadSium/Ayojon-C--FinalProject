using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace App
{
    public partial class EventBooking : Form
    {
        private const string ConnectionString = "Data Source=LAPTOP-S5TP537D\\SQLEXPRESS;Initial Catalog=EventBooking;Integrated Security=True;";
        private const string Query = "INSERT INTO EventBooking (event_type, event_date, venue_name, venue_location, food_type, food_item, photographer_cinematographer, no_of_guests, duration_of_program) VALUES (@EventType, @EventDate, @VenueName, @VenueLocation, @FoodType, @FoodItem, @PhotographerCinematographer, @NoOfGuests, @Duration)";

        public EventBooking()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(Query, con))
                    {
                        cmd.Parameters.Add("@EventType", SqlDbType.NVarChar).Value = comboBox1.SelectedItem?.ToString();
                        cmd.Parameters.Add("@EventDate", SqlDbType.Date).Value = dateTimePicker1.Value.Date;
                        cmd.Parameters.Add("@VenueName", SqlDbType.NVarChar).Value = comboBox2.SelectedItem?.ToString();
                        cmd.Parameters.Add("@VenueLocation", SqlDbType.NVarChar).Value = comboBox3.SelectedItem?.ToString();
                        cmd.Parameters.Add("@FoodType", SqlDbType.NVarChar).Value = comboBox4.SelectedItem?.ToString();
                        cmd.Parameters.Add("@FoodItem", SqlDbType.NVarChar).Value = textBox1.Text;
                        cmd.Parameters.Add("@PhotographerCinematographer", SqlDbType.NVarChar).Value = checkBox1.Checked ? "Yes" : "No";
                        cmd.Parameters.Add("@NoOfGuests", SqlDbType.Int).Value = int.Parse(textBox2.Text);
                        cmd.Parameters.Add("@Duration", SqlDbType.NVarChar).Value = radioButton1.Text;

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Successfully Registered");
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
