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
    public partial class Cusdet : Form
    {
        SqlConnection con = new SqlConnection("Data Source=LAPTOP-S5TP537D\\SQLEXPRESS;Initial Catalog=CREG;Integrated Security=True;");
        SqlDataAdapter da;
        DataTable dt;
        public Cusdet()
        {
            InitializeComponent();
            PopulateDataGridView();
        }

        private void PopulateDataGridView()
        {
            da = new SqlDataAdapter("Select *FROM CREG", con);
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
                da = new SqlDataAdapter($"Select * FROM CREG WHERE Username LIKE '%{searchTerm}%' OR Email LIKE '%{searchTerm}%' OR PhoneNumber LIKE '%{searchTerm}%'", con);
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
            using (var con = new SqlConnection(this.con.ConnectionString))
            {
                con.Open();
                var cmd = new SqlCommand("INSERT INTO CREG (Fullname, Gender, Username, Email, PhoneNumber, Password) VALUES (@Fullname, @Gender, @Password, @Username, @Email, @PhoneNumber)", con);
                cmd.Parameters.AddWithValue("@Fullname", textBox2.Text);
                cmd.Parameters.AddWithValue("@Gender", textBox4.Text);
                cmd.Parameters.AddWithValue("@Username", textBox6.Text);
                cmd.Parameters.AddWithValue("@Password", textBox7.Text);
                cmd.Parameters.AddWithValue("@Email", textBox3.Text);
                cmd.Parameters.AddWithValue("@PhoneNumber", textBox5.Text);
                cmd.ExecuteNonQuery();
                PopulateDataGridView();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DataGridViewRow selectedRow = dataGridView1.CurrentRow;
            string fullname = selectedRow.Cells[1].Value.ToString();
            string gender = selectedRow.Cells[2].Value.ToString();
            string username = selectedRow.Cells[3].Value.ToString();
            string email = selectedRow.Cells[4].Value.ToString();
            string phoneNumber = selectedRow.Cells[5].Value.ToString();
            string password = selectedRow.Cells[6].Value.ToString();
            MessageBox.Show("Fullname: " + fullname, "Selected Row");
            MessageBox.Show("Gender: " + gender, "Selected Row");
            MessageBox.Show("Username: " + username, "Selected Row");
            MessageBox.Show("Email: " + email, "Selected Row");
            MessageBox.Show("Phone Number: " + phoneNumber, "Selected Row");
            MessageBox.Show("Password: " + password, "Selected Row");
        }
        
        private void button4_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete this record?", "Delete Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using (SqlCommand cmd = new SqlCommand("DELETE FROM CREG WHERE ID = @ID", con))
                {
                    cmd.Parameters.AddWithValue("@ID", dataGridView1.CurrentRow.Cells[0].Value);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();

                    PopulateDataGridView();
                }
            }
        }
    }
}
