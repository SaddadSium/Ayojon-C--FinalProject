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
    public partial class DetailsofEvent : Form
    {

        SqlConnection con = new SqlConnection("Data Source=LAPTOP-S5TP537D\\SQLEXPRESS;Initial Catalog=EventBooking;Integrated Security=True;");
        SqlDataAdapter da;
        DataTable dt;
        public DetailsofEvent()
        {
            InitializeComponent();
            PopulateDataGridView();
        }
        private void PopulateDataGridView()
        {
            da = new SqlDataAdapter("Select *FROM EventBooking", con);
            dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string searchTerm = textBox1.Text.Trim();
            if (!string.IsNullOrEmpty(searchTerm))
            {
                da = new SqlDataAdapter($"Select * FROM EventBooking WHERE event_type LIKE '%{searchTerm}%'", con);
                dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            else
            {
                PopulateDataGridView();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
