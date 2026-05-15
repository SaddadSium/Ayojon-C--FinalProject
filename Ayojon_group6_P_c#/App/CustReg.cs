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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace App
{
    public partial class CustReg : Form
    {
        public CustReg()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CustLog f5 = new CustLog();
            f5.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
                SqlConnection con = new SqlConnection("Data Source=LAPTOP-S5TP537D\\SQLEXPRESS;Initial Catalog=CREG;Integrated Security=True;");
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO CREG VALUES (@fullname, @gender, @phoneNumber,@email,@username,@password)", con);
                cmd.Parameters.AddWithValue("@fullName", textBox1.Text);
                cmd.Parameters.AddWithValue("@gender", textBox2.Text);
                cmd.Parameters.AddWithValue("@email", textBox3.Text);
                cmd.Parameters.AddWithValue("@phoneNumber", textBox4.Text);
                cmd.Parameters.AddWithValue("@username", textBox5.Text);
                cmd.Parameters.AddWithValue("@password", textBox6.Text);
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Successfully Registered");
            }
        }
        public bool UserExists(string username)
        {
            string connectionString = "Data Source=LAPTOP-S5TP537D\\SQLEXPRESS;Initial Catalog=CREG;Integrated Security=True;";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string sql = "SELECT COUNT(*) FROM CREG WHERE username = @username";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }

    }
}
