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
    public partial class ManageDet : Form
    {

        SqlConnection con = new SqlConnection("Data Source=LAPTOP-S5TP537D\\SQLEXPRESS;Initial Catalog=MDet;Integrated Security=True;");
        SqlDataAdapter da;
        DataTable dt;
        public ManageDet()
        {
            InitializeComponent();
            PopulateDataGridView();
        }

        private void ManageDet_Load(object sender, EventArgs e)
        {

        }
        private void PopulateDataGridView()
        {
            da = new SqlDataAdapter("Select *FROM MDet", con);
            dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=LAPTOP-S5TP537D\\SQLEXPRESS;Initial Catalog=MDet;Integrated Security=True;";
            string sql = "INSERT INTO MDet (Full_Name, Age, Gender, Address, Join_As, Phone_Number, Email, User_Name, Password) VALUES (@FullName, @Age, @Gender, @Address, @Join_As, @PhoneNumber, @Email, @UserName, @Password)";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@FullName", textBox1.Text);
                    command.Parameters.AddWithValue("@Age", int.Parse(textBox2.Text));
                    command.Parameters.AddWithValue("@Gender", "Male"); 
                    command.Parameters.AddWithValue("@Address", textBox4.Text);
                    command.Parameters.Add("@Join_As", SqlDbType.NVarChar).Value = comboBox1.SelectedItem?.ToString();
                    command.Parameters.AddWithValue("@PhoneNumber", textBox5.Text);
                    command.Parameters.AddWithValue("@Email", textBox6.Text);
                    command.Parameters.AddWithValue("@UserName", textBox7.Text);
                    command.Parameters.AddWithValue("@Password", textBox8.Text);

                    command.ExecuteNonQuery();
                }
            }

            // Display a message to the user
            MessageBox.Show("Manager saved to database!");
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            DataGridViewRow selectedRow = dataGridView1.CurrentRow;
            string fullName = selectedRow.Cells["Full_Name"].Value.ToString();
            string age = selectedRow.Cells["Age"].Value.ToString();
            string gender = selectedRow.Cells["Gender"].Value.ToString();
            string address = selectedRow.Cells["Address"].Value.ToString();
            string joinAs = selectedRow.Cells["Join_As"].Value.ToString();
            string phoneNumber = selectedRow.Cells["Phone_Number"].Value.ToString();
            string email = selectedRow.Cells["Email"].Value.ToString();
            string userName = selectedRow.Cells["User_Name"].Value.ToString();
            string password = selectedRow.Cells["Password"].Value.ToString();

            MessageBox.Show("Fullname: " + fullName, "Selected Row");
            MessageBox.Show("Age: " + age, "Selected Row");
            MessageBox.Show("Gender: " + gender, "Selected Row");
            MessageBox.Show("Address: " + address, "Selected Row");
            MessageBox.Show("Join As: " + joinAs, "Selected Row");
            MessageBox.Show("Phone Number: " + phoneNumber, "Selected Row");
            MessageBox.Show("Email: " + email, "Selected Row");
            MessageBox.Show("Username: " + userName, "Selected Row");
            MessageBox.Show("Password: " + password, "Selected Row");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete this record?", "Delete Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using (SqlCommand cmd = new SqlCommand("DELETE FROM MDet WHERE ID = @ID", con))
                {
                    cmd.Parameters.AddWithValue("@ID", dataGridView1.CurrentRow.Cells[0].Value);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                    PopulateDataGridView();
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
